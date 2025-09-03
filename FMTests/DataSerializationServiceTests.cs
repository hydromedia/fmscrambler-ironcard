using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using FMLib.Utility;
using FMLib.Models;
using System.Linq;
using System.Collections.Generic;

namespace FMTests
{
    [TestClass]
    public class DataSerializationServiceTests
    {
        [TestMethod]
        public void LoadCards_ShouldSucceed_AndHaveNonNegativeStats()
        {
            var svc = new DataSerializationService();
            var cards = svc.LoadCards();
            Assert.IsNotNull(cards, "Cards list is null");
            Assert.IsTrue(cards.Count > 0, "No cards loaded from JSON");
            // Check a sample of entries for valid defaults
            foreach (var c in cards.Take(10))
            {
                Assert.IsTrue(c.Id > 0, "Card Id should be > 0");
                Assert.IsNotNull(c.Name, "Card Name should not be null");
                Assert.IsTrue(c.Attack >= 0 && c.Defense >= 0, "Attack/Defense should be >= 0 after coalescing");
                Assert.IsNotNull(c.Starchip, "Starchip info should be initialized");
                Assert.IsTrue(c.Starchip.Cost >= 0, "Starchip cost should be >= 0");
            }
        }

        [TestMethod]
        public void LoadDuelists_ShouldSucceed_AndHaveHandSize()
        {
            var svc = new DataSerializationService();
            var duelists = svc.LoadDuelists();
            Assert.IsNotNull(duelists, "Duelists list is null");
            Assert.IsTrue(duelists.Count > 0, "No duelists loaded from JSON");
            foreach (var d in duelists)
            {
                Assert.IsTrue(d.Id > 0, "Duelist Id should be > 0");
                Assert.IsFalse(string.IsNullOrWhiteSpace(d.Name), "Duelist Name should not be empty");
                Assert.IsTrue(d.HandSize >= 0, "HandSize should be >= 0");
            }
        }

        [TestMethod]
        public void LoadFusions_ShouldSucceed_AndBuildIndexes()
        {
            var svc = new DataSerializationService();
            var fusions = svc.LoadFusions();
            Assert.IsNotNull(fusions, "Fusions list is null");
            Assert.IsTrue(fusions.Count > 0, "No fusions loaded from JSON");
            // FusionIndex is populated by the service
            Assert.IsTrue(FusionIndex.FusionToResult.Count > 0, "FusionToResult index is empty");
            Assert.IsTrue(FusionIndex.FusionToOther.Count > 0, "FusionToOther index is empty");
        }
    }
}
