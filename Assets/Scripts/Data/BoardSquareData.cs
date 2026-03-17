using UnityEngine;

namespace Monopoly
{
    [CreateAssetMenu(fileName = "BoardSquareData", menuName = "Monopoly/Board Square Data")]
    public class BoardSquareData : ScriptableObject
    {
        [Header("Identity")]
        public int squareIndex;
        public string squareName;
        public SquareType squareType;

        [Header("Property")]
        public PropertyGroup propertyGroup;
        public int purchasePrice;
        public int mortgageValue;
        public int[] rentByHouses; // index 0=base, 1=1house, 2=2house, 3=3house, 4=4house, 5=hotel
        public int houseCost;
        public int hotelCost;

        [Header("Tax / Other")]
        public int taxAmount;

        [Header("Card")]
        public CardType cardType; // for Chance and CommunityChest squares

        [Header("Visual")]
        public Color groupColor;
        public Sprite squareSprite;
    }

    // Runtime board data for all 40 squares — created in code to avoid needing 40 asset files
    public static class DefaultBoardData
    {
        public static BoardSquareDefinition[] GetSquares()
        {
            return new BoardSquareDefinition[]
            {
                // 0
                new BoardSquareDefinition(0,  "GO",                       SquareType.Go,             PropertyGroup.None,     0,   0,   null,   0,   0),
                // 1-3 Brown
                new BoardSquareDefinition(1,  "Mediterranean Avenue",     SquareType.Property,       PropertyGroup.Brown,    60,  30,  new int[]{2,10,30,90,160,250},   50, 50),
                new BoardSquareDefinition(2,  "Community Chest",          SquareType.CommunityChest, PropertyGroup.None,     0,   0,   null,   0,   0),
                new BoardSquareDefinition(3,  "Baltic Avenue",            SquareType.Property,       PropertyGroup.Brown,    60,  30,  new int[]{4,20,60,180,320,450},  50, 50),
                new BoardSquareDefinition(4,  "Income Tax",               SquareType.IncomeTax,      PropertyGroup.None,     0,   0,   null,   0,   0, 200),
                // 5 Railroad
                new BoardSquareDefinition(5,  "Reading Railroad",         SquareType.Railroad,       PropertyGroup.Railroad, 200, 100, null,   0,   0),
                // 6-9 Light Blue
                new BoardSquareDefinition(6,  "Oriental Avenue",          SquareType.Property,       PropertyGroup.LightBlue,100, 50,  new int[]{6,30,90,270,400,550},  50, 50),
                new BoardSquareDefinition(7,  "Chance",                   SquareType.Chance,         PropertyGroup.None,     0,   0,   null,   0,   0),
                new BoardSquareDefinition(8,  "Vermont Avenue",           SquareType.Property,       PropertyGroup.LightBlue,100, 50,  new int[]{6,30,90,270,400,550},  50, 50),
                new BoardSquareDefinition(9,  "Connecticut Avenue",       SquareType.Property,       PropertyGroup.LightBlue,120, 60,  new int[]{8,40,100,300,450,600}, 50, 50),
                // 10 Jail
                new BoardSquareDefinition(10, "Jail / Just Visiting",     SquareType.JailVisiting,   PropertyGroup.None,     0,   0,   null,   0,   0),
                // 11-14 Pink
                new BoardSquareDefinition(11, "St. Charles Place",        SquareType.Property,       PropertyGroup.Pink,     140, 70,  new int[]{10,50,150,450,625,750},  100,100),
                new BoardSquareDefinition(12, "Electric Company",         SquareType.Utility,        PropertyGroup.Utility,  150, 75,  null,   0,   0),
                new BoardSquareDefinition(13, "States Avenue",            SquareType.Property,       PropertyGroup.Pink,     140, 70,  new int[]{10,50,150,450,625,750},  100,100),
                new BoardSquareDefinition(14, "Virginia Avenue",          SquareType.Property,       PropertyGroup.Pink,     160, 80,  new int[]{12,60,180,500,700,900},  100,100),
                // 15 Railroad
                new BoardSquareDefinition(15, "Pennsylvania Railroad",    SquareType.Railroad,       PropertyGroup.Railroad, 200, 100, null,   0,   0),
                // 16-19 Orange
                new BoardSquareDefinition(16, "St. James Place",          SquareType.Property,       PropertyGroup.Orange,   180, 90,  new int[]{14,70,200,550,750,950},  100,100),
                new BoardSquareDefinition(17, "Community Chest",          SquareType.CommunityChest, PropertyGroup.None,     0,   0,   null,   0,   0),
                new BoardSquareDefinition(18, "Tennessee Avenue",         SquareType.Property,       PropertyGroup.Orange,   180, 90,  new int[]{14,70,200,550,750,950},  100,100),
                new BoardSquareDefinition(19, "New York Avenue",          SquareType.Property,       PropertyGroup.Orange,   200, 100, new int[]{16,80,220,600,800,1000}, 100,100),
                // 20 Free Parking
                new BoardSquareDefinition(20, "Free Parking",             SquareType.FreeParking,    PropertyGroup.None,     0,   0,   null,   0,   0),
                // 21-24 Red
                new BoardSquareDefinition(21, "Kentucky Avenue",          SquareType.Property,       PropertyGroup.Red,      220, 110, new int[]{18,90,250,700,875,1050}, 150,150),
                new BoardSquareDefinition(22, "Chance",                   SquareType.Chance,         PropertyGroup.None,     0,   0,   null,   0,   0),
                new BoardSquareDefinition(23, "Indiana Avenue",           SquareType.Property,       PropertyGroup.Red,      220, 110, new int[]{18,90,250,700,875,1050}, 150,150),
                new BoardSquareDefinition(24, "Illinois Avenue",          SquareType.Property,       PropertyGroup.Red,      240, 120, new int[]{20,100,300,750,925,1100},150,150),
                // 25 Railroad
                new BoardSquareDefinition(25, "B&O Railroad",             SquareType.Railroad,       PropertyGroup.Railroad, 200, 100, null,   0,   0),
                // 26-29 Yellow
                new BoardSquareDefinition(26, "Atlantic Avenue",          SquareType.Property,       PropertyGroup.Yellow,   260, 130, new int[]{22,110,330,800,975,1150},150,150),
                new BoardSquareDefinition(27, "Ventnor Avenue",           SquareType.Property,       PropertyGroup.Yellow,   260, 130, new int[]{22,110,330,800,975,1150},150,150),
                new BoardSquareDefinition(28, "Water Works",              SquareType.Utility,        PropertyGroup.Utility,  150, 75,  null,   0,   0),
                new BoardSquareDefinition(29, "Marvin Gardens",           SquareType.Property,       PropertyGroup.Yellow,   280, 140, new int[]{24,120,360,850,1025,1200},150,150),
                // 30 Go To Jail
                new BoardSquareDefinition(30, "Go To Jail",               SquareType.GoToJail,       PropertyGroup.None,     0,   0,   null,   0,   0),
                // 31-34 Green
                new BoardSquareDefinition(31, "Pacific Avenue",           SquareType.Property,       PropertyGroup.Green,    300, 150, new int[]{26,130,390,900,1100,1275},200,200),
                new BoardSquareDefinition(32, "North Carolina Avenue",    SquareType.Property,       PropertyGroup.Green,    300, 150, new int[]{26,130,390,900,1100,1275},200,200),
                new BoardSquareDefinition(33, "Community Chest",          SquareType.CommunityChest, PropertyGroup.None,     0,   0,   null,   0,   0),
                new BoardSquareDefinition(34, "Pennsylvania Avenue",      SquareType.Property,       PropertyGroup.Green,    320, 160, new int[]{28,150,450,1000,1200,1400},200,200),
                // 35 Railroad
                new BoardSquareDefinition(35, "Short Line Railroad",      SquareType.Railroad,       PropertyGroup.Railroad, 200, 100, null,   0,   0),
                // 36-39
                new BoardSquareDefinition(36, "Chance",                   SquareType.Chance,         PropertyGroup.None,     0,   0,   null,   0,   0),
                new BoardSquareDefinition(37, "Park Place",               SquareType.Property,       PropertyGroup.DarkBlue, 350, 175, new int[]{35,175,500,1100,1300,1500},200,200),
                new BoardSquareDefinition(38, "Luxury Tax",               SquareType.LuxuryTax,      PropertyGroup.None,     0,   0,   null,   0,   0,  100),
                new BoardSquareDefinition(39, "Boardwalk",                SquareType.Property,       PropertyGroup.DarkBlue, 400, 200, new int[]{50,200,600,1400,1700,2000},200,200),
            };
        }
    }

    [System.Serializable]
    public class BoardSquareDefinition
    {
        public int index;
        public string name;
        public SquareType squareType;
        public PropertyGroup propertyGroup;
        public int purchasePrice;
        public int mortgageValue;
        public int[] rentByHouses;
        public int houseCost;
        public int hotelCost;
        public int taxAmount;

        public BoardSquareDefinition(int index, string name, SquareType type, PropertyGroup group,
            int price, int mortgage, int[] rent, int houseCost, int hotelCost, int tax = 0)
        {
            this.index         = index;
            this.name          = name;
            this.squareType    = type;
            this.propertyGroup = group;
            this.purchasePrice = price;
            this.mortgageValue = mortgage;
            this.rentByHouses  = rent;
            this.houseCost     = houseCost;
            this.hotelCost     = hotelCost;
            this.taxAmount     = tax;
        }
    }
}
