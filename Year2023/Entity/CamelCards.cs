using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Year2023.Entity
{
    internal enum HandType
    {

        HighCard,
        OnePair,

        TwoPair,

        ThreeOfAKind,

        FullHouse,

        FourOfAKind,

        FiveOfAKind
    }

    internal enum CardType
    {
        Joker,
        Two,
        Three,
        Four,
        Five,
        Six,
        Seven,
        Eight,
        Nine,
        Ten,
        Jack,
        Queen,
        King,
        Ace
    }

    internal enum JokerCardType
    {
        Joker,
        Two,
        Three,
        Four,
        Five,
        Six,
        Seven,
        Eight,
        Nine,
        Ten,
        Queen,
        King,
        Ace
    }

    internal static class CardTypeExtensions
    {
        public static CardType FromChar(char c, bool useJokers = false)
        {
            return char.ToUpperInvariant(c) switch
            {
                '2' => CardType.Two,
                '3' => CardType.Three,
                '4' => CardType.Four,
                '5' => CardType.Five,
                '6' => CardType.Six,
                '7' => CardType.Seven,
                '8' => CardType.Eight,
                '9' => CardType.Nine,
                'T' => CardType.Ten,
                'J' => useJokers ? CardType.Joker : CardType.Jack,
                'Q' => CardType.Queen,
                'K' => CardType.King,
                'A' => CardType.Ace,
                _ => throw new ArgumentException($"Invalid card: {c}")
            };
        }
    }





    internal record struct Hand(List<CardType> Cards, bool UseJokers)
        : IComparable<Hand>
    {
        public HandType GetHandType()
        {
            int jokerCount = UseJokers
                ? Cards.Count(c => c == CardType.Joker)
                : 0;
            var useJokers = UseJokers;
            var counts = Cards
                .Where(c => !useJokers || c != CardType.Joker)
                .GroupBy(c => c)
                .Select(g => g.Count())
                .OrderDescending()
                .ToList();

            if (counts.Count == 0)
                counts.Add(0);

            counts[0] += jokerCount;

            return counts.ToArray() switch
            {
                [5] => HandType.FiveOfAKind,
                [4, 1] => HandType.FourOfAKind,
                [3, 2] => HandType.FullHouse,
                [3, 1, 1] => HandType.ThreeOfAKind,
                [2, 2, 1] => HandType.TwoPair,
                [2, 1, 1, 1] => HandType.OnePair,
                [1, 1, 1, 1, 1] => HandType.HighCard,
                _ => throw new InvalidOperationException("Invalid hand")
            };
        }

        public int CompareTo(Hand other)
        {
            int result = GetHandType().CompareTo(other.GetHandType());

            if (result != 0)
                return result;

            for (int i = 0; i < Cards.Count; i++)
            {
                result = Cards[i].CompareTo(other.Cards[i]);

                if (result != 0)
                    return result;
            }

            return 0;
        }
    }


    internal class CamelCards
    {
        private readonly List<(Hand Hand, int Bid)> Hands = new();

        public CamelCards(string input, bool enableJoker = false)
        {
            var lines = input.Split(
                ["\r\n", "\n"],
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries);

            foreach (var line in lines)
            {
                var parts = line.Split(
                    (char[]?)null,
                    StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != 2)
                    throw new ArgumentException("Invalid input format");

                var cards = parts[0]
                    .Select(c => CardTypeExtensions.FromChar(c, enableJoker))
                    .ToList();

                int bid = int.Parse(parts[1]);

                Hands.Add((new Hand(cards, enableJoker), bid));
            }
        }

        public long GetTotalWinnings()
        {
            return Hands
                .OrderBy(h => h.Hand)
                .Select((x, index) => (Rank: index + 1, Bid: x.Bid))
                .Sum(x => (long)x.Rank * x.Bid);
        }
    }
}
