using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using FMLib.Models;
using FMLib.Randomizer;
using FMLib.Utility;
using System.Collections.Generic;

namespace FMTests
{
    [TestClass]
    public class FusionFrenchVanillaLoggingTests
    {
        private static Card MakeCard(int id, string name, int atk, int type)
        {
            return new Card
            {
                Id = id,
                Name = name,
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
            Static.SetCardCount(722);
            Static.Cards = new Card[722];
            Static.RandomFusions = false;
            Static.RandomFusionsFrenchVanilla = true;
            Static.FusionThresholdPercent = 25; // default
        }

        [TestMethod]
        public void Logs_Should_Reflect_Case1_SameTypeInRange_And_IdsNames_Correct()
        {
            ResetStatic();

            // Host fusion (cards1=1, cards2=2, result=100)
            var host = MakeCard(1, "HostCard", 500, 99);
            var fusion = new Fusion(1, 2, 100);
            host.Fusions.Add(fusion);
            Static.Cards[host.Id - 1] = host;

            // Original result (type=10, atk=2000)
            var orig = MakeCard(100, "OrigResult", 2000, 10);
            Static.Cards[orig.Id - 1] = orig;

            // One same-type in-range candidate (unique, will be chosen) -> 25% window is [1500, 2500]
            var cand = MakeCard(150, "Candidate", 2100, 10);
            Static.Cards[cand.Id - 1] = cand;

            // Ensure no other viable same-type in-range candidates
            // Add a different-type in-range to ensure Case1 takes precedence
            var other = MakeCard(160, "OtherType", 2050, 11);
            Static.Cards[other.Id - 1] = other;

            // Prepare a dedicated log file in the test bin directory
            var logName = $"fmtests_frenchvanilla_log_{Guid.NewGuid():N}.log";
            Logger.Initialize(logName, redirectConsole: false);

            // Run via DataScrambler to exercise the service and logging
            var scrambler = new DataScrambler(12345);
            scrambler.RandomizeFusions();

            // After randomization, fusion.Result should be the candidate id
            Assert.AreEqual(150, fusion.Result, "Expected the same-type in-range candidate to be chosen.");

            // Shutdown logger to release handle so test can read the file reliably
            Logger.Shutdown();

            // Read log and verify there is a line describing the exact case with correct ids and names
            var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, logName);
            Assert.IsTrue(File.Exists(logPath), "Expected log file to exist after Logger.Initialize.");
            // Open with share-friendly mode in case other handles are present in CI
            string found = null;
            using (var fs = new FileStream(logPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var sr = new StreamReader(fs))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    if (line.Contains("FrenchVanilla") && line.Contains("Case1-SameTypeInRange") &&
                        line.Contains("materials=(1:HostCard) + (2:Unknown)") &&
                        line.Contains("originalResult=100:OrigResult") &&
                        line.Contains("chosenResult=150:Candidate"))
                    {
                        found = line;
                        break;
                    }
                }
            }

            Assert.IsTrue(found != null, "Expected a FrenchVanilla Case1-SameTypeInRange log line with correct ids and names.");
        }
    }
}
