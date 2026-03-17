using System.Collections.Generic;
using UnityEngine;

namespace Monopoly
{
    /// <summary>
    /// Central AI decision engine.  All AI choices flow through here.
    /// Accessed as a singleton so TradeManager and AuctionManager can call it.
    /// </summary>
    public class AIDecisionEngine : MonoBehaviour
    {
        public static AIDecisionEngine Instance { get; private set; }

        [SerializeField] private AIPersonality personality = AIPersonality.Balanced;

        private BoardManager _board;
        private BankManager  _bank;
        private Player[]     _players;

        public void Initialise(BoardManager board, BankManager bank, Player[] players, GameConfig config)
        {
            Instance    = this;
            _board      = board;
            _bank       = bank;
            _players    = players;
            personality = config.aiPersonality;
        }

        // ─── Buy decision ─────────────────────────────────────────────────────

        public bool ShouldBuyProperty(Player ai, Property property)
        {
            return PropertyEvaluator.ShouldBuy(property, ai, _board, personality);
        }

        // ─── Auction bid ──────────────────────────────────────────────────────

        /// <returns>A bid amount > currentBid if the AI wants to bid, or ≤ currentBid to pass.</returns>
        public int GetAuctionBid(Player ai, Property property, int currentBid)
        {
            int maxBid = PropertyEvaluator.GetMaxBid(property, ai, _board, personality);
            if (maxBid <= currentBid) return 0;  // pass

            // Incremental bidding: bid just enough to stay ahead
            int increment = Mathf.Max(10, Mathf.RoundToInt((maxBid - currentBid) * 0.3f));
            int bid = Mathf.Min(currentBid + increment, maxBid);
            return bid > currentBid ? bid : 0;
        }

        // ─── Trade evaluation ─────────────────────────────────────────────────

        public static bool EvaluateTrade(Player receiver, TradeOffer offer, BoardManager board)
        {
            // Calculate net value change for receiver
            int valueGained = 0;
            int valueLost   = 0;

            foreach (int sq in offer.requestedPropertySquares)
            {
                var prop = board.GetProperty(sq);
                if (prop != null) valueLost += prop.PurchasePrice;
            }
            valueLost += offer.requestedMoney;

            foreach (int sq in offer.offeredPropertySquares)
            {
                var prop = board.GetProperty(sq);
                if (prop != null) valueGained += prop.PurchasePrice;
            }
            valueGained += offer.offeredMoney;

            // Accept if we gain more than we lose (with a small preference for cash)
            float netValue = valueGained - valueLost * 0.9f;

            // Bonus if trade gives us a monopoly
            var tempOwned = new HashSet<int>(receiver.OwnedPropertySquares);
            tempOwned.ExceptWith(offer.requestedPropertySquares);
            foreach (int sq in offer.offeredPropertySquares) tempOwned.Add(sq);

            foreach (PropertyGroup group in System.Enum.GetValues(typeof(PropertyGroup)))
            {
                if (group == PropertyGroup.None) continue;
                var groupSquares = board.GetGroupSquares(group);
                if (groupSquares.Count == 0) continue;
                bool hasMonopoly = true;
                foreach (int sq in groupSquares)
                    if (!tempOwned.Contains(sq)) { hasMonopoly = false; break; }
                if (hasMonopoly) netValue += 500f;
            }

            return netValue >= 0;
        }

        // ─── Build decision ───────────────────────────────────────────────────

        public bool ShouldBuild(Player ai)
        {
            // Check if AI has a monopoly and enough cash buffer
            int cashBuffer = personality switch
            {
                AIPersonality.Aggressive    => 100,
                AIPersonality.Conservative  => 500,
                AIPersonality.Balanced      => 300,
                AIPersonality.Trader        => 200,
                _                           => 300
            };

            if (ai.Money <= cashBuffer) return false;
            int target = PropertyEvaluator.GetBestBuildTarget(ai, _board);
            return target >= 0;
        }

        public int GetBuildTarget(Player ai) =>
            PropertyEvaluator.GetBestBuildTarget(ai, _board);

        // ─── Mortgage decision ────────────────────────────────────────────────

