using System.Collections.Generic;
using UnityEngine;

namespace Monopoly
{
    [System.Serializable]
    public class CardData
    {
        public string description;
        public CardType cardType;
        public CardEffect effect;
        public int value;          // money amount, spaces to move, target square, etc.
        public int secondaryValue; // per-house amount for PayPerHouse cards
        public bool isGetOutOfJailCard;

        public CardData(string desc, CardType type, CardEffect eff, int val = 0, int secVal = 0, bool jailCard = false)
        {
            description        = desc;
            cardType           = type;
            effect             = eff;
            value              = val;
            secondaryValue     = secVal;
            isGetOutOfJailCard = jailCard;
        }
    }

    public static class DefaultCardData
    {
        public static List<CardData> GetChanceCards()
        {
            return new List<CardData>
            {
                new CardData("Advance to GO. Collect $200.",
                    CardType.Chance, CardEffect.MoveTo, 0),
                new CardData("Advance to Illinois Ave. If you pass Go, collect $200.",
                    CardType.Chance, CardEffect.MoveTo, 24),
                new CardData("Advance to St. Charles Place. If you pass Go, collect $200.",
                    CardType.Chance, CardEffect.MoveTo, 11),
                new CardData("Advance token to nearest Railroad. If unowned, buy it; if owned, pay double rent.",
                    CardType.Chance, CardEffect.MoveToNearestRailroad, 0),
                new CardData("Advance token to nearest Railroad. If unowned, buy it; if owned, pay double rent.",
                    CardType.Chance, CardEffect.MoveToNearestRailroad, 0),
                new CardData("Advance token to nearest Utility. If unowned, buy it; if owned, multiply dice roll by 10.",
                    CardType.Chance, CardEffect.MoveToNearestUtility, 0),
                new CardData("Bank pays you dividend of $50.",
                    CardType.Chance, CardEffect.CollectMoney, 50),
                new CardData("Get Out of Jail Free.",
                    CardType.Chance, CardEffect.GetOutOfJail, 0, 0, true),
                new CardData("Go Back 3 Spaces.",
                    CardType.Chance, CardEffect.MoveSpaces, -3),
                new CardData("Go to Jail. Go directly to Jail. Do not pass Go. Do not collect $200.",
                    CardType.Chance, CardEffect.GoToJail, 0),
                new CardData("Make general repairs on all your property. For each house pay $25, for each hotel pay $100.",
                    CardType.Chance, CardEffect.PayPerHouse, 25, 100),
                new CardData("Pay poor tax of $15.",
                    CardType.Chance, CardEffect.PayMoney, 15),
                new CardData("Take a trip to Reading Railroad. If you pass Go, collect $200.",
                    CardType.Chance, CardEffect.MoveTo, 5),
                new CardData("Take a walk on the Boardwalk. Advance to Boardwalk.",
                    CardType.Chance, CardEffect.MoveTo, 39),
                new CardData("You have been elected Chairman of the Board. Pay each player $50.",
                    CardType.Chance, CardEffect.PayToPlayers, 50),
                new CardData("Your building loan matures. Collect $150.",
                    CardType.Chance, CardEffect.CollectMoney, 150),
            };
        }

        public static List<CardData> GetCommunityChestCards()
        {
            return new List<CardData>
            {
                new CardData("Advance to Go. Collect $200.",
                    CardType.CommunityChest, CardEffect.MoveTo, 0),
                new CardData("Bank error in your favor. Collect $200.",
                    CardType.CommunityChest, CardEffect.CollectMoney, 200),
                new CardData("Doctor's fee. Pay $50.",
                    CardType.CommunityChest, CardEffect.PayMoney, 50),
                new CardData("From sale of stock you get $50.",
                    CardType.CommunityChest, CardEffect.CollectMoney, 50),
                new CardData("Get Out of Jail Free.",
                    CardType.CommunityChest, CardEffect.GetOutOfJail, 0, 0, true),
                new CardData("Go to Jail. Go directly to Jail.",
                    CardType.CommunityChest, CardEffect.GoToJail, 0),
                new CardData("Grand Opera Night. Collect $50 from every player for opening night seats.",
                    CardType.CommunityChest, CardEffect.CollectFromPlayers, 50),
                new CardData("Holiday Fund matures. Receive $100.",
                    CardType.CommunityChest, CardEffect.CollectMoney, 100),
                new CardData("Income tax refund. Collect $20.",
                    CardType.CommunityChest, CardEffect.CollectMoney, 20),
                new CardData("It is your birthday. Collect $10 from every player.",
                    CardType.CommunityChest, CardEffect.CollectFromPlayers, 10),
                new CardData("Life insurance matures. Collect $100.",
                    CardType.CommunityChest, CardEffect.CollectMoney, 100),
                new CardData("Pay hospital fees of $100.",
                    CardType.CommunityChest, CardEffect.PayMoney, 100),
                new CardData("Pay school fees of $150.",
                    CardType.CommunityChest, CardEffect.PayMoney, 150),
                new CardData("Receive $25 consultancy fee.",
                    CardType.CommunityChest, CardEffect.CollectMoney, 25),
                new CardData("You are assessed for street repairs: $40 per house, $115 per hotel.",
                    CardType.CommunityChest, CardEffect.PayPerHouse, 40, 115),
                new CardData("You have won second prize in a beauty contest. Collect $10.",
                    CardType.CommunityChest, CardEffect.CollectMoney, 10),
                new CardData("You inherit $100.",
                    CardType.CommunityChest, CardEffect.CollectMoney, 100),
            };
        }
    }
}
