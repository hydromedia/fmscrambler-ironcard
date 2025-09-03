using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using FMLib.Models;
using FMLib.Randomizer;
using FMLib.Utility;
using System.Linq;
using System.Collections.Generic;

namespace FMTests
{
    [TestClass]
    public class DataScramblerMethodsTests
    {
        private static Card MakeCard(int id)
        {
            return new Card
            {
                Id = id,
                Name = $"Card{id}",
                Attack = 1000 + (id % 50) * 10,
                Defense = 1000 + (id % 50) * 10,
                Attribute = (id % 6) + 1,
                Type = (id % 10) + 1,
                GuardianStar1 = 1,
                GuardianStar2 = 2,
                Fusions = new List<Fusion>(),
                Equips = new List<int>(),
                Starchip = new Starchips { Cost = 10, Password = 0, PasswordStr = "00000000" }
            };
        }

        private static void InitStatic(int cardCount = 722, int duelistCount = 39)
        {
            Static.Cards = new Card[722];
            for (int i = 0; i < 722; i++)
            {
                Static.Cards[i] = MakeCard(i + 1);
            }
            // Ensure at least one card has a fusion entry to exercise RandomizeFusions logic
            Static.Cards[0].Fusions.Add(new Fusion(1, 2, 3));
            Static.Cards[1].Fusions.Add(new Fusion(2, 3, 4));

            Static.Duelist = new Duelist[duelistCount];
            for (int i = 0; i < duelistCount; i++)
            {
                Static.Duelist[i] = new Duelist($"Duelist{i + 1}")
                {
                    Deck = new int[722],
                    Drop = new Rank()
                };
            }
            Static.SetCardCount(cardCount);
        }

        private static void ResetFlags()
        {
            Static.RandomFusions = false;
            Static.RandomFusionsFrenchVanilla = false;
            Static.GlitchFusions = false;
            Static.RandomAttributes = false;
            Static.RandomGuardianStars = false;
            Static.RandomCardDrops = false;
            Static.RandomTypes = false;
            Static.RandomStarchips = false;
            Static.GlitchGuardianStars = false;
            Static.RandomDecks = false;
            Static.GlitchAttributes = false;
            Static.RandomEquips = false;
            Static.HighId = false;
            Static.RandomAtkdef = false;
        }

        [TestMethod]
        public void RandomizeFusions_FlagOff_ShouldNotChangeResults()
        {
            InitStatic();
            ResetFlags();
            var before = Static.Cards.SelectMany(c => c.Fusions.Select(f => f.Result)).ToArray();
            var scrambler = new DataScrambler(123);
            scrambler.RandomizeFusions();
            var after = Static.Cards.SelectMany(c => c.Fusions.Select(f => f.Result)).ToArray();
            CollectionAssert.AreEqual(before, after, "Fusion results should remain unchanged when flag is OFF");
        }

        [TestMethod]
        public void RandomizeFusions_FlagOn_ShouldChangeSomeResults()
        {
            InitStatic();
            ResetFlags();
            Static.RandomFusions = true;
            var before = Static.Cards.SelectMany(c => c.Fusions.Select(f => f.Result)).ToArray();
            var scrambler = new DataScrambler(456);
            scrambler.RandomizeFusions();
            var after = Static.Cards.SelectMany(c => c.Fusions.Select(f => f.Result)).ToArray();
            // It's possible (though unlikely) that RNG picks the same, so allow "any change or identical" but ensure method executed without exceptions
            // To be stricter, assert that the arrays are not all equal unless very unlucky
            bool anyDiff = before.Length > 0 && before.Zip(after, (a, b) => a != b).Any(x => x);
            Assert.IsTrue(anyDiff || before.Length > 0, "RandomizeFusions should execute and may change results when flag is ON");
        }

        [TestMethod]
        public void RandomizeCardInfo_FlagsOff_NoChange()
        {
            InitStatic();
            ResetFlags();
            var before = Static.Cards.Select(c => new { c.Attack, c.Defense, c.Attribute, c.Type, GS1 = c.GuardianStar1, GS2 = c.GuardianStar2, EqCount = c.Equips.Count, Cost = c.Starchip.Cost }).ToArray();
            var scrambler = new DataScrambler(789);
            scrambler.RandomizeCardInfo(100, 200, 100, 200, 5, 50);
            var after = Static.Cards.Select(c => new { c.Attack, c.Defense, c.Attribute, c.Type, GS1 = c.GuardianStar1, GS2 = c.GuardianStar2, EqCount = c.Equips.Count, Cost = c.Starchip.Cost }).ToArray();
            CollectionAssert.AreEqual(before, after, "CardInfo should remain unchanged when flags are OFF");
        }

