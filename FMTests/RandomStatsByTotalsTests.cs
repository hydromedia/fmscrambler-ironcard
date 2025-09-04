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
    public class RandomStatsByTotalsTests
    {
        private static Card MakeCard(int id, int atk, int def)
        {
            return new Card
            {
                Id = id,
                Name = $"Card{id}",
                Attack = atk,
                Defense = def,
                Attribute = 1,
                Type = 1,
                GuardianStar1 = 1,
                GuardianStar2 = 2,
                Fusions = new List<Fusion>(),
                Equips = new List<int>(),
                Starchip = new Starchips { Cost = 10, Password = 0, PasswordStr = "00000000" }
            };
        }

        private static void InitStatic(int count = 10)
        {
            Static.Cards = new Card[722];
            for (int i = 0; i < count; i++)
            {
                // simple increasing stats baseline
                var atk = 1000 + i * 100;
                var def = 800 + i * 80;
                Static.Cards[i] = MakeCard(i + 1, atk, def);
            }
            Static.SetCardCount(722);
        }

        private static void ResetFlags()
        {
            Static.RandomStatsByTotals = false;
            Static.RandomAtkdef = false;
            Static.RandomGuardianStars = false;
            Static.RandomTypes = false;
            Static.RandomEquips = false;
            Static.RandomStarchips = false;
            Static.GlitchAttributes = false;
        }

        [TestMethod]
        public void RandomStatsByTotals_VarianceZero_NoChange()
        {
            InitStatic(5);
            ResetFlags();
            Static.RandomStatsByTotals = true;
            Static.RandomStatVariance = 0; // pct in [-0,0] => 0
            Static.MaximumStatVariance = 2; // irrelevant when delta=0

            var before = Static.Cards.Take(5).Select(c => new { c.Attack, c.Defense }).ToArray();

            var scrambler = new DataScrambler(12345);
            scrambler.RandomizeCardInfo();

            var after = Static.Cards.Take(5).Select(c => new { c.Attack, c.Defense }).ToArray();
            CollectionAssert.AreEqual(before, after, "With zero variance, stats should not change.");
        }

        [TestMethod]
        public void RandomStatsByTotals_WithVariance_RespectsCapsAndNonNegativity()
        {
            InitStatic(10);
            ResetFlags();
            Static.RandomStatsByTotals = true;
            Static.RandomStatVariance = 100; // allow large swings
            Static.MaximumStatVariance = 2;  // cap at 2x original per-stat

            var originals = Static.Cards.Take(10).Select(c => new { c.Attack, c.Defense }).ToArray();

            var scrambler = new DataScrambler(987654321);
            scrambler.RandomizeCardInfo();

            for (int i = 0; i < 10; i++)
            {
                var orig = originals[i];
                var card = Static.Cards[i];
                // Non-negative
                Assert.IsTrue(card.Attack >= 0, "Attack should be non-negative");
                Assert.IsTrue(card.Defense >= 0, "Defense should be non-negative");
                // Caps
                Assert.IsTrue((decimal)card.Attack <= orig.Attack * Static.MaximumStatVariance, "Attack exceeded cap");
                Assert.IsTrue((decimal)card.Defense <= orig.Defense * Static.MaximumStatVariance, "Defense exceeded cap");
            }
        }
    }
}
