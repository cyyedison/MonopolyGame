using System.Collections.Generic;
using UnityEngine;
using Monopoly.Events;

namespace Monopoly
{
    /// <summary>
    /// Manages the bank's supply of houses, hotels, and property ownership transfers.
    /// Acts as the single source of truth for all financial transactions.
    /// </summary>
    public class BankManager : MonoBehaviour
    {
        public int HousesRemaining { get; private set; }
        public int HotelsRemaining { get; private set; }

        private Dictionary<int, Property> _properties = new Dictionary<int, Property>();
        private BoardManager _board;

        public void Initialise(BoardManager board, GameConfig config)
        {
            _board           = board;
            HousesRemaining  = config.totalHouses;
            HotelsRemaining  = config.totalHotels;
            _properties      = board.AllProperties;
        }

        // ─── Property Purchase ────────────────────────────────────────────────

        /// <summary>Player lands on unowned property and buys it at full price.</summary>
        public bool PlayerBuysProperty(Player player, int squareIndex, Property property, int price = -1)
        {
            int cost = price < 0 ? property.PurchasePrice : price;
            if (!player.CanAfford(cost)) return false;

            player.DeductMoney(cost);
            player.AcquireProperty(squareIndex);
            property.SetOwner(player.Index);

            OnPropertyPurchased.Event?.Invoke(player.Index, squareIndex);
            OnNotificationRequested.Event?.Invoke(
                $"{player.Name} bought {property.Name} for ${cost}.", 3f);
            return true;
        }

        // ─── Rent ─────────────────────────────────────────────────────────────

        public int ChargeRent(Player payer, Player owner, Property property, int diceTotal = 0)
        {
            if (!property.IsOwned || property.IsMortgaged) return 0;
            if (property.OwnerIndex == payer.Index) return 0;

            bool ownerMonopoly = _board.OwnerHasMonopoly(property.OwnerIndex, property.Group);
            int ownedRailroads = property.SquareType == SquareType.Railroad
                ? _board.CountOwnedRailroads(property.OwnerIndex)
                : property.SquareType == SquareType.Utility
                    ? _board.CountOwnedUtilities(property.OwnerIndex)
                    : 0;

            int rent = property.GetRent(ownerMonopoly, ownedRailroads, diceTotal);
            if (rent == 0) return 0;

            payer.DeductMoney(rent);
            owner.AddMoney(rent);

            OnRentCharged.Event?.Invoke(payer.Index, owner.Index, rent);
            OnNotificationRequested.Event?.Invoke(
                $"{payer.Name} pays ${rent} rent to {owner.Name} for {property.Name}.", 3f);
            return rent;
        }

        // ─── Building ─────────────────────────────────────────────────────────

        public bool BuyHouse(Player player, int squareIndex)
        {
            if (!_properties.TryGetValue(squareIndex, out var prop)) return false;
            if (HousesRemaining == 0) return false;
            bool monopoly = _board.OwnerHasMonopoly(player.Index, prop.Group);
            if (!prop.CanBuildHouse(monopoly)) return false;
            if (!player.CanAfford(prop.HouseCost)) return false;
            // Enforce even build rule
            if (!_board.CanBuildHouseEvenly(player.Index, squareIndex)) return false;

            player.DeductMoney(prop.HouseCost);
            prop.AddHouse();
            HousesRemaining--;

            OnHouseBuilt.Event?.Invoke(player.Index, squareIndex);
            return true;
        }

        public bool BuyHotel(Player player, int squareIndex)
        {
            if (!_properties.TryGetValue(squareIndex, out var prop)) return false;
            if (HotelsRemaining == 0) return false;
            bool monopoly = _board.OwnerHasMonopoly(player.Index, prop.Group);
            if (!prop.CanBuildHotel(monopoly)) return false;
            if (!player.CanAfford(prop.HotelCost)) return false;

            player.DeductMoney(prop.HotelCost);
            prop.AddHotel();
            HousesRemaining += MonopolyConstants.HOUSES_PER_HOTEL; // return houses to bank
            HotelsRemaining--;

            OnHotelBuilt.Event?.Invoke(player.Index, squareIndex);
            return true;
        }

