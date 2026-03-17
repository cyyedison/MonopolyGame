using UnityEngine;

namespace Monopoly
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Monopoly/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [Header("Starting Money")]
        public int startingMoney = 1500;
        public int goSalary      = 200;

        [Header("Buildings")]
        public int totalHouses   = 32;
        public int totalHotels   = 12;

        [Header("Jail")]
        public int jailFine      = 50;
        public int maxJailTurns  = 3;

        [Header("Taxes")]
        public int incomeTax     = 200;
        public int luxuryTax     = 100;

        [Header("AI")]
        public AIPersonality aiPersonality = AIPersonality.Balanced;
        public float aiDecisionDelay       = 1.2f;

        [Header("Animation")]
        public float tokenMoveSpeed        = 3.0f;
        public float tokenStepPause        = 0.15f;
        public float diceRollDuration      = 1.5f;
        public float cameraFollowSpeed     = 3.0f;

        [Header("Token Colors")]
        public Color humanPlayerColor      = new Color(0.2f, 0.5f, 1.0f);
        public Color aiPlayerColor         = new Color(1.0f, 0.3f, 0.3f);

        [Header("Token Names")]
        public string humanPlayerName      = "You";
        public string aiPlayerName         = "Opponent";
    }
}
