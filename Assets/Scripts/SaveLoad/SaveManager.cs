using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;

namespace Monopoly
{
    public static class SaveManager
    {
        public static bool HasSave() => PlayerPrefs.HasKey(MonopolyConstants.SAVE_KEY);

        public static void DeleteSave() => PlayerPrefs.DeleteKey(MonopolyConstants.SAVE_KEY);

        // ─── Save ─────────────────────────────────────────────────────────────

        public static void Save(Player[] players, BoardManager board,
            TurnManager turns, BankManager bank,
            CardDeckManager cards)
        {
            var data = new GameSaveData
            {
                turnNumber           = turns.TurnNumber,
                currentPlayerIndex   = turns.CurrentPlayerIndex,
                bankHouses           = bank.HousesRemaining,
                bankHotels           = bank.HotelsRemaining,
            };

            // Players
            data.players = new PlayerSaveData[players.Length];
            for (int i = 0; i < players.Length; i++)
            {
                var p = players[i];
                data.players[i] = new PlayerSaveData
                {
                    index                = p.Index,
                    name                 = p.Name,
                    playerType           = (int)p.Type,
                    money                = p.Money,
                    squareIndex          = p.SquareIndex,
                    isInJail             = p.IsInJail,
                    jailTurns            = p.JailTurns,
                    getOutOfJailCards    = p.GetOutOfJailCards,
                    isBankrupt           = p.IsBankrupt,
                    doublesCount         = p.DoublesCount,
                    ownedPropertySquares = new List<int>(p.OwnedPropertySquares),
                };
            }

            // Properties
            var props = new List<PropertySaveData>();
            foreach (var kvp in board.AllProperties)
            {
                var prop = kvp.Value;
                if (!prop.IsOwned && !prop.IsMortgaged && prop.Houses == 0 && !prop.HasHotel)
                    continue;

                props.Add(new PropertySaveData
                {
                    squareIndex = prop.SquareIndex,
                    ownerIndex  = prop.OwnerIndex,
                    isMortgaged = prop.IsMortgaged,
                    houses      = prop.Houses,
                    hasHotel    = prop.HasHotel,
                });
            }
            data.properties = props.ToArray();

            string json = JsonConvert.SerializeObject(data);
            PlayerPrefs.SetString(MonopolyConstants.SAVE_KEY, json);
            PlayerPrefs.Save();
            Debug.Log("[SaveManager] Game saved.");
        }

        // ─── Load ─────────────────────────────────────────────────────────────

        public static GameSaveData Load()
        {
            if (!HasSave()) return null;
            string json = PlayerPrefs.GetString(MonopolyConstants.SAVE_KEY);
            return JsonConvert.DeserializeObject<GameSaveData>(json);
        }

        public static void RestoreState(GameSaveData data, Player[] players,
            BoardManager board, BankManager bank)
        {
            if (data == null) return;

            // Restore players
            foreach (var pd in data.players)
            {
                if (pd.index >= players.Length) continue;
                // We use internal setters via reflection or expose a Restore method
                players[pd.index].RestoreFromSave(pd);
            }

            // Restore properties
            foreach (var pd in data.properties)
            {
                var prop = board.GetProperty(pd.squareIndex);
                if (prop == null) continue;
                prop.RestoreFromSave(pd);
            }
        }
    }
}
