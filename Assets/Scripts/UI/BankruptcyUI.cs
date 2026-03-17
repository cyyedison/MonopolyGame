using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Monopoly
{
    public class BankruptcyUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI titleLabel;
        [SerializeField] private TextMeshProUGUI messageLabel;
        [SerializeField] private Button          confirmButton;

        public void Show(Player player, System.Action onConfirm)
        {
            gameObject.SetActive(true);

            if (titleLabel   != null) titleLabel.text   = "Bankruptcy!";
            if (messageLabel != null)
                messageLabel.text = $"{player.Name} has gone bankrupt and is eliminated from the game.";

            confirmButton?.onClick.RemoveAllListeners();
            confirmButton?.onClick.AddListener(() => { Hide(); onConfirm?.Invoke(); });
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
