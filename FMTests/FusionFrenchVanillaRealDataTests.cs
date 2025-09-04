using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using FMLib.Utility;
using FMLib.Models;
using FMLib.Randomizer;

namespace FMTests
{
    [TestClass]
    public class FusionFrenchVanillaRealDataTests
    {
        // Helper: Load real cards from JSON and map textual TypeName -> numeric Type for tests.
        private static void LoadRealCardsAndAssignNumericTypes()
        {
            var svc = new DataSerializationService();
            var cards = svc.LoadCards(); // Has Attack, Name, TypeName; numeric Type is 0 by default

            // Map each distinct TypeName to a deterministic numeric id starting at 1
            var typeMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            int nextTypeId = 1;
            foreach (var c in cards)
            {
                var key = string.IsNullOrWhiteSpace(c.TypeName) ? "Unknown" : c.TypeName.Trim();
                if (!typeMap.TryGetValue(key, out var tid))
                {
                    tid = nextTypeId++;
                    typeMap[key] = tid;
                }
                c.Type = tid; // assign numeric Type used by French Vanilla logic
                // Ensure Fusions list exists for test-time wiring
                if (c.Fusions == null) c.Fusions = new List<Fusion>();
            }

            // Place into Static.Cards with proper size
            int maxId = Math.Max(722, cards.Max(x => x.Id));
            Static.SetCardCount(maxId);
            Static.Cards = new Card[maxId];
            foreach (var c in cards)
            {
                if (c.Id >= 1 && c.Id <= maxId)
                {
                    Static.Cards[c.Id - 1] = c;
                }
            }
            // Reset flags to French Vanilla mode for tests
            Static.RandomFusions = false;
            Static.RandomFusionsFrenchVanilla = true;
            Static.FusionThresholdPercent = 25; // default unless overridden per test
        }

        // Helper: Load real fusion list
        private static List<Fusion> LoadRealFusions()
        {
            var svc = new DataSerializationService();
            return svc.LoadFusions();
        }

        // Build a fresh copy of a fusion into the host card (Cards1) so the service can mutate its Result in place.
        private static Fusion AttachFusionToHost(Fusion f)
        {
            var host = Static.Cards[f.Cards1 - 1];
            if (host.Fusions == null) host.Fusions = new List<Fusion>();
            var copy = new Fusion(f.Cards1, f.Cards2, f.Result);
            host.Fusions.Add(copy);
            return copy;
        }

        // Compute candidate sets for validation based on the service policy, using current Static state.
        private static void ComputePolicySets(Card origResult, int excludeId, out List<int> sameTypeInRange, out List<Card> sameTypeAll, int pct)
        {
            bool useDefense = FrenchVanillaUtils.ShouldUseDefenseStat(origResult.Attack, origResult.Defense);
            int stat = useDefense ? origResult.Defense : origResult.Attack;
            int delta = stat <= 0 ? 0 : (int)Math.Ceiling(stat * (pct / 100.0));
            int minVal = Math.Max(0, stat - delta);
            int maxVal = stat + delta;
            int t = origResult.Type;

            sameTypeInRange = Static.Cards
                .Where(c => c != null && c.Id != excludeId && c.Type == t && (useDefense ? (c.Defense >= minVal && c.Defense <= maxVal) : (c.Attack >= minVal && c.Attack <= maxVal)))
                .Select(c => c.Id).ToList();

            sameTypeAll = Static.Cards.Where(c => c != null && c.Id != excludeId && c.Type == t).ToList();
        }

        // Picks a set of real fusion records satisfying a predicate over current Static cards.
        private static List<Fusion> PickFusions(Func<Fusion, bool> predicate, int maxCount)
        {
            var all = LoadRealFusions();
            var list = new List<Fusion>(maxCount);
            foreach (var f in all)
            {
                if (f.Cards1 < 1 || f.Cards1 > Static.Cards.Length) continue;
                if (f.Result < 1 || f.Result > Static.Cards.Length) continue;
                var host = Static.Cards[f.Cards1 - 1];
                var res = Static.Cards[f.Result - 1];
                if (host == null || res == null) continue;
                if (predicate(f))
                {
                    list.Add(f);
                    if (list.Count >= maxCount) break;
                }
            }
            return list;
        }

