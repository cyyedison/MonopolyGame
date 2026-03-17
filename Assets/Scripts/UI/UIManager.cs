using UnityEngine;

namespace Monopoly
{
    /// <summary>
    /// Central UI coordinator.  All UI panels register here.
    /// GameManager calls this to show/hide panels without knowing panel internals.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("Panels")]
        [SerializeField] private GameHUD          gameHUD;
        [SerializeField] private PropertyCardUI   propertyCardPanel;
        [SerializeField] private TradeUI          tradePanel;
        [SerializeField] private AuctionUI        auctionPanel;
        [SerializeField] private BuildUI          buildPanel;
        [SerializeField] private MortgageUI       mortgagePanel;
        [SerializeField] private JailUI           jailPanel;
        [SerializeField] private NotificationUI   notificationUI;
        [SerializeField] private BankruptcyUI     bankruptcyPanel;
        [SerializeField] private MainMenuUI       mainMenuPanel;
        [SerializeField] private CardRevealUI     cardRevealPanel;

        private void Awake()
        {
            Instance = this;
            HideAll();
        }

        public void HideAll()
        {
            propertyCardPanel?.Hide();
            tradePanel?.Hide();
            auctionPanel?.Hide();
            buildPanel?.Hide();
            mortgagePanel?.Hide();
            jailPanel?.Hide();
            bankruptcyPanel?.Hide();
            cardRevealPanel?.Hide();
        }

        // ─── HUD ──────────────────────────────────────────────────────────────

        public void UpdateHUD(Player[] players, int currentPlayerIndex)
        {
            gameHUD?.UpdateDisplay(players, currentPlayerIndex);
        }

        public void ShowDiceResult(int die1, int die2)
        {
            gameHUD?.ShowDiceResult(die1, die2);
        }

        // ─── Property Purchase ────────────────────────────────────────────────

        public void ShowPropertyPurchasePanel(int squareIndex, Property property, Player player,
            System.Action onBuy, System.Action onAuction)
        {
            propertyCardPanel?.Show(squareIndex, property, player, onBuy, onAuction);
        }

        public void HidePropertyPurchasePanel() => propertyCardPanel?.Hide();

        // ─── Auction ──────────────────────────────────────────────────────────

        public void ShowAuctionPanel(int squareIndex, Property property, int currentBid,
            int biddingPlayerIndex,
            System.Action<int> onBid, System.Action onPass)
        {
            auctionPanel?.Show(squareIndex, property, currentBid, biddingPlayerIndex, onBid, onPass);
        }

        public void HideAuctionPanel() => auctionPanel?.Hide();

        // ─── Trade ────────────────────────────────────────────────────────────

        public void ShowTradePanel(TradeOffer offer,
            System.Action onAccept, System.Action onReject)
        {
            tradePanel?.Show(offer, onAccept, onReject);
        }

        public void HideTradePanel() => tradePanel?.Hide();

        // ─── Build ────────────────────────────────────────────────────────────

        public void ShowBuildPanel(Player player, BoardManager board, BankManager bank,
            System.Action onClose)
        {
            buildPanel?.Show(player, board, bank, onClose);
        }

        public void HideBuildPanel() => buildPanel?.Hide();

        // ─── Mortgage ─────────────────────────────────────────────────────────

        public void ShowMortgagePanel(Player player, BoardManager board, BankManager bank,
            System.Action onClose)
        {
            mortgagePanel?.Show(player, board, bank, onClose);
        }

        public void HideMortgagePanel() => mortgagePanel?.Hide();

        // ─── Jail ─────────────────────────────────────────────────────────────

        public void ShowJailPanel(Player player,
            System.Action onPayFine, System.Action onUseCard, System.Action onRollDoubles)
        {
            jailPanel?.Show(player, onPayFine, onUseCard, onRollDoubles);
        }

        public void HideJailPanel() => jailPanel?.Hide();

        // ─── Card Reveal ──────────────────────────────────────────────────────

        public void ShowCard(CardData card, System.Action onDismiss)
        {
            cardRevealPanel?.Show(card, onDismiss);
        }

        public void HideCard() => cardRevealPanel?.Hide();

        // ─── Bankruptcy ───────────────────────────────────────────────────────

        public void ShowBankruptcyPanel(Player player, System.Action onConfirm)
        {
            bankruptcyPanel?.Show(player, onConfirm);
        }

        public void HideBankruptcyPanel() => bankruptcyPanel?.Hide();

        // ─── Notification ─────────────────────────────────────────────────────

        public void ShowNotification(string message, float duration = 2.5f)
        {
            notificationUI?.Show(message, duration);
        }

        public void ShowMainMenu() => mainMenuPanel?.gameObject.SetActive(true);
        public void HideMainMenu() => mainMenuPanel?.gameObject.SetActive(false);
    }
}
