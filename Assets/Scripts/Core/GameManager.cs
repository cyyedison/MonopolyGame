using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Monopoly.Events;

namespace Monopoly
{
    /// <summary>
    /// Central game state machine.  Bootstraps all subsystems and drives turn flow.
    /// Attach this to a single GameObject in the Game scene.
    /// Wire all [SerializeField] references in the Inspector.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        // ─── Inspector references ─────────────────────────────────────────────
        [Header("Config")]
        [SerializeField] private GameConfig config;

        [Header("Subsystems (scene references)")]
        [SerializeField] private BoardManager     boardManager;
        [SerializeField] private BankManager      bankManager;
        [SerializeField] private TurnManager      turnManager;
        [SerializeField] private CardDeckManager  cardDeckManager;
        [SerializeField] private JailManager      jailManager;
        [SerializeField] private AuctionManager   auctionManager;
        [SerializeField] private TradeManager     tradeManager;
        [SerializeField] private DiceController   diceController;
        [SerializeField] private AIDecisionEngine aiEngine;
        [SerializeField] private UIManager        uiManager;
        [SerializeField] private CameraController cameraController;

        [Header("Token Prefabs")]
        [SerializeField] private GameObject humanTokenPrefab;
        [SerializeField] private GameObject aiTokenPrefab;

        // ─── Runtime state ────────────────────────────────────────────────────
        private Player[]  _players;
        private GameState _state;
        private bool      _humanWaitingForInput;
        private int       _lastDie1, _lastDie2;
        private bool      _lastWasDoubles;

