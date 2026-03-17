using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Monopoly
{
    public class TradeUI : MonoBehaviour
    {
        [Header("Labels")]
        [SerializeField] private TextMeshProUGUI proposerLabel;
        [SerializeField] private TextMeshProUGUI receiverLabel;
        [SerializeField] private TextMeshProUGUI offeredMoneyLabel;
        [SerializeField] private TextMeshProUGUI requestedMoneyLabel;
        [SerializeField] private TextMeshProUGUI offeredPropsLabel;
        [SerializeField] private TextMeshProUGUI requestedPropsLabel;
        [SerializeField] private TextMeshProUGUI summaryLabel;

        [Header("Buttons")]
        [SerializeField] private Button acceptButton;
        [SerializeField] private Button rejectButton;

        private BoardManager _board;

        public void Initialise(BoardManager board)
        {
            _board = board;
        }

        public void Show(TradeOffer offer, System.Action onAccept, System.Action onReject)
        {
            gameObject.SetActive(true);

            if (proposerLabel != null)
                proposerLabel.text = $"From: Player {offer.proposerIndex + 1}";
            if (receiverLabel != null)
                receiverLabel.text = $"To: You";

            if (offeredMoneyLabel != null)
                offeredMoneyLabel.text = offer.offeredMoney > 0 ? $"${offer.offeredMoney}" : "-";

            if (requestedMoneyLabel != null)
                requestedMoneyLabel.text = offer.requestedMoney > 0 ? $"${offer.requestedMoney}" : "-";

            if (offeredPropsLabel != null)
                offeredPropsLabel.text = FormatProperties(offer.offeredPropertySquares);

            if (requestedPropsLabel != null)
                requestedPropsLabel.text = FormatProperties(offer.requestedPropertySquares);

            acceptButton?.onClick.RemoveAllListeners();
            acceptButton?.onClick.AddListener(() => { Hide(); onAccept?.Invoke(); });

            rejectButton?.onClick.RemoveAllListeners();
            rejectButton?.onClick.AddListener(() => { Hide(); onReject?.Invoke(); });
        }

        private string FormatProperties(List<int> squares)
        {
            if (squares == null || squares.Count == 0) return "None";
            var sb = new System.Text.StringBuilder();
            foreach (int sq in squares)
            {
                var def = DefaultBoardData.GetSquares()[sq];
                sb.AppendLine($"• {def.name}");
            }
            return sb.ToString().TrimEnd();
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
