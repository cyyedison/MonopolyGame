namespace Monopoly
{
    public static class MonopolyConstants
    {
        // Board
        public const int BOARD_SIZE = 40;
        public const int GO_SQUARE = 0;
        public const int JAIL_SQUARE = 10;
        public const int FREE_PARKING_SQUARE = 20;
        public const int GO_TO_JAIL_SQUARE = 30;

        // Money
        public const int STARTING_MONEY = 1500;
        public const int GO_SALARY = 200;
        public const int GO_LANDING_BONUS = 200;
        public const int JAIL_FINE = 50;
        public const int INCOME_TAX = 200;
        public const int LUXURY_TAX = 100;
        public const int MAX_JAIL_TURNS = 3;

        // Buildings
        public const int MAX_HOUSES = 32;
        public const int MAX_HOTELS = 12;
        public const int HOUSES_PER_HOTEL = 4;
        public const int MAX_HOUSES_PER_PROPERTY = 4;

        // Bank
        public const int BANK_MORTGAGE_RATE = 50;   // percent of mortgage value
        public const int BANK_UNMORTGAGE_INTEREST = 10; // extra percent on top

        // Utilities multipliers
        public const int UTILITY_ONE_MULTIPLIER = 4;
        public const int UTILITY_TWO_MULTIPLIER = 10;

        // Railroad rents
        public static readonly int[] RAILROAD_RENT = { 0, 25, 50, 100, 200 };

        // AI
        public const float AI_DECISION_DELAY = 1.2f;
        public const float AI_MOVE_DELAY = 0.5f;

        // Animation
        public const float TOKEN_MOVE_SPEED = 3.0f;
        public const float TOKEN_STEP_PAUSE = 0.15f;
        public const float DICE_ROLL_DURATION = 1.5f;
        public const float CAMERA_FOLLOW_SPEED = 3.0f;

        // Save
        public const string SAVE_KEY = "MonopolySave";
        public const string SETTINGS_KEY = "MonopolySettings";

        // Scene names
        public const string MAIN_MENU_SCENE = "MainMenu";
        public const string GAME_SCENE = "GameScene";
    }
}
