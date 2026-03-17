using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Monopoly
{
    public class PlayerDashboardUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameLabel;
        [SerializeField] private TextMeshProUGUI moneyLabel;
        [SerializeField] private TextMeshProUGUI propertiesLabel;
        [SerializeField] private Image           avatarImage;
        [SerializeField] private Image           turnHighlight;
        [SerializeField] private GameObject      jailIcon;
        [SerializeField] private GameObject      bankruptIcon;
        [SerializeField] private Color           activeColor   = Color.yellow;
        [SerializeField] private Color           inactiveColor = Color.gray;

        public void UpdateDisplay(Player player)
        {
            if (nameLabel  != null) nameLabel.text       = player.Name;
            if (moneyLabel != null) moneyLabel.text       = $"${player.Money:N0}";
            if (propertiesLabel != null)
                propertiesLabel.text = $"{player.OwnedPropertySquares.Count} properties";
            if (jailIcon     != null) jailIcon.SetActive(player.IsInJail);
            if (bankruptIcon != null) bankruptIcon.SetActive(player.IsBankrupt);
        }

        public void SetActive(bool isActive)
        {
            if (turnHighlight != null)
                turnHighlight.color = isActive ? activeColor : inactiveColor;
        }
    }
}
