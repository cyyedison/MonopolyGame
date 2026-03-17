using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Monopoly
{
    public class JailUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI titleLabel;
        [SerializeField] private TextMeshProUGUI messageLabel;
        [SerializeField] private Button          payFineButton;
        [SerializeField] private Button          useCardButton;
        [SerializeField] private Button          rollDoublesButton;
        [SerializeField] private TextMeshProUGUI payFineLabel;

        public void Show(Player player,
            System.Action onPayFine, System.Action onUseCard, System.Action onRollDoubles)
        {
            gameObject.SetActive(true);

            if (titleLabel   != null) titleLabel.text   = "You're in Jail!";
            if (messageLabel != null)
                messageLabel.text = $"Turn {player.JailTurns + 1} of {MonopolyConstants.MAX_JAIL_TURNS}";
            if (payFineLabel != null)
                payFineLabel.text = $"Pay ${MonopolyConstants.JAIL_FINE} Fine";

            // Pay fine
            bool canPay = player.CanAfford(MonopolyConstants.JAIL_FINE);
            payFineButton?.gameObject.SetActive(canPay);
            payFineButton?.onClick.RemoveAllListeners();
            payFineButton?.onClick.AddListener(() => { Hide(); onPayFine?.Invoke(); });

            // Use card
            bool hasCard = player.GetOutOfJailCards > 0;
            useCardButton?.gameObject.SetActive(hasCard);
            useCardButton?.onClick.RemoveAllListeners();
            useCardButton?.onClick.AddListener(() => { Hide(); onUseCard?.Invoke(); });

            // Roll doubles
            rollDoublesButton?.onClick.RemoveAllListeners();
            rollDoublesButton?.onClick.AddListener(() => { Hide(); onRollDoubles?.Invoke(); });
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
