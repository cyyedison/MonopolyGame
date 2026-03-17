using System.Collections.Generic;

namespace Monopoly
{
    [System.Serializable]
    public class TradeOffer
    {
        public int proposerIndex;
        public int receiverIndex;

        // What proposer offers
        public List<int> offeredPropertySquares = new List<int>();
        public int offeredMoney;
        public bool offeredGetOutOfJailCard;

        // What proposer wants
        public List<int> requestedPropertySquares = new List<int>();
        public int requestedMoney;
        public bool requestedGetOutOfJailCard;

        public bool IsValid(Player proposer, Player receiver)
        {
            // Validate proposer has what they offer
            if (offeredMoney > proposer.Money) return false;
            foreach (int sq in offeredPropertySquares)
                if (!proposer.OwnedPropertySquares.Contains(sq)) return false;
            if (offeredGetOutOfJailCard && proposer.GetOutOfJailCards == 0) return false;

            // Validate receiver has what is requested
            if (requestedMoney > receiver.Money) return false;
            foreach (int sq in requestedPropertySquares)
                if (!receiver.OwnedPropertySquares.Contains(sq)) return false;
            if (requestedGetOutOfJailCard && receiver.GetOutOfJailCards == 0) return false;

            return true;
        }
    }
}
