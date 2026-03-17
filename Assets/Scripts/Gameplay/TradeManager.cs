using System.Collections;
using UnityEngine;
using Monopoly.Events;

namespace Monopoly
{
    public class TradeManager : MonoBehaviour
    {
        private BankManager      _bank;
        private BoardManager     _board;
        private UIManager        _ui;
        private Player[]         _players;

        public void Initialise(BankManager bank, BoardManager board, UIManager ui, Player[] players)
        {
            _bank    = bank;
            _board   = board;
            _ui      = ui;
            _players = players;
        }

        // ─── Propose trade ────────────────────────────────────────────────────

        public void ProposeTrade(TradeOffer offer, System.Action onComplete)
        {
            StartCoroutine(TradeCoroutine(offer, onComplete));
        }

        private IEnumerator TradeCoroutine(TradeOffer offer, System.Action onComplete)
        {
            OnTradeProposed.Event?.Invoke(offer);

            Player proposer = _players[offer.proposerIndex];
            Player receiver = _players[offer.receiverIndex];

            if (!offer.IsValid(proposer, receiver))
            {
                OnNotificationRequested.Event?.Invoke("Trade offer is invalid.", 2f);
                onComplete?.Invoke();
                yield break;
            }

            bool accepted = false;

            if (receiver.Type == PlayerType.Human)
            {
                bool waiting = true;
                _ui.ShowTradePanel(offer,
                    () => { accepted = true;  waiting = false; },
                    () => { accepted = false; waiting = false; });
                yield return new WaitUntil(() => !waiting);
                _ui.HideTradePanel();
            }
            else
            {
                yield return new WaitForSeconds(MonopolyConstants.AI_DECISION_DELAY);
                accepted = AIDecisionEngine.Instance.EvaluateTrade(receiver, offer, _board);
            }

            if (accepted)
                ExecuteTrade(offer);
            else
                OnTradeRejected.Event?.Invoke(offer);

            onComplete?.Invoke();
        }

        // ─── Execute ──────────────────────────────────────────────────────────

        private void ExecuteTrade(TradeOffer offer)
        {
            Player proposer = _players[offer.proposerIndex];
            Player receiver = _players[offer.receiverIndex];

            // Transfer money
            if (offer.offeredMoney > 0)
            {
                proposer.DeductMoney(offer.offeredMoney);
                receiver.AddMoney(offer.offeredMoney);
            }
            if (offer.requestedMoney > 0)
            {
                receiver.DeductMoney(offer.requestedMoney);
                proposer.AddMoney(offer.requestedMoney);
            }

            // Transfer properties from proposer to receiver
            foreach (int sq in offer.offeredPropertySquares)
            {
                proposer.LoseProperty(sq);
                receiver.AcquireProperty(sq);
                _board.GetProperty(sq)?.SetOwner(receiver.Index);
            }

            // Transfer properties from receiver to proposer
            foreach (int sq in offer.requestedPropertySquares)
            {
                receiver.LoseProperty(sq);
                proposer.AcquireProperty(sq);
                _board.GetProperty(sq)?.SetOwner(proposer.Index);
            }

            // Transfer jail cards
            if (offer.offeredGetOutOfJailCard)
            {
                proposer.UseGetOutOfJailCard();
                receiver.AddGetOutOfJailCard();
            }
            if (offer.requestedGetOutOfJailCard)
            {
                receiver.UseGetOutOfJailCard();
                proposer.AddGetOutOfJailCard();
            }

            OnTradeAccepted.Event?.Invoke(offer);
            OnNotificationRequested.Event?.Invoke(
                $"Trade between {proposer.Name} and {receiver.Name} completed!", 3f);
        }
    }
}
