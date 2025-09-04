using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using FMLib.Models;
using FMLib.Randomizer;
using FMLib.Utility;
using System.Collections.Generic;

namespace FMTests
{
    [TestClass]
    public class FusionFrenchVanillaNewLogicTests
    {
        private static Card MakeCard(int id, int atk, int type)
        {
            return new Card
            {
                Id = id,
                Attack = atk,
                Defense = 0,
                Attribute = 0,
                Type = type,
                GuardianStar1 = 0,
                GuardianStar2 = 0,
                Fusions = new List<Fusion>(),
                Equips = new List<int>()
            };
        }

        private static void ResetStatic()
        {
            Static.Cards = new Card[722];
            Static.SetCardCount(722);
            Static.RandomFusions = false;
            Static.RandomFusionsFrenchVanilla = true;
            Static.FusionThresholdPercent = 25; // reset default
        }

        private static void SetupHostWithFusion(int hostId, int material2, int resultId, out Card host, out Fusion f)
        {
            host = MakeCard(hostId, 500, 99);
            f = new Fusion(hostId, material2, resultId);
            host.Fusions.Add(f);
            Static.Cards[host.Id - 1] = host;
        }

        [TestMethod]
        public void DynamicThreshold_IsApplied_ForInRangeSameType()
        {
            ResetStatic();
            SetupHostWithFusion(1, 2, 100, out var host, out var fusion);

            Static.Cards[100 - 1] = MakeCard(100, 2000, 1); // original result

            // Set threshold to 10% => window [1800, 2200]
            Static.FusionThresholdPercent = 10;

            // 2199 (within 10%) and same attr -> should be chosen (only candidate)
            Static.Cards[150 - 1] = MakeCard(150, 2199, 1);

            var scrambler = new DataScrambler(42);
            scrambler.RandomizeFusions();

            Assert.AreEqual(150, fusion.Result, "Expected same-type candidate within dynamic 10% window to be chosen.");
        }

        [TestMethod]
        public void RandomFromAll_WhenNoCandidatesInRange_IncludingSameType()
        {
            ResetStatic();
            SetupHostWithFusion(1, 2, 100, out var host, out var fusion);

            Static.Cards[100 - 1] = MakeCard(100, 2000, 3); // original result type 3

            // Set threshold to 5% => window [1900, 2100]
            Static.FusionThresholdPercent = 5;

            // Same attribute candidates out of range: 1500 and 2600
            Static.Cards[201 - 1] = MakeCard(201, 1500, 3);
            Static.Cards[202 - 1] = MakeCard(202, 2600, 3);

            var scrambler = new DataScrambler(123);
            scrambler.RandomizeFusions();

            // With new policy, no in-range candidates at all -> pick random from all (excluding original)
            Assert.IsTrue(fusion.Result == 1 || fusion.Result == 201 || fusion.Result == 202,
                "Expected random pick from available non-original cards when no in-range candidates exist.");
            Assert.AreNotEqual(100, fusion.Result, "Should not keep original result when alternatives exist.");
        }

        [TestMethod]
        public void GlobalRandom_WhenNoSameTypeAndNoAnyInRange()
        {
            ResetStatic();
            SetupHostWithFusion(1, 2, 100, out var host, out var fusion);

            Static.Cards[100 - 1] = MakeCard(100, 2000, 1); // original result

            // Threshold 0% means only exact attack matches are in range; provide none
            Static.FusionThresholdPercent = 0;

            // Provide a different-attribute card out of range (e.g., 3000) so step 3 also fails
            Static.Cards[220 - 1] = MakeCard(220, 3000, 2);

            var scrambler = new DataScrambler(777);
            scrambler.RandomizeFusions();

            // Step 4 picks random from all (excluding original). The only non-null other entries are host (id 1) and the 220 card.
            Assert.IsTrue(fusion.Result == 1 || fusion.Result == 220, "Expected a random pick from all cards when no threshold candidates exist.");
            Assert.IsTrue(fusion.Result != 100, "Should not keep original result when alternatives exist.");

            // Reset threshold for subsequent tests
            Static.FusionThresholdPercent = 25;
        }
    }
}
