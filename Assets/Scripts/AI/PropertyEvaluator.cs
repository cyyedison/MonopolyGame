using System.Collections.Generic;
using UnityEngine;

namespace Monopoly
{
    /// <summary>
    /// Scores properties for the AI using expected value, position on board,
    /// monopoly potential, and building ROI.
    /// </summary>
    public static class PropertyEvaluator
    {
        // Rough landing probability weights (higher = more visited)
        private static readonly Dictionary<int, float> LandingWeight = new()
        {
            {  5, 1.3f }, { 15, 1.2f }, { 25, 1.2f }, { 35, 1.1f }, // railroads
            { 24, 1.4f },                                             // Illinois (most landed)
            { 19, 1.3f },                                             // New York
            { 18, 1.2f },                                             // Tennessee
            { 16, 1.2f },                                             // St. James
            { 39, 1.15f},                                             // Boardwalk
            { 37, 1.1f },                                             // Park Place
            {  1, 0.8f }, {  3, 0.8f },                              // Brown (low traffic)
        };

        /// <summary>Score a property (higher = more desirable to buy).</summary>
        public static float ScoreProperty(Property property, Player buyer, BoardManager board)
        {
            if (property == null || property.IsOwned) return 0f;

            float score = 0f;

            // Base rent potential
            if (property.RentByHouses != null && property.RentByHouses.Length > 0)
                score += property.RentByHouses[0] * 3f;

            // Landing weight
            LandingWeight.TryGetValue(property.SquareIndex, out float weight);
            score *= (1f + weight);

            // Monopoly completion bonus
            var groupSquares = board.GetGroupSquares(property.Group);
            int owned = 0;
            foreach (int sq in groupSquares)
            {
                var prop = board.GetProperty(sq);
                if (prop != null && prop.OwnerIndex == buyer.Index) owned++;
            }
            int remaining = groupSquares.Count - owned - 1; // -1 for this property
            if (remaining == 0) score *= 3.5f;  // completes monopoly
            else if (remaining == 1) score *= 1.8f;
            else score *= 1.0f;

            // Afford penalty — don't buy if it leaves < 200 in cash
            int cashAfter = buyer.Money - property.PurchasePrice;
            if (cashAfter < 200) score *= 0.3f;
            if (cashAfter < 0)   score  = 0f;

            // Railroad / utility bonus for collection
            if (property.SquareType == SquareType.Railroad)
            {
                int railroadsOwned = board.CountOwnedRailroads(buyer.Index);
                score += railroadsOwned * 40f;
            }

            return score;
        }

        /// <summary>True if the AI should buy this property at purchase price.</summary>
        public static bool ShouldBuy(Property property, Player buyer, BoardManager board, AIPersonality personality)
        {
            float threshold = personality switch
            {
                AIPersonality.Aggressive    => 10f,
                AIPersonality.Conservative  => 40f,
                AIPersonality.Balanced      => 20f,
                AIPersonality.Trader        => 15f,
                _                           => 20f
            };
            return ScoreProperty(property, buyer, board) >= threshold;
        }

        /// <summary>Calculates maximum auction bid the AI is willing to make.</summary>
        public static int GetMaxBid(Property property, Player buyer, BoardManager board, AIPersonality personality)
        {
            float score       = ScoreProperty(property, buyer, board);
            float multiplier  = personality switch
            {
                AIPersonality.Aggressive    => 1.4f,
                AIPersonality.Conservative  => 0.9f,
                AIPersonality.Balanced      => 1.1f,
                AIPersonality.Trader        => 1.2f,
                _                           => 1.0f
            };

            int maxBid = Mathf.RoundToInt(property.PurchasePrice * multiplier);
            // Never bid more than 80% of available cash
            maxBid = Mathf.Min(maxBid, Mathf.RoundToInt(buyer.Money * 0.8f));
            return maxBid;
        }

        /// <summary>Scores which property to build on next (highest ROI).</summary>
        public static int GetBestBuildTarget(Player player, BoardManager board)
        {
            float bestROI   = 0f;
            int   bestSquare = -1;

            foreach (int sq in player.OwnedPropertySquares)
            {
                var prop = board.GetProperty(sq);
                if (prop == null || !prop.IsBuildable) continue;
                bool monopoly = board.OwnerHasMonopoly(player.Index, prop.Group);
                if (!monopoly) continue;
                if (!prop.CanBuildHouse(true)) continue;
                if (!board.CanBuildHouseEvenly(player.Index, sq)) continue;

                int nextHouses   = prop.HasHotel ? 0 : prop.Houses + 1;
                if (prop.RentByHouses == null || nextHouses >= prop.RentByHouses.Length) continue;

                int currentRent  = prop.HasHotel ? prop.RentByHouses[5] : prop.RentByHouses[prop.Houses];
                int newRent      = prop.RentByHouses[nextHouses];
                int rentIncrease = newRent - currentRent;
                int cost         = nextHouses == MonopolyConstants.MAX_HOUSES_PER_PROPERTY + 1
                                   ? prop.HotelCost
                                   : prop.HouseCost;

                float roi = cost > 0 ? (float)rentIncrease / cost : 0;
                if (roi > bestROI) { bestROI = roi; bestSquare = sq; }
            }
            return bestSquare;
        }

        /// <summary>Scores which mortgaged property to unmortgage first (highest future value).</summary>
        public static int GetBestUnmortgageTarget(Player player, BoardManager board)
        {
            int bestSq    = -1;
            float bestVal = 0f;
            foreach (int sq in player.OwnedPropertySquares)
            {
                var prop = board.GetProperty(sq);
                if (prop == null || !prop.IsMortgaged) continue;
                float val = ScoreProperty(prop, player, board);
                if (val > bestVal) { bestVal = val; bestSq = sq; }
            }
            return bestSq;
        }
    }
}
