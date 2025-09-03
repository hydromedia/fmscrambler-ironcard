using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using FMLib.Models;
using FMLib.Randomizer;
using FMLib.Utility;
using System.Collections.Generic;

namespace FMTests
{
    [TestClass]
    public class FrenchVanillaDropsDecksTests
    {
        private static Card MakeCard(int id, int atk, int type)
        {
            return new Card
            {
                Id = id,
                Name = $"Card{id}",
                Attack = atk,
                Defense = atk / 2,
                Attribute = 1,
                Type = type,
                GuardianStar1 = 1,
                GuardianStar2 = 2,
                Fusions = new List<Fusion>(),
                Equips = new List<int>(),
                Starchip = new Starchips { Cost = 10, Password = 0, PasswordStr = "00000000" }
            };
        }

        private static void InitStaticCards(params Card[] cards)
        {
            int max = Math.Max(722, cards.Length > 0 ? cards.Max(c => c.Id) : 722);
            Static.Cards = new Card[max];
            for (int i = 0; i < cards.Length; i++)
            {
                var c = cards[i];
                if (c != null && c.Id >= 1 && c.Id <= max)
                {
                    Static.Cards[c.Id - 1] = c;
                }
            }
            // fill the rest with placeholder cards to avoid nulls influencing randomness too much
            for (int i = 0; i < 722; i++)
            {
                if (i >= Static.Cards.Length) break;
                if (Static.Cards[i] == null)
                {
                    Static.Cards[i] = MakeCard(i + 1, 1000 + (i % 50) * 10, (i % 10) + 1);
                }
            }
            Static.SetCardCount(Static.Cards.Length);
        }

        private static Dictionary<int, List<Card>> BuildTypeCache()
        {
            var byType = new Dictionary<int, List<Card>>();
            foreach (var c in Static.Cards)
            {
                if (c == null) continue;
                if (!byType.TryGetValue(c.Type, out var list))
                {
                    list = new List<Card>();
                    byType[c.Type] = list;
                }
                list.Add(c);
            }
            var sorted = new Dictionary<int, List<Card>>();
            foreach (var kv in byType)
            {
                sorted[kv.Key] = kv.Value.Where(x => x != null).OrderBy(x => x.Attack).ThenBy(x => x.Id).ToList();
            }
            return sorted;
        }

        [TestMethod]
        public void MapIndexThroughFrenchVanilla_PrefersSameTypeWithinRange()
        {
            // Original result card 100 (type=5, atk=2000)
            var orig = MakeCard(100, 2000, 5);
            // Same-type in-range candidate
            var cand = MakeCard(150, 2100, 5);
            // Different-type in-range
            var other = MakeCard(160, 2050, 6);
            InitStaticCards(orig, cand, other);
            Static.FusionThresholdPercent = 25;

            var cache = BuildTypeCache();
            var rng = new Random(42);
            int mapped = FrenchVanillaUtils.MapIndexThroughFrenchVanilla(99, rng, cache);
            Assert.AreEqual(149, mapped, "Expected mapping to same-type in-range candidate (id 150 -> index 149)");
        }

        private static void ResetFlags()
        {
            Static.RandomCardDrops = false;
            Static.RandomDecks = false;
            Static.RandomDropsFrenchVanilla = false;
            Static.RandomDecksFrenchVanilla = false;
            Static.RandomStatsByTotals = false;
            Static.RandomAtkdef = false;
        }

        [TestMethod]
        public void Drops_FrenchVanilla_WithStatsByTotals_Totals2048_NoException()
        {
            // Set up a generic card pool and one duelist
            InitStaticCards();
            Static.Duelist = new Duelist[1];
            Static.Duelist[0] = new Duelist("TestDuelist")
            {
                Deck = new int[722],
                Drop = new Rank()
            };

            ResetFlags();
            Static.RandomStatsByTotals = true;
            Static.RandomStatVariance = 30;
            Static.MaximumStatVariance = 2;
            var scrambler = new DataScrambler(123);
            // mutate stats first
            scrambler.RandomizeCardInfo();

            Static.RandomCardDrops = true;
            Static.RandomDropsFrenchVanilla = true;
            scrambler.RandomizeCardDrops(1, 50);

            var drop = Static.Duelist[0].Drop;
            Assert.AreEqual(2048, drop.SaPow.Sum(), "SaPow should sum to 2048 under FV+stats");
            Assert.AreEqual(2048, drop.SaTec.Sum(), "SaTec should sum to 2048 under FV+stats");
            Assert.AreEqual(2048, drop.BcdPow.Sum(), "BcdPow should sum to 2048 under FV+stats");
        }

        [TestMethod]
        public void Decks_FrenchVanilla_WithStatsByTotals_Totals2048_NoException()
        {
            // Set up pool and one duelist
            InitStaticCards();
            Static.Duelist = new Duelist[1];
            Static.Duelist[0] = new Duelist("TestDuelist")
            {
                Deck = new int[722],
                Drop = new Rank()
            };

            ResetFlags();
            Static.RandomStatsByTotals = true;
            Static.RandomStatVariance = 25;
            Static.MaximumStatVariance = 2;
            var scrambler = new DataScrambler(456);
            scrambler.RandomizeCardInfo();

            Static.RandomDecks = true;
            Static.RandomDecksFrenchVanilla = true;
            scrambler.RandomizeDuelistDecks();

            int total = Static.Duelist[0].Deck.Sum();
            Assert.AreEqual(2048, total, "Deck should sum to 2048 under FV+stats");
        }
    }
}
