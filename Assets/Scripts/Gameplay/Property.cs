using UnityEngine;

namespace Monopoly
{
    /// <summary>Runtime state of a purchasable square (property, railroad, utility).</summary>
    public class Property
    {
        public int SquareIndex       { get; private set; }
        public string Name           { get; private set; }
        public SquareType SquareType { get; private set; }
        public PropertyGroup Group   { get; private set; }
        public int PurchasePrice     { get; private set; }
        public int MortgageValue     { get; private set; }
        public int HouseCost         { get; private set; }
        public int HotelCost         { get; private set; }
        public int[] RentByHouses    { get; private set; }

        // Runtime state
        private int  _ownerIndex  = -1;
        private bool _isMortgaged;
        private int  _houses;
        private bool _hasHotel;

        public int  OwnerIndex  => _ownerIndex;
        public bool IsMortgaged => _isMortgaged;
        public int  Houses      { get => _houses; set => _houses = value; }  // settable for hotel sell
        public bool HasHotel    => _hasHotel;

        public bool IsOwned     => _ownerIndex >= 0;
        public bool IsBuildable => SquareType == SquareType.Property;

        public int BuildingValue
        {
            get
            {
                if (_hasHotel) return HotelCost / 2;
                return _houses * (HouseCost / 2);
            }
        }

        public Property(BoardSquareDefinition def)
        {
            SquareIndex   = def.index;
            Name          = def.name;
            SquareType    = def.squareType;
            Group         = def.propertyGroup;
            PurchasePrice = def.purchasePrice;
            MortgageValue = def.mortgageValue;
            HouseCost     = def.houseCost;
            HotelCost     = def.hotelCost;
            RentByHouses  = def.rentByHouses;
        }

        // ─── Ownership ────────────────────────────────────────────────────────

        public void SetOwner(int playerIndex) => _ownerIndex = playerIndex;
        public void ClearOwner()              => _ownerIndex = -1;

        // ─── Mortgage ─────────────────────────────────────────────────────────

        public void Mortgage()   => _isMortgaged = true;
        public void Unmortgage() => _isMortgaged = false;

        // ─── Buildings ────────────────────────────────────────────────────────

        public bool CanBuildHouse(bool ownerHasMonopoly)
        {
            if (!IsBuildable || _isMortgaged || !ownerHasMonopoly) return false;
            if (_hasHotel) return false;
            return _houses < MonopolyConstants.MAX_HOUSES_PER_PROPERTY;
        }

        public bool CanBuildHotel(bool ownerHasMonopoly)
        {
            if (!IsBuildable || _isMortgaged || !ownerHasMonopoly) return false;
            return _houses == MonopolyConstants.MAX_HOUSES_PER_PROPERTY && !_hasHotel;
        }

        public bool CanSellHouse() => _houses > 0 && !_hasHotel;
        public bool CanSellHotel() => _hasHotel;

        public void AddHouse()
        {
            if (_houses < MonopolyConstants.MAX_HOUSES_PER_PROPERTY) _houses++;
        }

        public void AddHotel()
        {
            _houses   = 0;
            _hasHotel = true;
        }

        public void RemoveHouse()
        {
            if (_houses > 0) _houses--;
        }

        public void RemoveHotel()
        {
            _hasHotel = false;
            _houses   = MonopolyConstants.MAX_HOUSES_PER_PROPERTY;
        }

        public void ClearBuildings()
        {
            _houses   = 0;
            _hasHotel = false;
        }

        // ─── Rent ─────────────────────────────────────────────────────────────

        public int GetRent(bool ownerHasMonopoly, int ownedCount = 0, int diceTotal = 0)
        {
            if (!IsOwned || _isMortgaged) return 0;

            switch (SquareType)
            {
                case SquareType.Railroad:
                    return MonopolyConstants.RAILROAD_RENT[ownedCount];

                case SquareType.Utility:
                    int mult = ownedCount >= 2
                        ? MonopolyConstants.UTILITY_TWO_MULTIPLIER
                        : MonopolyConstants.UTILITY_ONE_MULTIPLIER;
                    return diceTotal * mult;

                case SquareType.Property:
                    if (RentByHouses == null || RentByHouses.Length == 0) return 0;
                    if (_hasHotel)          return RentByHouses[5];
                    if (_houses > 0)        return RentByHouses[_houses];
                    if (ownerHasMonopoly)   return RentByHouses[0] * 2;
                    return RentByHouses[0];

                default:
                    return 0;
            }
        }

        public int GetRentDoubled(bool ownerHasMonopoly, int ownedCount = 0, int diceTotal = 0)
            => GetRent(ownerHasMonopoly, ownedCount, diceTotal) * 2;

        // ─── Save / Load ──────────────────────────────────────────────────────

        public void RestoreFromSave(PropertySaveData data)
        {
            _ownerIndex  = data.ownerIndex;
            _isMortgaged = data.isMortgaged;
            _houses      = data.houses;
            _hasHotel    = data.hasHotel;
        }
    }
}