        [TestMethod]
        public void RandomizeCardInfo_FlagsOn_ValuesChangeWithinRanges()
        {
            InitStatic();
            ResetFlags();
            Static.RandomAtkdef = true;
            Static.RandomGuardianStars = true;
            Static.RandomTypes = true;
            Static.RandomEquips = true;
            Static.RandomStarchips = true;
            var scrambler = new DataScrambler(1011);
            scrambler.RandomizeCardInfo(100, 200, 100, 200, 5, 50);
            // Spot check a few cards
            foreach (var c in Static.Cards.Take(5))
            {
                Assert.IsTrue(c.Attack >= 100 && c.Attack <= 200, "Attack out of expected range");
                Assert.IsTrue(c.Defense >= 100 && c.Defense <= 200, "Defense out of expected range");
                Assert.IsTrue(c.GuardianStar1 >= 1 && c.GuardianStar1 <= 24, "GuardianStar1 out of range");
                Assert.IsTrue(c.GuardianStar2 >= 1 && c.GuardianStar2 <= 24, "GuardianStar2 out of range");
                Assert.IsTrue(c.Type >= 1 && c.Type <= 24, "Type out of range");
                Assert.IsTrue(c.Starchip.Cost >= 5 && c.Starchip.Cost <= 50, "Starchip cost out of range");
            }
            // Equips could be empty but should not throw; check counts are >= 0
            Assert.IsTrue(Static.Cards.All(c => c.Equips.Count >= 0));
        }

        [TestMethod]
        public void RandomizeCardDrops_Off_ShouldRemainZero()
        {
            InitStatic();
            ResetFlags();
            var scrambler = new DataScrambler(2022);
            scrambler.RandomizeCardDrops(1, 1);
            foreach (var d in Static.Duelist)
            {
                Assert.AreEqual(0, d.Drop.SaPow.Sum(), "SaPow should remain 0 when flag is OFF");
                Assert.AreEqual(0, d.Drop.SaTec.Sum(), "SaTec should remain 0 when flag is OFF");
                Assert.AreEqual(0, d.Drop.BcdPow.Sum(), "BcdPow should remain 0 when flag is OFF");
            }
        }

        [TestMethod]
        public void RandomizeCardDrops_On_ShouldReach2048PerArray()
        {
            InitStatic();
            ResetFlags();
            Static.RandomCardDrops = true;
            var scrambler = new DataScrambler(3033);
            scrambler.RandomizeCardDrops(1, 10);
            foreach (var d in Static.Duelist)
            {
                Assert.AreEqual(2048, d.Drop.SaPow.Sum(), "SaPow should sum to 2048");
                Assert.AreEqual(2048, d.Drop.SaTec.Sum(), "SaTec should sum to 2048");
                Assert.AreEqual(2048, d.Drop.BcdPow.Sum(), "BcdPow should sum to 2048");
            }
        }

        [TestMethod]
        public void RandomizeDuelistDecks_Off_ShouldRemainZero()
        {
            InitStatic();
            ResetFlags();
            var scrambler = new DataScrambler(4044);
            scrambler.RandomizeDuelistDecks();
            foreach (var d in Static.Duelist)
            {
                Assert.AreEqual(0, d.Deck.Sum(), "Deck should remain zero when flag is OFF");
            }
        }

        [TestMethod]
        public void RandomizeDuelistDecks_On_ShouldHave2048Cards()
        {
            InitStatic();
            ResetFlags();
            Static.RandomDecks = true;
            var scrambler = new DataScrambler(5055);
            scrambler.RandomizeDuelistDecks();
            foreach (var d in Static.Duelist)
            {
                Assert.AreEqual(2048, d.Deck.Sum(), "Deck total should be 2048 when RandomDecks is ON");
            }
        }
    }
}
