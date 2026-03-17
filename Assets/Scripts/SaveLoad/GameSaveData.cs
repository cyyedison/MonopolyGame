using System.Collections.Generic;

namespace Monopoly
{
    [System.Serializable]
    public class GameSaveData
    {
        public int turnNumber;
        public int currentPlayerIndex;
        public int bankHouses;
        public int bankHotels;

        public PlayerSaveData[]    players;
        public PropertySaveData[]  properties;
        public int[]               chanceOrder;
        public int[]               communityChestOrder;
        public int                 chanceIndex;
        public int                 communityChestIndex;
    }

    [System.Serializable]
    public class PlayerSaveData
    {
        public int    index;
        public string name;
        public int    playerType;      // 0=Human, 1=AI
        public int    money;
        public int    squareIndex;
        public bool   isInJail;
        public int    jailTurns;
        public int    getOutOfJailCards;
        public bool   isBankrupt;
        public int    doublesCount;
        public List<int> ownedPropertySquares;
    }

    [System.Serializable]
    public class PropertySaveData
    {
        public int  squareIndex;
        public int  ownerIndex;
        public bool isMortgaged;
        public int  houses;
        public bool hasHotel;
    }
}