        [TestMethod]
        public void RealData_SameTypeWithinThreshold_ShouldChooseFromThatSet()
        {
            // Arrange: load real cards, assign numeric types, use default 25% window
            LoadRealCardsAndAssignNumericTypes();
            Static.FusionThresholdPercent = 25;

            // Collect a broad sample of real fusions where there exists at least 1 same-type card within the window (excluding original)
            var sample = PickFusions(f =>
            {
                var orig = Static.Cards[f.Result - 1];
                ComputePolicySets(orig, f.Result, out var stInRange, out var stAll, Static.FusionThresholdPercent);
                return stInRange.Count > 0; // we only need existence for validity check
            }, maxCount: 100);

            Assert.IsTrue(sample.Count > 0, "Could not find real fusions with same-type in-range candidates. Data issue?");

            // Act/Assert: For each, construct host fusion, run, and validate membership
            var scrambler = new DataScrambler(1337);
            foreach (var f in sample)
            {
                var host = Static.Cards[f.Cards1 - 1];
                // isolate per fusion: ensure fresh Fusions list so previous runs don't compound
                host.Fusions = new List<Fusion>();
                var fusion = AttachFusionToHost(f);

                var orig = Static.Cards[f.Result - 1];
                ComputePolicySets(orig, fusion.Result, out var stInRange, out var stAll, Static.FusionThresholdPercent);

                scrambler.RandomizeFusions();

                // VALID SET for this scenario = same-type within-threshold IDs (excluding original)
                // INVALID = anything not in that set (including original and different-type cards, even if in-range)
                Assert.IsTrue(stInRange.Contains(fusion.Result),
                    $"Expected fusion result to be one of same-type in-range candidates. FusionId (materials) {f.Cards1}+{f.Cards2} original={f.Result}. ValidSet=[{string.Join(",", stInRange)}] but got {fusion.Result}.");
            }
        }

        [TestMethod]
        public void RealData_NoInRangeSameType_ShouldChooseAnyTypeInRange()
        {
            // Arrange
            LoadRealCardsAndAssignNumericTypes();
            Static.FusionThresholdPercent = 5; // tighter window to force out-of-range cases

            // Find fusions where there are same-type cards but none in the 5% window
            var sample = PickFusions(f =>
            {
                var orig = Static.Cards[f.Result - 1];
                ComputePolicySets(orig, f.Result, out var stInRange, out var stAll, Static.FusionThresholdPercent);
                return stInRange.Count == 0 && stAll.Count > 0; // same-type exists, but all out of range
            }, maxCount: 60);

            Assert.IsTrue(sample.Count > 0, "No suitable real fusions found for any-type in-range scenario.");

            var scrambler = new DataScrambler(2025);
            foreach (var f in sample)
            {
                var host = Static.Cards[f.Cards1 - 1];
                host.Fusions = new List<Fusion>();
                var fusion = AttachFusionToHost(f);

                var orig = Static.Cards[f.Result - 1];
                int atk = orig.Attack;
                int delta = (int)Math.Ceiling(atk * (Static.FusionThresholdPercent / 100.0));
                int minAtk = Math.Max(0, atk - delta);
                int maxAtk = atk + delta;
                var anyInRange = new HashSet<int>(
                    Static.Cards.Where(c => c != null && c.Id != fusion.Result && c.Attack >= minAtk && c.Attack <= maxAtk)
                                .Select(c => c.Id));

                scrambler.RandomizeFusions();

                // VALID = any-type within threshold because no same-type in-range exists
                Assert.IsTrue(anyInRange.Contains(fusion.Result),
                    $"Expected result from any-type in-range set. ValidSet=[{string.Join(",", anyInRange)}], got={fusion.Result}");
            }
        }

