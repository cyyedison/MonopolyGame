using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Monopoly
{
    public class BuildUI : MonoBehaviour
    {
        [Header("List")]
        [SerializeField] private Transform       listContainer;
        [SerializeField] private BuildRowUI      rowPrefab;

        [Header("Header")]
        [SerializeField] private TextMeshProUGUI housesRemainingLabel;
        [SerializeField] private TextMeshProUGUI hotelsRemainingLabel;
        [SerializeField] private TextMeshProUGUI playerMoneyLabel;

        [Header("Buttons")]
        [SerializeField] private Button closeButton;

        private Player      _player;
        private BoardManager _board;
        private BankManager  _bank;
        private System.Action _onClose;
        private List<BuildRowUI> _rows = new List<BuildRowUI>();

        public void Show(Player player, BoardManager board, BankManager bank, System.Action onClose)
        {
            _player  = player;
            _board   = board;
            _bank    = bank;
            _onClose = onClose;

            gameObject.SetActive(true);
            RefreshList();

            closeButton?.onClick.RemoveAllListeners();
            closeButton?.onClick.AddListener(() => { Hide(); _onClose?.Invoke(); });
        }

        private void RefreshList()
        {
            // Clear existing rows
            foreach (var r in _rows) Destroy(r.gameObject);
            _rows.Clear();

            if (housesRemainingLabel != null) housesRemainingLabel.text = $"Houses: {_bank.HousesRemaining}";
            if (hotelsRemainingLabel != null) hotelsRemainingLabel.text = $"Hotels: {_bank.HotelsRemaining}";
            if (playerMoneyLabel    != null) playerMoneyLabel.text     = $"${_player.Money}";

            var monopolies = _board.GetPlayerMonopolies(_player.Index);
            foreach (var group in monopolies)
            {
                var props = _board.GetPropertiesInGroup(group);
                foreach (var prop in props)
                {
                    if (rowPrefab == null || listContainer == null) continue;
                    var row = Instantiate(rowPrefab, listContainer);
                    row.Initialise(prop, _player, _board, _bank, RefreshList);
                    _rows.Add(row);
                }
            }
        }

        public void Hide() => gameObject.SetActive(false);
    }

    public class BuildRowUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI  nameLabel;
        [SerializeField] private TextMeshProUGUI  buildingLabel;
        [SerializeField] private Button          buyHouseButton;
        [SerializeField] private Button          buyHotelButton;
        [SerializeField] private Button          sellHouseButton;
        [SerializeField] private Button          sellHotelButton;

        public void Initialise(Property prop, Player player, BoardManager board,
            BankManager bank, System.Action onChanged)
        {
            if (nameLabel != null) nameLabel.text =
                prop.Name + (prop.HasHotel ? " [Hotel]" : prop.Houses > 0 ? $" [{prop.Houses}H]" : "");

            string buildStr = prop.HasHotel ? "Hotel" : prop.Houses > 0 ? $"{prop.Houses} house(s)" : "No buildings";
            if (buildingLabel != null) buildingLabel.text = buildStr;

            bool monopoly = board.OwnerHasMonopoly(player.Index, prop.Group);

            buyHouseButton?.onClick.RemoveAllListeners();
            buyHouseButton?.gameObject.SetActive(prop.CanBuildHouse(monopoly) && player.CanAfford(prop.HouseCost));
            buyHouseButton?.onClick.AddListener(() => { bank.BuyHouse(player, prop.SquareIndex); onChanged(); });

            buyHotelButton?.onClick.RemoveAllListeners();
            buyHotelButton?.gameObject.SetActive(prop.CanBuildHotel(monopoly) && player.CanAfford(prop.HotelCost));
            buyHotelButton?.onClick.AddListener(() => { bank.BuyHotel(player, prop.SquareIndex); onChanged(); });

            sellHouseButton?.onClick.RemoveAllListeners();
            sellHouseButton?.gameObject.SetActive(prop.CanSellHouse());
            sellHouseButton?.onClick.AddListener(() => { bank.SellHouse(player, prop.SquareIndex); onChanged(); });

            sellHotelButton?.onClick.RemoveAllListeners();
            sellHotelButton?.gameObject.SetActive(prop.CanSellHotel());
            sellHotelButton?.onClick.AddListener(() => { bank.SellHotel(player, prop.SquareIndex); onChanged(); });
        }
    }
}
