using System.Collections.Generic;
using UnityEngine;
using Monopoly.Events;

namespace Monopoly
{
    public class TurnManager : MonoBehaviour
    {
        public int CurrentPlayerIndex { get; private set; }
        public TurnPhase CurrentPhase { get; private set; }
        public int TurnNumber         { get; private set; }

        private List<Player> _players;
        private int          _activePlayers;

        public Player CurrentPlayer => _players[CurrentPlayerIndex];

        public void Initialise(List<Player> players)
        {
            _players       = players;
            _activePlayers = players.Count;
            CurrentPlayerIndex = 0;
            TurnNumber     = 1;
            CurrentPhase   = TurnPhase.PreRoll;
        }

        public void SetPhase(TurnPhase phase)
        {
            CurrentPhase = phase;
            OnTurnPhaseChanged.Event?.Invoke(phase);
        }

        public void StartTurn()
        {
            // Skip bankrupt players
            while (_players[CurrentPlayerIndex].IsBankrupt)
                AdvanceToNextPlayer();

            OnTurnStarted.Event?.Invoke(CurrentPlayerIndex);
            SetPhase(TurnPhase.PreRoll);
        }

        public void EndTurn(bool rolledDoubles)
        {
            SetPhase(TurnPhase.Ended);
            OnTurnEnded.Event?.Invoke(CurrentPlayerIndex);

            if (rolledDoubles && !CurrentPlayer.IsInJail)
            {
                // Same player goes again
                SetPhase(TurnPhase.PreRoll);
                OnTurnStarted.Event?.Invoke(CurrentPlayerIndex);
                return;
            }

            CurrentPlayer.ResetDoubles();
            AdvanceToNextPlayer();
            TurnNumber++;
            StartTurn();
        }

        private void AdvanceToNextPlayer()
        {
            int attempts = 0;
            do
            {
                CurrentPlayerIndex = (CurrentPlayerIndex + 1) % _players.Count;
                attempts++;
            }
            while (_players[CurrentPlayerIndex].IsBankrupt && attempts < _players.Count);
        }

        public void OnPlayerBankrupt(int playerIndex)
        {
            _activePlayers--;
        }

        public bool HasWinner() => _activePlayers <= 1;

        public int GetWinnerIndex()
        {
            foreach (var p in _players)
                if (!p.IsBankrupt) return p.Index;
            return -1;
        }
    }
}