        public bool SellHouse(Player player, int squareIndex)
        {
            if (!_properties.TryGetValue(squareIndex, out var prop)) return false;
            if (!prop.CanSellHouse()) return false;
            if (!_board.CanSellHouseEvenly(player.Index, squareIndex)) return false;

            prop.RemoveHouse();
            player.AddMoney(prop.HouseCost / 2);
            HousesRemaining++;

            OnHouseSold.Event?.Invoke(player.Index, squareIndex);
            return true;
        }

        public bool SellHotel(Player player, int squareIndex)
        {
            if (!_properties.TryGetValue(squareIndex, out var prop)) return false;
            if (!prop.CanSellHotel()) return false;

            prop.RemoveHotel();
            player.AddMoney(prop.HotelCost / 2);
            HotelsRemaining++;
            // Only return houses if bank has them
            int housesBack = Mathf.Min(MonopolyConstants.HOUSES_PER_HOTEL, HousesRemaining);
            prop.Houses = housesBack; // houses are already set by RemoveHotel
            HousesRemaining -= housesBack;

            OnHotelSold.Event?.Invoke(player.Index, squareIndex);
            return true;
        }

        // ─── Mortgage ─────────────────────────────────────────────────────────

        public bool MortgageProperty(Player player, int squareIndex)
        {
            if (!_properties.TryGetValue(squareIndex, out var prop)) return false;
            if (prop.OwnerIndex != player.Index || prop.IsMortgaged) return false;
            if (prop.Houses > 0 || prop.HasHotel) return false; // must sell buildings first

            prop.Mortgage();
            player.AddMoney(prop.MortgageValue);

            OnPropertyMortgaged.Event?.Invoke(player.Index, squareIndex);
            OnNotificationRequested.Event?.Invoke(
                $"{player.Name} mortgaged {prop.Name} for ${prop.MortgageValue}.", 2.5f);
            return true;
        }

        public bool UnmortgageProperty(Player player, int squareIndex)
        {
            if (!_properties.TryGetValue(squareIndex, out var prop)) return false;
            if (prop.OwnerIndex != player.Index || !prop.IsMortgaged) return false;

            int cost = Mathf.RoundToInt(prop.MortgageValue *
                (1f + (MonopolyConstants.BANK_UNMORTGAGE_INTEREST / 100f)));
            if (!player.CanAfford(cost)) return false;

            player.DeductMoney(cost);
            prop.Unmortgage();

            OnPropertyUnmortgaged.Event?.Invoke(player.Index, squareIndex);
            OnNotificationRequested.Event?.Invoke(
                $"{player.Name} unmortgaged {prop.Name} for ${cost}.", 2.5f);
            return true;
        }

        // ─── Bankruptcy liquidation ───────────────────────────────────────────

        /// <summary>Transfer all assets from bankrupt player to creditor (or bank if creditorIndex == -1).</summary>
        public void LiquidatePlayer(Player bankrupt, int creditorIndex, Player[] allPlayers)
        {
            // Transfer properties
            foreach (int sq in new List<int>(bankrupt.OwnedPropertySquares))
            {
                if (!_properties.TryGetValue(sq, out var prop)) continue;
                prop.ClearBuildings(); // buildings are lost

                if (creditorIndex >= 0)
                {
                    prop.SetOwner(creditorIndex);
                    allPlayers[creditorIndex].AcquireProperty(sq);
                }
                else
                {
                    prop.ClearOwner();
                    prop.Unmortgage();
                }
                bankrupt.LoseProperty(sq);
            }

            // Transfer money
            if (creditorIndex >= 0 && bankrupt.Money > 0)
                allPlayers[creditorIndex].AddMoney(bankrupt.Money);

            bankrupt.DeclareBankrupt();
            OnPlayerBankrupt.Event?.Invoke(bankrupt.Index, creditorIndex);
        }
    }
}