        /// <summary>Returns list of square indices to mortgage to raise targetAmount.</summary>
        public List<int> GetMortgagePlan(Player ai, int targetAmount)
        {
            var plan       = new List<int>();
            int raised     = 0;

            // Sort by lowest value first (keep the best properties)
            var candidates = new List<(int sq, int val)>();
            foreach (int sq in ai.OwnedPropertySquares)
            {
                var prop = _board.GetProperty(sq);
                if (prop != null && !prop.IsMortgaged && prop.Houses == 0 && !prop.HasHotel)
                    candidates.Add((sq, prop.MortgageValue));
            }
            candidates.Sort((a, b) => a.val.CompareTo(b.val));

            foreach (var (sq, val) in candidates)
            {
                if (raised >= targetAmount) break;
                plan.Add(sq);
                raised += val;
            }

            return plan;
        }

        // ─── Trade proposal (AI initiates trade) ──────────────────────────────

        public TradeOffer BuildTradeOffer(Player ai, Player[] allPlayers)
        {
            // Look for an opportunity to complete a monopoly
            foreach (var monopolies in GetMonopolyOpportunities(ai))
            {
                var (wantSquare, giveSquare) = monopolies;
                if (wantSquare < 0 || giveSquare < 0) continue;

                var want = _board.GetProperty(wantSquare);
                var give = _board.GetProperty(giveSquare);
                if (want == null || give == null) continue;

                Player target = _players[want.OwnerIndex];

                int priceDiff = want.PurchasePrice - give.PurchasePrice;
                int offerMoney = priceDiff > 0 ? priceDiff + 50 : 0;

                if (!ai.CanAfford(give.PurchasePrice + offerMoney)) continue;

                return new TradeOffer
                {
                    proposerIndex              = ai.Index,
                    receiverIndex              = target.Index,
                    requestedPropertySquares   = new List<int>{ wantSquare },
                    offeredPropertySquares     = new List<int>{ giveSquare },
                    offeredMoney               = offerMoney
                };
            }
            return null;
        }

        private List<(int want, int give)> GetMonopolyOpportunities(Player ai)
        {
            var result = new List<(int, int)>();
            foreach (PropertyGroup group in System.Enum.GetValues(typeof(PropertyGroup)))
            {
                if (group == PropertyGroup.None) continue;
                var groupSquares = _board.GetGroupSquares(group);
                if (groupSquares.Count == 0) continue;

                int aiOwned    = 0;
                int missingSquare = -1;
                bool blockable = true;

                foreach (int sq in groupSquares)
                {
                    var prop = _board.GetProperty(sq);
                    if (prop == null) { blockable = false; break; }
                    if (prop.OwnerIndex == ai.Index) aiOwned++;
                    else if (prop.IsOwned) missingSquare = sq;
                    else { blockable = false; break; } // bank-owned, can't trade
                }

                if (!blockable || missingSquare < 0) continue;
                if (aiOwned != groupSquares.Count - 1) continue; // need exactly 1 more

                // Find a property we own that we'd be willing to give
                int giveSquare = FindTradableProperty(ai, group);
                if (giveSquare >= 0)
                    result.Add((missingSquare, giveSquare));
            }
            return result;
        }

        private int FindTradableProperty(Player ai, PropertyGroup excludeGroup)
        {
            int bestSq  = -1;
            float bestScore = float.MaxValue;

            foreach (int sq in ai.OwnedPropertySquares)
            {
                var prop = _board.GetProperty(sq);
                if (prop == null || prop.Group == excludeGroup) continue;
                if (prop.Houses > 0 || prop.HasHotel) continue;  // don't trade built props
                if (prop.IsMortgaged) continue;

                // Don't trade if we nearly own the group
                var groupSquares = _board.GetGroupSquares(prop.Group);
                int owned = 0;
                foreach (int g in groupSquares)
                    if (_board.GetProperty(g)?.OwnerIndex == ai.Index) owned++;
                if (owned >= groupSquares.Count - 1) continue;  // too valuable

                float score = PropertyEvaluator.ScoreProperty(prop, ai, _board);
                if (score < bestScore) { bestScore = score; bestSq = sq; }
            }
            return bestSq;
        }

        // ─── Jail escape decision ─────────────────────────────────────────────

        public JailEscapeMethod DecideJailEscape(Player ai)
        {
            if (ai.GetOutOfJailCards > 0) return JailEscapeMethod.UseCard;

            // Aggressive pays immediately; others wait for doubles (save cash)
            if (personality == AIPersonality.Aggressive) return JailEscapeMethod.PayFine;
            if (ai.Money < 200) return JailEscapeMethod.RollDoubles;
            if (ai.JailTurns >= MonopolyConstants.MAX_JAIL_TURNS - 1) return JailEscapeMethod.PayFine;

            return JailEscapeMethod.RollDoubles;
        }
    }
}
