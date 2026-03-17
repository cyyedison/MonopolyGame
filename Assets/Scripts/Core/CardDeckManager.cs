using System.Collections.Generic;
using UnityEngine;

namespace Monopoly
{
    public class CardDeckManager : MonoBehaviour
    {
        private List<CardData> _chanceDeck         = new List<CardData>();
        private List<CardData> _communityChestDeck = new List<CardData>();

        private int _chanceIndex         = 0;
        private int _communityChestIndex = 0;

        public void Initialise()
        {
            _chanceDeck         = DefaultCardData.GetChanceCards();
            _communityChestDeck = DefaultCardData.GetCommunityChestCards();
            Shuffle(_chanceDeck);
            Shuffle(_communityChestDeck);
        }

        public CardData DrawChance()
        {
            if (_chanceDeck.Count == 0) return null;
            var card = _chanceDeck[_chanceIndex];
            _chanceIndex = (_chanceIndex + 1) % _chanceDeck.Count;

            // If we looped, reshuffle excluding any get-out-of-jail cards in play
            if (_chanceIndex == 0) Shuffle(_chanceDeck);
            return card;
        }

        public CardData DrawCommunityChest()
        {
            if (_communityChestDeck.Count == 0) return null;
            var card = _communityChestDeck[_communityChestIndex];
            _communityChestIndex = (_communityChestIndex + 1) % _communityChestDeck.Count;
            if (_communityChestIndex == 0) Shuffle(_communityChestDeck);
            return card;
        }

        private void Shuffle(List<CardData> deck)
        {
            for (int i = deck.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (deck[i], deck[j]) = (deck[j], deck[i]);
            }
        }
    }
}
