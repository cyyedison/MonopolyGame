using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Monopoly
{
    public class AuctionUI : MonoBehaviour
    {
        [Header("Info")]
        [SerializeField] private TextMeshProUGUI propertyNameLabel;
        [SerializeField] private TextMeshProUGUI currentBidLabel;
        [SerializeField] private TextMeshProUGUI biddingPlayerLabel;
        [SerializeField] private Slider          bidSlider;
        [SerializeField] private TextMeshProUGUI bidAmountLabel;
        [SerializeField] private TextMeshProUGUI playerBalanceLabel;

        [Header("Buttons")]
        [SerializeField] private Button bidButton;
        [SerializeField] private Button passButton;

        private System.Action<int> _onBid;
        private System.Action      _onPass;
        private int                _minBid;
        private int                _maxBid;

        public void Show(int squareIndex, Property property, int currentBid,
            int biddingPlayerIndex,
            System.Action<int> onBid, System.Action onPass)
        {
            gameObject.SetActive(true);
            _onBid  = onBid;
            _onPass = onPass;
            _minBid = currentBid + 1;

            if (propertyNameLabel   != null) propertyNameLabel.text   = property.Name;
            if (currentBidLabel     != null) currentBidLabel.text     = $"Current Bid: ${currentBid}";
            if (biddingPlayerLabel  != null) biddingPlayerLabel.text  = "Your bid:";

            // Slider range: min bid to double the property price
            _maxBid = property.PurchasePrice * 2;
            if (bidSlider != null)
            {
                bidSlider.minValue = _minBid;
                bidSlider.maxValue = _maxBid;
                bidSlider.value    = _minBid;
                bidSlider.onValueChanged.RemoveAllListeners();
                bidSlider.onValueChanged.AddListener(v =>
                {
                    if (bidAmountLabel != null) bidAmountLabel.text = $"${(int)v}";
                });
            }
            if (bidAmountLabel != null) bidAmountLabel.text = $"${_minBid}";

            bidButton?.onClick.RemoveAllListeners();
            bidButton?.onClick.AddListener(() =>
            {
                int bid = bidSlider != null ? (int)bidSlider.value : _minBid;
                _onBid?.Invoke(bid);
            });

            passButton?.onClick.RemoveAllListeners();
            passButton?.onClick.AddListener(() => _onPass?.Invoke());
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
