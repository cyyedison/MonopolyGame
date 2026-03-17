using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Monopoly
{
    public class GameHUD : MonoBehaviour
    {
        [Header("Player Info")]
        [SerializeField] private PlayerDashboardUI[] playerDashboards; // one per player

        [Header("Dice Display")]
        [SerializeField] private TextMeshProUGUI die1Label;
        [SerializeField] private TextMeshProUGUI die2Label;
        [SerializeField] private GameObject      diceDisplay;

        [Header("Turn Indicator")]
        [SerializeField] private TextMeshProUGUI turnLabel;
        [SerializeField] private Image           currentPlayerIndicator;

        [Header("Action Buttons")]
        [SerializeField] private Button rollDiceButton;
        [SerializeField] private Button buildButton;
        [SerializeField] private Button mortgageButton;
        [SerializeField] private Button tradeButton;
        [SerializeField] private Button endTurnButton;
        [SerializeField] private Button menuButton;

        // Callbacks set by GameManager
        private System.Action _onRollDice;
        private System.Action _onBuild;
        private System.Action _onMortgage;
        private System.Action _onTrade;
        private System.Action _onEndTurn;
        private System.Action _onMenu;

        private void Awake()
        {
            rollDiceButton?.onClick.AddListener(() => _onRollDice?.Invoke());
            buildButton?.onClick.AddListener(()    => _onBuild?.Invoke());
            mortgageButton?.onClick.AddListener(() => _onMortgage?.Invoke());
            tradeButton?.onClick.AddListener(()   => _onTrade?.Invoke());
            endTurnButton?.onClick.AddListener(()  => _onEndTurn?.Invoke());
            menuButton?.onClick.AddListener(()     => _onMenu?.Invoke());
        }

        public void SetCallbacks(
            System.Action onRoll, System.Action onBuild, System.Action onMortgage,
            System.Action onTrade, System.Action onEndTurn, System.Action onMenu)
        {
            _onRollDice = onRoll;
            _onBuild    = onBuild;
            _onMortgage = onMortgage;
            _onTrade    = onTrade;
            _onEndTurn  = onEndTurn;
            _onMenu     = onMenu;
        }

        public void UpdateDisplay(Player[] players, int currentPlayerIndex)
        {
            for (int i = 0; i < players.Length && i < playerDashboards.Length; i++)
                playerDashboards[i]?.UpdateDisplay(players[i]);

            if (turnLabel != null)
                turnLabel.text = $"{players[currentPlayerIndex].Name}'s Turn";
        }

        public void ShowDiceResult(int die1, int die2)
        {
            if (diceDisplay != null) diceDisplay.SetActive(true);
            if (die1Label != null) die1Label.text = die1.ToString();
            if (die2Label != null) die2Label.text = die2.ToString();
        }

        public void SetRollButtonActive(bool active)
        {
            rollDiceButton?.gameObject.SetActive(active);
        }

        public void SetPostRollButtonsActive(bool active)
        {
            buildButton?.gameObject.SetActive(active);
            mortgageButton?.gameObject.SetActive(active);
            tradeButton?.gameObject.SetActive(active);
            endTurnButton?.gameObject.SetActive(active);
        }

        public void SetAllButtonsInteractable(bool interactable)
        {
            rollDiceButton?.gameObject.SetActive(interactable);
            buildButton?.gameObject.SetActive(interactable);
            mortgageButton?.gameObject.SetActive(interactable);
            tradeButton?.gameObject.SetActive(interactable);
            endTurnButton?.gameObject.SetActive(interactable);
        }
    }
}
