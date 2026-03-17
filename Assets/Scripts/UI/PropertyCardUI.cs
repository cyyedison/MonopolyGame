using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Monopoly
{
    /// <summary>
    /// Shown when a player lands on an unowned property.
    /// Displays property details and offers Buy or Auction.
    /// </summary>
    public class PropertyCardUI : MonoBehaviour
    {
        [Header("Property Info")]
        [SerializeField] private TextMeshProUGUI propertyNameLabel;
        [SerializeField] private TextMeshProUGUI priceLabel;
        [SerializeField] private TextMeshProUGUI rentLabel;
        [SerializeField] private TextMeshProUGUI mortgageLabel;
        [SerializeField] private TextMeshProUGUI houseCostLabel;
        [SerializeField] private TextMeshProUGUI rentBreakdownLabel;
        [SerializeField] private Image           colorBar;
        [SerializeField] private Image           propertyIcon;

        [Header("Player Info")]
        [SerializeField] private TextMeshProUGUI playerBalanceLabel;
        [SerializeField] private TextMeshProUGUI balanceAfterLabel;

        [Header("Buttons")]
        [SerializeField] private Button buyButton;
        [SerializeField] private Button auctionButton;

        [Header("Group Colors")]
        [SerializeField] private Color[] groupColors = new Color[]
        {
            Color.white,                                          // None
            new Color(0.55f, 0.27f, 0.07f),                      // Brown
            new Color(0.53f, 0.81f, 0.98f),                      // LightBlue
            new Color(0.85f, 0.44f, 0.84f),                      // Pink
            new Color(1f, 0.55f, 0f),                             // Orange
            new Color(0.9f, 0.1f, 0.1f),                         // Red
            new Color(0.93f, 0.93f, 0.05f),                      // Yellow
            new Color(0.1f, 0.6f, 0.1f),                         // Green
            new Color(0f, 0f, 0.8f),                              // DarkBlue
            new Color(0.5f, 0.5f, 0.5f),                          // Railroad
            new Color(0.8f, 0.8f, 0.2f),                          // Utility
        };

        public void Show(int squareIndex, Property property, Player player,
            System.Action onBuy, System.Action onAuction)
        {
            gameObject.SetActive(true);

            // Property details
            if (propertyNameLabel != null) propertyNameLabel.text = property.Name;
            if (priceLabel        != null) priceLabel.text        = $"${property.PurchasePrice}";
            if (mortgageLabel     != null) mortgageLabel.text     = $"Mortgage: ${property.MortgageValue}";
            if (houseCostLabel    != null) houseCostLabel.text    = property.IsBuildable
                ? $"House: ${property.HouseCost}  Hotel: ${property.HotelCost}"
                : "";

            // Rent breakdown
            if (rentBreakdownLabel != null && property.RentByHouses != null)
            {
                var sb = new System.Text.StringBuilder();
                sb.AppendLine($"Base Rent: ${property.RentByHouses[0]}");
                if (property.IsBuildable)
                {
                    for (int i = 1; i <= 4; i++)
                        if (i < property.RentByHouses.Length)
                            sb.AppendLine($"With {i} House{(i>1?"s","")}: ${property.RentByHouses[i]}");
                    if (property.RentByHouses.Length > 5)
                        sb.AppendLine($"With Hotel: ${property.RentByHouses[5]}");
                }
                rentBreakdownLabel.text = sb.ToString();
            }

            // Color bar
            if (colorBar != null && (int)property.Group < groupColors.Length)
                colorBar.color = groupColors[(int)property.Group];

            // Balance info
            if (playerBalanceLabel != null) playerBalanceLabel.text = $"Your Balance: ${player.Money}";
            if (balanceAfterLabel  != null) balanceAfterLabel.text  =
                $"After Purchase: ${player.Money - property.PurchasePrice}";

            // Button interactability
            bool canAfford = player.CanAfford(property.PurchasePrice);
            if (buyButton     != null)
            {
                buyButton.interactable = canAfford;
                buyButton.onClick.RemoveAllListeners();
                buyButton.onClick.AddListener(() => { Hide(); onBuy?.Invoke(); });
            }
            if (auctionButton != null)
            {
                auctionButton.onClick.RemoveAllListeners();
                auctionButton.onClick.AddListener(() => { Hide(); onAuction?.Invoke(); });
            }
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
