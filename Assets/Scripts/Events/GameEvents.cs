using System;
using UnityEngine;

namespace Monopoly.Events
{
    // Game flow events
    public static class OnGameStateChanged       { public static Action<GameState> Event; }
    public static class OnTurnStarted            { public static Action<int> Event; }          // playerIndex
    public static class OnTurnEnded              { public static Action<int> Event; }
    public static class OnTurnPhaseChanged       { public static Action<TurnPhase> Event; }

    // Dice events
    public static class OnDiceRollRequested      { public static Action Event; }
    public static class OnDiceRolled             { public static Action<int, int, bool> Event; } // die1, die2, isDoubles
    public static class OnDoublesRolled          { public static Action<int> Event; }            // doublesCount

    // Movement events
    public static class OnTokenMoveStarted       { public static Action<int, int, int> Event; } // playerIndex, fromSquare, toSquare
    public static class OnTokenPassedGo          { public static Action<int> Event; }            // playerIndex
    public static class OnTokenLanded            { public static Action<int, int> Event; }       // playerIndex, squareIndex

    // Property events
    public static class OnPropertyPurchaseOffered { public static Action<int, int> Event; }      // playerIndex, squareIndex
    public static class OnPropertyPurchased       { public static Action<int, int> Event; }      // playerIndex, squareIndex
    public static class OnPropertyDeclined        { public static Action<int, int> Event; }      // playerIndex, squareIndex (auction triggers)
    public static class OnRentCharged             { public static Action<int, int, int> Event; } // payerIndex, ownerIndex, amount
    public static class OnPropertyMortgaged       { public static Action<int, int> Event; }      // playerIndex, squareIndex
    public static class OnPropertyUnmortgaged     { public static Action<int, int> Event; }

    // Building events
    public static class OnHouseBuilt             { public static Action<int, int> Event; }       // playerIndex, squareIndex
    public static class OnHotelBuilt             { public static Action<int, int> Event; }
    public static class OnHouseSold              { public static Action<int, int> Event; }
    public static class OnHotelSold              { public static Action<int, int> Event; }

    // Card events
    public static class OnCardDrawn              { public static Action<int, CardData> Event; }  // playerIndex, card
    public static class OnGetOutOfJailCardUsed   { public static Action<int> Event; }

    // Jail events
    public static class OnPlayerSentToJail       { public static Action<int> Event; }
    public static class OnPlayerReleasedFromJail { public static Action<int, JailEscapeMethod> Event; }

    // Money events
    public static class OnMoneyChanged           { public static Action<int, int, int> Event; } // playerIndex, oldAmount, newAmount

    // Auction events
    public static class OnAuctionStarted         { public static Action<int, int> Event; }      // squareIndex, startingBid
    public static class OnAuctionBid             { public static Action<int, int> Event; }      // playerIndex, bidAmount
    public static class OnAuctionEnded           { public static Action<int, int> Event; }      // winnerIndex, finalBid

    // Trade events
    public static class OnTradeProposed          { public static Action<TradeOffer> Event; }
    public static class OnTradeAccepted          { public static Action<TradeOffer> Event; }
    public static class OnTradeRejected          { public static Action<TradeOffer> Event; }

    // Bankruptcy events
    public static class OnPlayerBankrupt         { public static Action<int, int> Event; }      // bankruptPlayerIndex, creditorIndex (-1 = bank)
    public static class OnPlayerEliminated       { public static Action<int> Event; }
    public static class OnGameWon                { public static Action<int> Event; }            // winnerIndex

    // Notification
    public static class OnNotificationRequested  { public static Action<string, float> Event; } // message, duration
    public static class OnImportantNotification  { public static Action<string, Sprite> Event; }// message, icon
}
