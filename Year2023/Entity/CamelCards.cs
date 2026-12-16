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

    internal static class CardTypeExtensions
    {
        public static char ToChar(this CardType card) => card switch
        {
            CardType.Two => '2',
            CardType.Three => '3',
            CardType.Four => '4',
            CardType.Five => '5',
            CardType.Six => '6',
            CardType.Seven => '7',
            CardType.Eight => '8',
            CardType.Nine => '9',
            CardType.Ten => 'T',
            CardType.Jack => 'J',
            CardType.Queen => 'Q',
            CardType.King => 'K',
            CardType.Ace => 'A',
            _ => throw new ArgumentOutOfRangeException(nameof(card))
        };

        public static CardType FromChar(char c) => char.ToUpperInvariant(c) switch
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
            'J' => CardType.Jack,
            'Q' => CardType.Queen,
            'K' => CardType.King,
            'A' => CardType.Ace,
            _ => throw new ArgumentException($"Invalid card character: {c}")
        };
    }

    internal record struct Hand(List<CardType> Cards) : IComparable<Hand>
    {
        public HandType GetHandType()
        {
            var counts = Cards
                .GroupBy(c => c)
                .Select(g => g.Count())
                .OrderDescending()
                .ToArray();

            return counts switch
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
            // First compare hand types
            int result = GetHandType().CompareTo(other.GetHandType());

            if (result != 0)
                return result;

            // Then compare individual cards from left to right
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
        private List<(Hand Hand, int Bid)> Hands = new();

        public CamelCards(string input)
        {
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var line in lines)
            {
                var parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                if (parts.Length != 2) throw new ArgumentException("Invalid input format");

                var hand = parts[0].Select(c => CardTypeExtensions.FromChar(c)).ToList();
                var bid = int.Parse(parts[1]);

                Hands.Add((new Hand(hand), bid));
            }
        }

        public long GetTotalWinnings()
        {

            long winnings = Hands
                .OrderBy(h => h.Hand)
                .Select((x, index) => (Rank: index + 1, Bid: x.Bid))
                .Sum(x => (long)x.Rank * x.Bid);
            return winnings;
        }
    }
}
