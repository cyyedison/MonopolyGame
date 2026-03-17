using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Monopoly
{
    public class MortgageUI : MonoBehaviour
    {
        [SerializeField] private Transform      listContainer;
        [SerializeField] private MortgageRowUI  rowPrefab;
        [SerializeField] private TextMeshProUGUI playerMoneyLabel;
        [SerializeField] private Button          closeButton;

        private Player       _player;
        private BoardManager _board;
        private BankManager  _bank;
        private System.Action _onClose;
        private List<MortgageRowUI> _rows = new List<MortgageRowUI>();

        public void Show(Player player, BoardManager board, BankManager bank, System.Action onClose)
        {
            _player  = player;
            _board   = board;
            _bank    = bank;
            _onClose = onClose;

            gameObject.SetActive(true);
            Refresh();

            closeButton?.onClick.RemoveAllListeners();
            closeButton?.onClick.AddListener(() => { Hide(); _onClose?.Invoke(); });
        }

        private void Refresh()
        {
            foreach (var r in _rows) Destroy(r.gameObject);
            _rows.Clear();

            if (playerMoneyLabel != null) playerMoneyLabel.text = $"${_player.Money}";

            foreach (int sq in _player.OwnedPropertySquares)
            {
                var prop = _board.GetProperty(sq);
                if (prop == null || rowPrefab == null || listContainer == null) continue;
                var row = Instantiate(rowPrefab, listContainer);
                row.Initialise(prop, _player, _bank, Refresh);
                _rows.Add(row);
            }
        }

        public void Hide() => gameObject.SetActive(false);
    }

    public class MortgageRowUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameLabel;
        [SerializeField] private TextMeshProUGUI statusLabel;
        [SerializeField] private Button          mortgageButton;
        [SerializeField] private Button          unmortgageButton;

        public void Initialise(Property prop, Player player, BankManager bank, System.Action onChanged)
        {
            if (nameLabel   != null) nameLabel.text   = prop.Name;
            if (statusLabel != null) statusLabel.text = prop.IsMortgaged
                ? $"Mortgaged (${prop.MortgageValue})"
                : $"Active (value: ${prop.PurchasePrice})";

            mortgageButton?.gameObject.SetActive(!prop.IsMortgaged && prop.Houses == 0 && !prop.HasHotel);
            mortgageButton?.onClick.RemoveAllListeners();
            mortgageButton?.onClick.AddListener(() => { bank.MortgageProperty(player, prop.SquareIndex); onChanged(); });

            int unmortgageCost = Mathf.RoundToInt(prop.MortgageValue * 1.1f);
            unmortgageButton?.gameObject.SetActive(prop.IsMortgaged && player.CanAfford(unmortgageCost));
            unmortgageButton?.onClick.RemoveAllListeners();
            unmortgageButton?.onClick.AddListener(() => { bank.UnmortgageProperty(player, prop.SquareIndex); onChanged(); });
        }
    }
}
