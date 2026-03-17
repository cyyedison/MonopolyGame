using System.Collections.Generic;
using Monopoly.Events;

namespace Monopoly
{
    public class Player
    {
        // ─── Backing fields ───────────────────────────────────────────────────
        private int    _money;
        private int    _squareIndex;
        private bool   _isInJail;
        private int    _jailTurns;
        private int    _getOutOfJailCards;
        private bool   _isBankrupt;
        private int    _doublesCount;

        // ─── Public read-only properties ──────────────────────────────────────
        public int    Index             { get; private set; }
        public string Name              { get; private set; }
        public PlayerType Type          { get; private set; }
        public int    Money             => _money;
        public int    SquareIndex       => _squareIndex;
        public bool   IsInJail          => _isInJail;
        public int    JailTurns         => _jailTurns;
        public int    GetOutOfJailCards => _getOutOfJailCards;
        public bool   IsBankrupt        => _isBankrupt;
        public int    DoublesCount      => _doublesCount;

        public List<int> OwnedPropertySquares { get; private set; } = new List<int>();

        // Token (MonoBehaviour) that represents this player on the board
        public TokenMovementController Token { get; set; }

        public Player(int index, string name, PlayerType type, int startingMoney)
        {
            Index   = index;
            Name    = name;
            Type    = type;
            _money  = startingMoney;
        }

        // ─── Money ────────────────────────────────────────────────────────────

        public void AddMoney(int amount)
        {
            int old = _money;
            _money += amount;
            OnMoneyChanged.Event?.Invoke(Index, old, _money);
        }

        public bool DeductMoney(int amount)
        {
            int old = _money;
            _money -= amount;
            OnMoneyChanged.Event?.Invoke(Index, old, _money);
            return _money >= 0;
        }

        public bool CanAfford(int amount) => _money >= amount;

        // ─── Position ─────────────────────────────────────────────────────────

        public void SetSquare(int newSquare) => _squareIndex = newSquare;

        // ─── Jail ─────────────────────────────────────────────────────────────

        public void SendToJail()
        {
            _isInJail    = true;
            _jailTurns   = 0;
            _squareIndex = MonopolyConstants.JAIL_SQUARE;
        }

        public void IncrementJailTurns() => _jailTurns++;

        public void ReleaseFromJail()
        {
            _isInJail  = false;
            _jailTurns = 0;
        }

        // ─── Get Out of Jail Card ─────────────────────────────────────────────

        public void AddGetOutOfJailCard() => _getOutOfJailCards++;

        public bool UseGetOutOfJailCard()
        {
            if (_getOutOfJailCards == 0) return false;
            _getOutOfJailCards--;
            return true;
        }

        // ─── Properties ───────────────────────────────────────────────────────

        public void AcquireProperty(int squareIndex)
        {
            if (!OwnedPropertySquares.Contains(squareIndex))
                OwnedPropertySquares.Add(squareIndex);
        }

        public void LoseProperty(int squareIndex) =>
            OwnedPropertySquares.Remove(squareIndex);

        // ─── Doubles ──────────────────────────────────────────────────────────

        public void RegisterDoubles() => _doublesCount++;
        public void ResetDoubles()    => _doublesCount = 0;

        // ─── Bankruptcy ───────────────────────────────────────────────────────

        public void DeclareBankrupt() => _isBankrupt = true;

        // ─── Net worth ────────────────────────────────────────────────────────

        public int CalculateNetWorth(BoardManager boardManager)
        {
            int worth = _money;
            foreach (int sq in OwnedPropertySquares)
            {
                var prop = boardManager.GetProperty(sq);
                if (prop != null) worth += prop.MortgageValue + prop.BuildingValue;
            }
            return worth;
        }

        // ─── Save / Load ──────────────────────────────────────────────────────

        public void RestoreFromSave(PlayerSaveData data)
        {
            _money               = data.money;
            _squareIndex         = data.squareIndex;
            _isInJail            = data.isInJail;
            _jailTurns           = data.jailTurns;
            _getOutOfJailCards   = data.getOutOfJailCards;
            _isBankrupt          = data.isBankrupt;
            _doublesCount        = data.doublesCount;
            OwnedPropertySquares = new List<int>(data.ownedPropertySquares ?? new List<int>());
        }
    }
}
