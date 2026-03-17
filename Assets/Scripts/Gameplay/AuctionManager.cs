using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Monopoly.Events;

namespace Monopoly
{
    public class AuctionManager : MonoBehaviour
    {
        private BankManager      _bank;
        private AIDecisionEngine _ai;
        private UIManager        _ui;
        private List<Player>     _players;

        // Auction state
        private int       _squareIndex;
        private Property  _property;
        private int       _currentBid;
        private int       _highBidderIndex = -1;
        private bool      _waitingForBid;
        private bool      _auctionActive;

        public bool IsActive => _auctionActive;

        public void Initialise(BankManager bank, AIDecisionEngine ai, UIManager ui, List<Player> players)
        {
            _bank    = bank;
            _ai      = ai;
            _ui      = ui;
            _players = players;
        }

        public void StartAuction(int squareIndex, Property property, System.Action onComplete)
        {
            _squareIndex = squareIndex;
            _property    = property;
            _currentBid  = 1;
            _highBidderIndex = -1;
            _auctionActive = true;

            OnAuctionStarted.Event?.Invoke(squareIndex, _currentBid);
            StartCoroutine(AuctionCoroutine(onComplete));
        }

        private IEnumerator AuctionCoroutine(System.Action onComplete)
        {
            // Collect all eligible bidders
            List<int> bidders = new List<int>();
            foreach (var p in _players)
                if (!p.IsBankrupt && p.CanAfford(1))
                    bidders.Add(p.Index);

            if (bidders.Count == 0)
            {
                EndAuction(-1, 0, onComplete);
                yield break;
            }

            // Track who is still in the auction
            HashSet<int> activeBidders = new HashSet<int>(bidders);
            int rounds = 0;
            bool anyBid;

            while (activeBidders.Count > 1 && rounds < 50)
            {
                anyBid = false;
                rounds++;
                List<int> toRemove = new List<int>();

                foreach (int idx in activeBidders)
                {
                    Player p = _players[idx];
                    if (!p.CanAfford(_currentBid + 1))
                    {
                        toRemove.Add(idx);
                        continue;
                    }

                    if (p.Type == PlayerType.Human)
                    {
                        _waitingForBid = true;
                        _ui.ShowAuctionPanel(_squareIndex, _property, _currentBid, idx, OnHumanBid, OnHumanPass);
                        yield return new WaitUntil(() => !_waitingForBid);
                    }
                    else
                    {
                        yield return new WaitForSeconds(MonopolyConstants.AI_DECISION_DELAY);
                        int aiBid = _ai.GetAuctionBid(p, _property, _currentBid);
                        if (aiBid > _currentBid)
                        {
                            _currentBid      = aiBid;
                            _highBidderIndex = idx;
                            OnAuctionBid.Event?.Invoke(idx, aiBid);
                            anyBid = true;
                        }
                        else
                        {
                            toRemove.Add(idx);
                        }
                    }
                }

                foreach (int idx in toRemove)
                    activeBidders.Remove(idx);

                if (!anyBid && activeBidders.Count <= 1) break;
            }

            // Only one active bidder remains or rounds exhausted
            if (_highBidderIndex >= 0 && _currentBid > 0)
            {
                Player winner = _players[_highBidderIndex];
                if (winner.CanAfford(_currentBid))
                {
                    _bank.PlayerBuysProperty(winner, _squareIndex, _property, _currentBid);
                    EndAuction(_highBidderIndex, _currentBid, onComplete);
                }
                else
                {
                    EndAuction(-1, 0, onComplete);
                }
            }
            else
            {
                EndAuction(-1, 0, onComplete);
            }
        }

        private void OnHumanBid(int bid)
        {
            _currentBid      = bid;
            _highBidderIndex = GetHumanPlayerIndex();
            OnAuctionBid.Event?.Invoke(_highBidderIndex, bid);
            _waitingForBid = false;
        }

        private void OnHumanPass()
        {
            _waitingForBid = false;
        }

        private void EndAuction(int winnerIndex, int finalBid, System.Action onComplete)
        {
            _auctionActive = false;
            OnAuctionEnded.Event?.Invoke(winnerIndex, finalBid);

            if (winnerIndex >= 0)
                OnNotificationRequested.Event?.Invoke(
                    $"{_players[winnerIndex].Name} wins the auction for {_property.Name} at ${finalBid}!", 3f);
            else
                OnNotificationRequested.Event?.Invoke($"No bids — {_property.Name} remains with the bank.", 3f);

            _ui.HideAuctionPanel();
            onComplete?.Invoke();
        }

        private int GetHumanPlayerIndex()
        {
            foreach (var p in _players)
                if (p.Type == PlayerType.Human) return p.Index;
            return 0;
        }
    }
}
