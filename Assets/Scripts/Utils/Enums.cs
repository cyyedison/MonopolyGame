namespace Monopoly
{
    public enum GameState
    {
        MainMenu,
        GameSetup,
        PlayerTurn,
        RollingDice,
        TokenMoving,
        LandedOnSquare,
        PropertyPurchaseDecision,
        Auction,
        PayingRent,
        DrawingCard,
        GoToJail,
        InJail,
        BuildingPhase,
        MortgagePhase,
        TradeNegotiation,
        BankruptcyResolution,
        GameOver
    }

    public enum SquareType
    {
        Go,
        Property,
        CommunityChest,
        IncomeTax,
        Railroad,
        Chance,
        JailVisiting,
        Utility,
        FreeParking,
        GoToJail,
        LuxuryTax
    }

    public enum PropertyGroup
    {
        None,
        Brown,
        LightBlue,
        Pink,
        Orange,
        Red,
        Yellow,
        Green,
        DarkBlue,
        Railroad,
        Utility
    }

    public enum PlayerType
    {
        Human,
        AI
    }

    public enum AIPersonality
    {
        Aggressive,
        Conservative,
        Balanced,
        Trader
    }

    public enum JailEscapeMethod
    {
        PayFine,
        UseCard,
        RollDoubles
    }

    public enum CardType
    {
        Chance,
        CommunityChest
    }

    public enum CardEffect
    {
        MoveTo,
        MoveSpaces,
        CollectMoney,
        PayMoney,
        PayPerHouse,
        GoToJail,
        GetOutOfJail,
        MoveToNearest,
        CollectFromPlayers,
        PayToPlayers,
        MoveToNearestRailroad,
        MoveToNearestUtility
    }

    public enum BuildingType
    {
        None,
        House,
        Hotel
    }

    public enum TurnPhase
    {
        PreRoll,
        PostRoll,
        Ended
    }
}