        [TestMethod]
        public void RealData_NoSameType_ButAnyTypeInRange_ShouldChooseFromGlobalInRange()
        {
            // Arrange
            LoadRealCardsAndAssignNumericTypes();
            Static.FusionThresholdPercent = 20;

            // We'll choose sample fusions and then deliberately remove same-type alternatives by
            // temporarily reassigning their Type, to exercise policy step 3 on real data.
            var all = LoadRealFusions();
            var sample = all.Take(30).ToList();
            Assert.IsTrue(sample.Count > 0, "No fusions available in real dataset.");

            var scrambler = new DataScrambler(555);
            foreach (var f in sample)
            {
                if (f.Result < 1 || f.Result > Static.Cards.Length) continue;
                var orig = Static.Cards[f.Result - 1];
                if (orig == null) continue;

                // Determine window
                int atk = orig.Attack;
                int delta = (int)Math.Ceiling(atk * (Static.FusionThresholdPercent / 100.0));
                int minAtk = Math.Max(0, atk - delta);
                int maxAtk = atk + delta;

                // Identify all same-type cards except original, then temporarily reassign their type
                var sameTypeOthers = Static.Cards.Where(c => c != null && c.Id != f.Result && c.Type == orig.Type).ToList();
                if (sameTypeOthers.Count == 0)
                {
                    // Already meets requirement; proceed
                }
                var restore = new List<Tuple<Card,int>>();
                foreach (var c in sameTypeOthers)
                {
                    restore.Add(Tuple.Create(c, c.Type));
                    c.Type = orig.Type + 1000; // move them out of the type
                }

                try
                {
                    var host = Static.Cards[f.Cards1 - 1];
                    if (host == null) continue;
                    host.Fusions = new List<Fusion>();
                    var fusion = AttachFusionToHost(f);

                    var anyInRange = Static.Cards.Where(c => c != null && c.Id != fusion.Result && c.Attack >= minAtk && c.Attack <= maxAtk).Select(c => c.Id).ToList();
                    if (anyInRange.Count == 0) continue; // nothing to assert for this fusion

                    scrambler.RandomizeFusions();

                    // VALID = any in-range candidate (any type) since no same-type exists
                    Assert.IsTrue(anyInRange.Contains(fusion.Result),
                        $"Expected result from any-attribute in-range set. ValidSet=[{string.Join(",", anyInRange)}], got={fusion.Result}");
                }
                finally
                {
                    // Restore original types
                    foreach (var t in restore) t.Item1.Type = t.Item2;
                }
            }
        }

        [TestMethod]
        public void RealData_NoCandidatesInRange_ShouldChooseCompletelyRandomButNotOriginal()
        {
            // Arrange
            LoadRealCardsAndAssignNumericTypes();
            Static.FusionThresholdPercent = 0; // only exact attack matches will qualify as in-range

            // We want fusions where the original result's attack value is unique across all cards, and no same-type exists
            var all = LoadRealFusions();
            var sample = new List<Fusion>();

            // Precompute attack counts
            var attackCounts = new Dictionary<int, int>();
            foreach (var c in Static.Cards)
            {
                if (c == null) continue;
                if (!attackCounts.ContainsKey(c.Attack)) attackCounts[c.Attack] = 0;
                attackCounts[c.Attack]++;
            }

            foreach (var f in all)
            {
                if (f.Result < 1 || f.Result > Static.Cards.Length) continue;
                var orig = Static.Cards[f.Result - 1];
                if (orig == null) continue;
                // Unique attack value means 0%-window will have no other candidates
                if (!attackCounts.TryGetValue(orig.Attack, out var cnt) || cnt != 1) continue;

                // Also require there is at least one other card in the pool to pick randomly
                bool hasAlternative = Static.Cards.Any(c => c != null && c.Id != f.Result);
                if (!hasAlternative) continue;

                sample.Add(f);
                if (sample.Count >= 40) break;
            }

            Assert.IsTrue(sample.Count > 0, "No fusions with unique-attack results were found for 0% window test.");

            var scrambler = new DataScrambler(777);
            foreach (var f in sample)
            {
                var host = Static.Cards[f.Cards1 - 1];
                host.Fusions = new List<Fusion>();
                var fusion = AttachFusionToHost(f);

                scrambler.RandomizeFusions();

                // VALID = any card id not equal to the original result id; INVALID = keeping the original
                Assert.AreNotEqual(f.Result, fusion.Result, "With 0% threshold and unique attack, should not keep the original result if alternatives exist.");
                Assert.IsTrue(fusion.Result >= 1 && fusion.Result <= Static.Cards.Length, "Chosen fusion id must be a valid card id.");
            }

            // Restore default threshold for other tests
            Static.FusionThresholdPercent = 25;
        }
    }
}