        // ─── Unity lifecycle ──────────────────────────────────────────────────

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            Initialise();
        }

        private void OnDestroy()
        {
            UnsubscribeEvents();
        }

        // ─── Initialisation ───────────────────────────────────────────────────

        private void Initialise()
        {
            // Boot subsystems
            boardManager.Initialise();
            cardDeckManager.Initialise();

            // Create players
            _players = new Player[]
            {
                new Player(0, config.humanPlayerName, PlayerType.Human, config.startingMoney),
                new Player(1, config.aiPlayerName,    PlayerType.AI,    config.startingMoney),
            };

            bankManager.Initialise(boardManager, config);
            turnManager.Initialise(new List<Player>(_players));
            jailManager.Initialise(bankManager, turnManager);
            auctionManager.Initialise(bankManager, aiEngine, uiManager, new List<Player>(_players));
            tradeManager.Initialise(bankManager, boardManager, uiManager, _players);
            aiEngine.Initialise(boardManager, bankManager, _players, config);

            // Spawn tokens
            SpawnTokens();

            // Wire HUD callbacks
            uiManager.UpdateHUD(_players, 0);
            var hud = FindFirstObjectByType<GameHUD>();
            hud?.SetCallbacks(
                onRoll:      OnHumanRollDice,
                onBuild:     OnHumanBuild,
                onMortgage:  OnHumanMortgage,
                onTrade:     OnHumanTrade,
                onEndTurn:   OnHumanEndTurn,
                onMenu:      OnMenu
            );

            // Subscribe events
            SubscribeEvents();

            // Load save if available
            GameSaveData save = SaveManager.Load();
            if (save != null)
                SaveManager.RestoreState(save, _players, boardManager, bankManager);

            // Start first turn
            SetState(GameState.PlayerTurn);
            turnManager.StartTurn();
            StartCoroutine(RunTurn());
        }

        private void SpawnTokens()
        {
            for (int i = 0; i < _players.Length; i++)
            {
                var prefab = i == 0 ? humanTokenPrefab : aiTokenPrefab;
                if (prefab == null) continue;

                // Slight offset so tokens don't overlap on GO
                Vector3 offset = new Vector3(i * 0.18f - 0.09f, 0, i * 0.18f - 0.09f);
                var tokenGO = Instantiate(prefab,
                    boardManager.GetSquareWorldPosition(0) + offset,
                    Quaternion.identity);

                var tokenCtrl = tokenGO.GetComponent<TokenMovementController>();
                tokenCtrl?.Initialise(boardManager, 0);
                _players[i].Token = tokenCtrl;
            }
        }

        // ─── Main turn coroutine ──────────────────────────────────────────────

        private IEnumerator RunTurn()
        {
            while (true)
            {
                Player current = turnManager.CurrentPlayer;

                if (current.IsBankrupt)
                {
                    turnManager.EndTurn(false);
                    yield return null;
                    continue;
                }

                SetState(GameState.PlayerTurn);
                uiManager.UpdateHUD(_players, current.Index);
                cameraController.SetFollowTarget(current.Token?.transform);

                // ── Jail handling ──────────────────────────────────────────────
                if (current.IsInJail)
                {
                    yield return HandleJailTurn(current);
                    if (current.IsInJail)
                    {
                        yield return EndTurnFlow(current, false);
                        continue;
                    }
                }

                // ── Pre-roll phase ─────────────────────────────────────────────
                // Human can build / mortgage / trade before rolling
                if (current.Type == PlayerType.Human)
                {
                    SetHumanButtons(preRoll: true);
                    yield return WaitForHumanRollOrAction(current);
                }
                else
                {
                    yield return AIPreRollPhase(current);
                }

                // ── Roll dice ──────────────────────────────────────────────────
                SetState(GameState.RollingDice);
                bool rolled = false;
                diceController.Roll((d1, d2) =>
                {
                    _lastDie1 = d1; _lastDie2 = d2;
                    _lastWasDoubles = diceController.IsDoubles;
                    rolled = true;
                });
                yield return new WaitUntil(() => rolled);

                uiManager.ShowDiceResult(_lastDie1, _lastDie2);

                // Three doubles = go to jail
                if (_lastWasDoubles)
                {
                    current.RegisterDoubles();
                    if (current.DoublesCount >= 3)
                    {
                        jailManager.SendToJail(current);
                        current.Token?.TeleportTo(MonopolyConstants.JAIL_SQUARE);
                        yield return EndTurnFlow(current, false);
                        continue;
                    }
                }

                // ── Move token ─────────────────────────────────────────────────
                SetState(GameState.TokenMoving);
                int total = _lastDie1 + _lastDie2;
                var (newSquare, passedGo) = boardManager.CalculateMove(current.SquareIndex, total);

                bool moveDone = false;
                current.Token?.MoveTo(newSquare, passedGo, () => moveDone = true);
                if (current.Token == null) moveDone = true;
                yield return new WaitUntil(() => moveDone);

                // Award GO salary
                if (passedGo)
                {
                    current.AddMoney(config.goSalary);
                    OnTokenPassedGo.Event?.Invoke(current.Index);
                    OnNotificationRequested.Event?.Invoke(
                        $"{current.Name} passed GO! Collect ${config.goSalary}.", 2f);
                }

                current.SetSquare(newSquare);
                OnTokenLanded.Event?.Invoke(current.Index, newSquare);

                // ── Process landing ────────────────────────────────────────────
                yield return ProcessLanding(current, newSquare);

                // ── Post-roll phase ────────────────────────────────────────────
                if (current.Type == PlayerType.Human && !current.IsBankrupt)
                {
                    SetHumanButtons(preRoll: false);
                    _humanWaitingForInput = true;
                    yield return new WaitUntil(() => !_humanWaitingForInput);
                }
                else if (current.Type == PlayerType.AI && !current.IsBankrupt)
                {
                    yield return AIPostRollPhase(current);
                }

                yield return EndTurnFlow(current, _lastWasDoubles);
            }
        }

        // ─── Jail turn ────────────────────────────────────────────────────────

        private IEnumerator HandleJailTurn(Player player)
        {
            if (player.Type == PlayerType.Human)
            {
                bool decided = false;
                uiManager.ShowJailPanel(player,
                    onPayFine:     () => { jailManager.TryEscape(player, JailEscapeMethod.PayFine);    decided = true; },
                    onUseCard:     () => { jailManager.TryEscape(player, JailEscapeMethod.UseCard);    decided = true; },
                    onRollDoubles: () => { decided = true; } // will roll normally
                );
                yield return new WaitUntil(() => decided);
                uiManager.HideJailPanel();
            }
            else
            {
                yield return new WaitForSeconds(MonopolyConstants.AI_DECISION_DELAY);
                var method = aiEngine.DecideJailEscape(player);
                if (method != JailEscapeMethod.RollDoubles)
                    jailManager.TryEscape(player, method);
            }
        }

        // ─── Landing handler ──────────────────────────────────────────────────

        private IEnumerator ProcessLanding(Player player, int squareIndex)
        {
            SetState(GameState.LandedOnSquare);
            cameraController.FocusOnSquare(squareIndex, boardManager);
            yield return new WaitForSeconds(0.4f);

            var def = boardManager.GetSquareDefinition(squareIndex);

            switch (def.squareType)
            {
                case SquareType.Go:
                    // Already handled passedGo above; landing on GO gives bonus
                    player.AddMoney(config.goSalary);
                    OnNotificationRequested.Event?.Invoke($"{player.Name} landed on GO! Collect ${config.goSalary}.", 2f);
                    break;

                case SquareType.Property:
                case SquareType.Railroad:
                case SquareType.Utility:
                    yield return HandlePropertyLanding(player, squareIndex, def);
                    break;

                case SquareType.IncomeTax:
                    player.DeductMoney(config.incomeTax);
                    OnNotificationRequested.Event?.Invoke($"{player.Name} pays Income Tax: ${config.incomeTax}.", 2f);
                    yield return CheckBankruptcy(player, -1);
                    break;

                case SquareType.LuxuryTax:
                    player.DeductMoney(config.luxuryTax);
                    OnNotificationRequested.Event?.Invoke($"{player.Name} pays Luxury Tax: ${config.luxuryTax}.", 2f);
                    yield return CheckBankruptcy(player, -1);
                    break;

                case SquareType.Chance:
                    yield return DrawCard(player, CardType.Chance);
                    break;

                case SquareType.CommunityChest:
                    yield return DrawCard(player, CardType.CommunityChest);
                    break;

                case SquareType.GoToJail:
                    jailManager.SendToJail(player);
                    player.Token?.TeleportTo(MonopolyConstants.JAIL_SQUARE);
                    yield return new WaitForSeconds(0.8f);
                    break;

                case SquareType.FreeParking:
                    OnNotificationRequested.Event?.Invoke($"{player.Name} is on Free Parking. Nothing happens.", 2f);
                    break;

                case SquareType.JailVisiting:
                    OnNotificationRequested.Event?.Invoke($"{player.Name} is just visiting Jail.", 1.5f);
                    break;
            }
        }

        // ─── Property landing ─────────────────────────────────────────────────

        private IEnumerator HandlePropertyLanding(Player player, int squareIndex,
            BoardSquareDefinition def)
        {
            var property = boardManager.GetProperty(squareIndex);
            if (property == null) yield break;

            if (!property.IsOwned)
            {
                // Offer to buy
                SetState(GameState.PropertyPurchaseDecision);

                if (player.Type == PlayerType.Human)
                {
                    bool decided = false;
                    bool willBuy = false;
                    uiManager.ShowPropertyPurchasePanel(squareIndex, property, player,
                        onBuy:     () => { willBuy = true;  decided = true; },
                        onAuction: () => { willBuy = false; decided = true; }
                    );
                    yield return new WaitUntil(() => decided);
                    uiManager.HidePropertyPurchasePanel();

                    if (willBuy)
                        bankManager.PlayerBuysProperty(player, squareIndex, property);
                    else
                        yield return StartAuction(squareIndex, property);
                }
                else
                {
                    yield return new WaitForSeconds(MonopolyConstants.AI_DECISION_DELAY);
                    if (aiEngine.ShouldBuyProperty(player, property))
                        bankManager.PlayerBuysProperty(player, squareIndex, property);
                    else
                        yield return StartAuction(squareIndex, property);
                }
            }
            else if (property.OwnerIndex != player.Index && !property.IsMortgaged)
            {
                // Pay rent
                Player owner = _players[property.OwnerIndex];
                SetState(GameState.PayingRent);

                int diceTotal = _lastDie1 + _lastDie2;

                // For utilities: re-roll dice to determine rent
                if (def.squareType == SquareType.Utility)
                {
                    bool utilRolled = false;
                    diceController.RollForUtility((d1, d2) =>
                    {
                        diceTotal = d1 + d2;
                        utilRolled = true;
                    });
                    yield return new WaitUntil(() => utilRolled);
                }

                int rent = bankManager.ChargeRent(player, owner, property, diceTotal);

                if (player.Money < 0)
                    yield return CheckBankruptcy(player, owner.Index);
            }
        }

        // ─── Card drawing ─────────────────────────────────────────────────────

        private IEnumerator DrawCard(Player player, CardType cardType)
        {
            SetState(GameState.DrawingCard);
            CardData card = cardType == CardType.Chance
                ? cardDeckManager.DrawChance()
                : cardDeckManager.DrawCommunityChest();

            if (card == null) yield break;

            bool dismissed = false;
            uiManager.ShowCard(card, () => dismissed = true);
            yield return new WaitUntil(() => dismissed);

            OnCardDrawn.Event?.Invoke(player.Index, card);
            yield return ApplyCard(player, card);
        }

        private IEnumerator ApplyCard(Player player, CardData card)
        {
            switch (card.effect)
            {
                case CardEffect.MoveTo:
                    int target = card.value;
                    bool passGo = target < player.SquareIndex;
                    if (passGo) { player.AddMoney(config.goSalary); }

                    bool moved = false;
                    player.Token?.MoveTo(target, passGo, () => moved = true);
                    if (player.Token == null) moved = true;
                    yield return new WaitUntil(() => moved);

                    player.SetSquare(target);
                    yield return ProcessLanding(player, target);
                    break;

                case CardEffect.MoveSpaces:
                    int newSq = (player.SquareIndex + card.value + MonopolyConstants.BOARD_SIZE)
                                % MonopolyConstants.BOARD_SIZE;
                    bool mv2 = false;
                    player.Token?.MoveTo(newSq, false, () => mv2 = true);
                    if (player.Token == null) mv2 = true;
                    yield return new WaitUntil(() => mv2);

                    player.SetSquare(newSq);
                    yield return ProcessLanding(player, newSq);
                    break;

                case CardEffect.CollectMoney:
                    player.AddMoney(card.value);
                    OnNotificationRequested.Event?.Invoke($"{player.Name} collects ${card.value}.", 2f);
                    break;

                case CardEffect.PayMoney:
                    player.DeductMoney(card.value);
                    OnNotificationRequested.Event?.Invoke($"{player.Name} pays ${card.value}.", 2f);
                    yield return CheckBankruptcy(player, -1);
                    break;

                case CardEffect.PayPerHouse:
                    int houseFee = 0;
                    foreach (int sq in player.OwnedPropertySquares)
                    {
                        var prop = boardManager.GetProperty(sq);
                        if (prop == null) continue;
                        if (prop.HasHotel) houseFee += card.secondaryValue;
                        else               houseFee += prop.Houses * card.value;
                    }
                    player.DeductMoney(houseFee);
                    OnNotificationRequested.Event?.Invoke(
                        $"{player.Name} pays ${houseFee} in street repairs.", 2f);
                    yield return CheckBankruptcy(player, -1);
                    break;

                case CardEffect.GoToJail:
                    jailManager.SendToJail(player);
                    player.Token?.TeleportTo(MonopolyConstants.JAIL_SQUARE);
                    yield return new WaitForSeconds(0.6f);
                    break;

                case CardEffect.GetOutOfJail:
                    player.AddGetOutOfJailCard();
                    OnNotificationRequested.Event?.Invoke(
                        $"{player.Name} gets a Get Out of Jail Free card!", 2.5f);
                    break;

                case CardEffect.CollectFromPlayers:
                    foreach (var other in _players)
                    {
                        if (other.Index == player.Index || other.IsBankrupt) continue;
                        int pay = Mathf.Min(card.value, other.Money);
                        other.DeductMoney(pay);
                        player.AddMoney(pay);
                    }
                    OnNotificationRequested.Event?.Invoke(
                        $"{player.Name} collects ${card.value} from each player.", 2.5f);
                    break;

                case CardEffect.PayToPlayers:
                    foreach (var other in _players)
                    {
                        if (other.Index == player.Index || other.IsBankrupt) continue;
                        player.DeductMoney(card.value);
                        other.AddMoney(card.value);
                    }
                    OnNotificationRequested.Event?.Invoke(
                        $"{player.Name} pays ${card.value} to each player.", 2.5f);
                    yield return CheckBankruptcy(player, -1);
                    break;

                case CardEffect.MoveToNearestRailroad:
                {
                    int rr = boardManager.GetNearestRailroad(player.SquareIndex);
                    bool pass = rr < player.SquareIndex;
                    if (pass) player.AddMoney(config.goSalary);
                    bool rrMoved = false;
                    player.Token?.MoveTo(rr, pass, () => rrMoved = true);
                    if (player.Token == null) rrMoved = true;
                    yield return new WaitUntil(() => rrMoved);
                    player.SetSquare(rr);

                    var rrProp = boardManager.GetProperty(rr);
                    if (rrProp != null && rrProp.IsOwned && rrProp.OwnerIndex != player.Index)
                    {
                        // Double rent on chance railroad
                        Player owner = _players[rrProp.OwnerIndex];
                        int rent = rrProp.GetRentDoubled(false,
                            boardManager.CountOwnedRailroads(owner.Index));
                        player.DeductMoney(rent);
                        owner.AddMoney(rent);
                        OnRentCharged.Event?.Invoke(player.Index, owner.Index, rent);
                    }
                    else
                        yield return HandlePropertyLanding(player, rr, boardManager.GetSquareDefinition(rr));
                    break;
                }

                case CardEffect.MoveToNearestUtility:
                {
                    int ut = boardManager.GetNearestUtility(player.SquareIndex);
                    bool pass = ut < player.SquareIndex;
                    if (pass) player.AddMoney(config.goSalary);
                    bool utMoved = false;
                    player.Token?.MoveTo(ut, pass, () => utMoved = true);
                    if (player.Token == null) utMoved = true;
                    yield return new WaitUntil(() => utMoved);
                    player.SetSquare(ut);

                    var utProp = boardManager.GetProperty(ut);
                    if (utProp != null && utProp.IsOwned && utProp.OwnerIndex != player.Index)
                    {
                        // Roll dice and multiply by 10
                        bool utilRolled2 = false;
                        int utilDice = 0;
                        diceController.RollForUtility((d1, d2) => { utilDice = d1 + d2; utilRolled2 = true; });
                        yield return new WaitUntil(() => utilRolled2);
                        Player utOwner = _players[utProp.OwnerIndex];
                        int utRent = utilDice * 10;
                        player.DeductMoney(utRent);
                        utOwner.AddMoney(utRent);
                        OnRentCharged.Event?.Invoke(player.Index, utOwner.Index, utRent);
                    }
                    else
                        yield return HandlePropertyLanding(player, ut, boardManager.GetSquareDefinition(ut));
                    break;
                }
            }
        }

        // ─── Auction ──────────────────────────────────────────────────────────

        private IEnumerator StartAuction(int squareIndex, Property property)
        {
            SetState(GameState.Auction);
            bool done = false;
            auctionManager.StartAuction(squareIndex, property, () => done = true);
            yield return new WaitUntil(() => done);
        }

        // ─── Bankruptcy ───────────────────────────────────────────────────────

        private IEnumerator CheckBankruptcy(Player player, int creditorIndex)
        {
            if (player.Money >= 0) yield break;

            // Try to raise funds (sell buildings, mortgage)
            yield return TryRaiseFunds(player, -player.Money);

            if (player.Money >= 0) yield break;

            // Confirm bankruptcy with UI
            bool confirmed = false;
            uiManager.ShowBankruptcyPanel(player, () => confirmed = true);
            yield return new WaitUntil(() => confirmed);
            uiManager.HideBankruptcyPanel();

            bankManager.LiquidatePlayer(player, creditorIndex, _players);
            turnManager.OnPlayerBankrupt(player.Index);

            OnPlayerEliminated.Event?.Invoke(player.Index);

            if (turnManager.HasWinner())
            {
                int winnerIdx = turnManager.GetWinnerIndex();
                OnGameWon.Event?.Invoke(winnerIdx);
                SetState(GameState.GameOver);
                OnNotificationRequested.Event?.Invoke(
                    $"{_players[winnerIdx].Name} wins the game!", 10f);
            }
        }

        private IEnumerator TryRaiseFunds(Player player, int needed)
        {
            // Sell hotels first
            foreach (int sq in new List<int>(player.OwnedPropertySquares))
            {
                if (player.Money >= 0) yield break;
                var prop = boardManager.GetProperty(sq);
                if (prop != null && prop.HasHotel) bankManager.SellHotel(player, sq);
            }
            // Sell houses
            foreach (int sq in new List<int>(player.OwnedPropertySquares))
            {
                while (player.Money < 0)
                {
                    var prop = boardManager.GetProperty(sq);
                    if (prop == null || prop.Houses == 0) break;
                    bankManager.SellHouse(player, sq);
                }
            }
            // Mortgage properties
            var toMortgage = aiEngine.GetMortgagePlan(player, -player.Money);
            foreach (int sq in toMortgage)
            {
                bankManager.MortgageProperty(player, sq);
                if (player.Money >= 0) yield break;
            }
            yield return null;
        }

        // ─── Pre/post roll AI phases ──────────────────────────────────────────

        private IEnumerator AIPreRollPhase(Player ai)
        {
            yield return new WaitForSeconds(MonopolyConstants.AI_DECISION_DELAY);

            // Build if possible
            if (aiEngine.ShouldBuild(ai))
            {
                int sq = aiEngine.GetBuildTarget(ai);
                while (sq >= 0 && ai.CanAfford(boardManager.GetProperty(sq)?.HouseCost ?? int.MaxValue))
                {
                    var prop = boardManager.GetProperty(sq);
                    if (prop == null) break;
                    bool built = prop.CanBuildHotel(boardManager.OwnerHasMonopoly(ai.Index, prop.Group))
                        ? bankManager.BuyHotel(ai, sq)
                        : bankManager.BuyHouse(ai, sq);
                    if (!built) break;

                    yield return new WaitForSeconds(0.3f);
                    sq = aiEngine.GetBuildTarget(ai);
                }
            }

            // Propose a trade
            if (UnityEngine.Random.value < 0.15f) // 15% chance per turn
            {
                var offer = aiEngine.BuildTradeOffer(ai, _players);
                if (offer != null)
                {
                    bool tradeDone = false;
                    tradeManager.ProposeTrade(offer, () => tradeDone = true);
                    yield return new WaitUntil(() => tradeDone);
                }
            }
        }

        private IEnumerator AIPostRollPhase(Player ai)
        {
            yield return new WaitForSeconds(MonopolyConstants.AI_DECISION_DELAY * 0.5f);
        }

        // ─── End turn ─────────────────────────────────────────────────────────

        private IEnumerator EndTurnFlow(Player player, bool wasDoubles)
        {
            // Auto-save
            SaveManager.Save(_players, boardManager, turnManager, bankManager, cardDeckManager);
            uiManager.UpdateHUD(_players, player.Index);

            yield return new WaitForSeconds(0.2f);

            if (_state != GameState.GameOver)
                turnManager.EndTurn(wasDoubles && !player.IsInJail);
        }

        // ─── Human input callbacks ────────────────────────────────────────────

        private void OnHumanRollDice()
        {
            _humanWaitingForInput = false;
        }

        private void OnHumanBuild()
        {
            Player human = GetHumanPlayer();
            uiManager.ShowBuildPanel(human, boardManager, bankManager,
                () => uiManager.HideBuildPanel());
        }

        private void OnHumanMortgage()
        {
            Player human = GetHumanPlayer();
            uiManager.ShowMortgagePanel(human, boardManager, bankManager,
                () => uiManager.HideMortgagePanel());
        }

        private void OnHumanTrade()
        {
            // Human-initiated trade: show trade builder UI (simplified: propose to AI)
            Player human = GetHumanPlayer();
            Player ai    = _players[1];
            var offer = new TradeOffer { proposerIndex = human.Index, receiverIndex = ai.Index };
            bool done = false;
            uiManager.ShowTradePanel(offer,
                () => { tradeManager.ProposeTrade(offer, () => done = true); uiManager.HideTradePanel(); },
                () => { uiManager.HideTradePanel(); done = true; });
        }

        private void OnHumanEndTurn()
        {
            _humanWaitingForInput = false;
        }

        private void OnMenu()
        {
            // Pause / settings — extend as needed
            SaveManager.Save(_players, boardManager, turnManager, bankManager, cardDeckManager);
            OnNotificationRequested.Event?.Invoke("Game saved.", 1.5f);
        }

        // ─── Helper: wait for human to roll (blocks on roll button) ──────────

        private IEnumerator WaitForHumanRollOrAction(Player player)
        {
            _humanWaitingForInput = true;
            turnManager.SetPhase(TurnPhase.PreRoll);
            SetHumanButtons(preRoll: true);
            yield return new WaitUntil(() => !_humanWaitingForInput);
        }

        // ─── Buttons state ────────────────────────────────────────────────────

        private void SetHumanButtons(bool preRoll)
        {
            var hud = FindFirstObjectByType<GameHUD>();
            if (hud == null) return;
            hud.SetRollButtonActive(preRoll);
            hud.SetPostRollButtonsActive(!preRoll);
        }

        // ─── Utilities ────────────────────────────────────────────────────────

        private void SetState(GameState newState)
        {
            _state = newState;
            OnGameStateChanged.Event?.Invoke(newState);
        }

        private Player GetHumanPlayer()
        {
            foreach (var p in _players) if (p.Type == PlayerType.Human) return p;
            return _players[0];
        }

        // ─── Event subscriptions ──────────────────────────────────────────────

        private void SubscribeEvents()
        {
            OnNotificationRequested.Event += uiManager.ShowNotification;
            OnMoneyChanged.Event          += OnMoneyChangedHandler;
        }

        private void UnsubscribeEvents()
        {
            if (uiManager != null)
                OnNotificationRequested.Event -= uiManager.ShowNotification;
            OnMoneyChanged.Event -= OnMoneyChangedHandler;
        }

        private void OnMoneyChangedHandler(int playerIndex, int oldAmount, int newAmount)
        {
            uiManager.UpdateHUD(_players, turnManager.CurrentPlayerIndex);
        }
    }
}
