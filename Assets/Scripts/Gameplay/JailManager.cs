using UnityEngine;
using Monopoly.Events;

namespace Monopoly
{
    public class JailManager : MonoBehaviour
    {
        private BankManager  _bank;
        private TurnManager  _turns;

        public void Initialise(BankManager bank, TurnManager turns)
        {
            _bank  = bank;
            _turns = turns;
        }

        public void SendToJail(Player player)
        {
            player.SendToJail();
            OnPlayerSentToJail.Event?.Invoke(player.Index);
            OnNotificationRequested.Event?.Invoke($"{player.Name} is sent to Jail!", 3f);
        }

        /// <summary>
        /// Attempts to release player from jail via the chosen method.
        /// Returns true if successful.
        /// </summary>
        public bool TryEscape(Player player, JailEscapeMethod method)
        {
            switch (method)
            {
                case JailEscapeMethod.PayFine:
                    if (!player.CanAfford(MonopolyConstants.JAIL_FINE)) return false;
                    player.DeductMoney(MonopolyConstants.JAIL_FINE);
                    Release(player, method);
                    return true;

                case JailEscapeMethod.UseCard:
                    if (!player.UseGetOutOfJailCard()) return false;
                    Release(player, method);
                    return true;

                case JailEscapeMethod.RollDoubles:
                    // Called after rolling — caller checks IsDoubles
                    Release(player, method);
                    return true;

                default:
                    return false;
            }
        }

        /// <summary>
        /// Called at start of an in-jail turn.
        /// If max turns reached, player must pay and leave.
        /// Returns true if the player is still in jail after this call.
        /// </summary>
        public bool ProcessJailTurn(Player player, bool rolledDoubles)
        {
            if (!player.IsInJail) return false;

            if (rolledDoubles)
            {
                TryEscape(player, JailEscapeMethod.RollDoubles);
                return false;
            }

            player.IncrementJailTurns();

            if (player.JailTurns >= MonopolyConstants.MAX_JAIL_TURNS)
            {
                // Force pay
                if (player.CanAfford(MonopolyConstants.JAIL_FINE))
                    player.DeductMoney(MonopolyConstants.JAIL_FINE);
                else
                    player.DeductMoney(player.Money); // Take all remaining money

                Release(player, JailEscapeMethod.PayFine);
                return false;
            }

            OnNotificationRequested.Event?.Invoke(
                $"{player.Name} remains in Jail (turn {player.JailTurns}/{MonopolyConstants.MAX_JAIL_TURNS}).", 2.5f);
            return true;
        }

        private void Release(Player player, JailEscapeMethod method)
        {
            player.ReleaseFromJail();
            OnPlayerReleasedFromJail.Event?.Invoke(player.Index, method);

            string reason = method switch
            {
                JailEscapeMethod.PayFine     => $"paid the ${MonopolyConstants.JAIL_FINE} fine",
                JailEscapeMethod.UseCard     => "used a Get Out of Jail Free card",
                JailEscapeMethod.RollDoubles => "rolled doubles",
                _                            => "was released"
            };
            OnNotificationRequested.Event?.Invoke($"{player.Name} leaves Jail ({reason}).", 2.5f);
        }
    }
}
