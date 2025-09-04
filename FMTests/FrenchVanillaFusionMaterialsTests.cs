using System;
using System.Collections.Generic;
using System.Linq;
using FMLib.Models;
using FMLib.Utility;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FMTests
{
    [TestClass]
    public class FrenchVanillaFusionMaterialsTests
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
            // Fill remaining with placeholders to avoid null effects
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
        public void FVFusion_MaterialsTypes_Step_Used_When_Enabled()
        {
            // Setup: original result is type 99 (no same-type exists in placeholder pool), ATK 2000.
            var origResult = MakeCard(100, 2000, 99);
            // Materials types: 3 and 7. Provide one candidate of type 3 in range.
            var matCand = MakeCard(150, 2050, 3);
            // Another in-range different type to ensure Case3 would have options
            var other = MakeCard(160, 2060, 8);

            InitStaticCards(origResult, matCand, other);
            Static.FusionThresholdPercent = 10; // ±10% => ±200
            Static.UseFvFusionMaterialTypes = true;

            var cache = BuildTypeCache();
            var rng = new Random(12345);
            string caseLabel;

            var chosen = FrenchVanillaUtils.ChooseReplacementForFusion(
                originalResult: origResult,
                excludeId: origResult.Id,
                rng: rng,
                cardsByTypeSortedByAttack: cache,
                cardsByTypeSortedByDefense: null,
                out caseLabel,
                materialType1: 3,
                materialType2: 7);

            Assert.IsNotNull(chosen, "Expected a chosen card");
            Assert.IsTrue(chosen.Type == 3 || chosen.Type == 7, $"Chosen card should be of one of the material types, but was type={chosen.Type}, case={caseLabel}");
        }

        [TestMethod]
        public void FVFusion_MaterialsTypes_Step_Not_Used_When_Disabled()
        {
            var origResult = MakeCard(100, 2000, 99);
            var matCand = MakeCard(150, 2050, 3); // would match materials step if enabled
            var other = MakeCard(160, 2060, 8);

            InitStaticCards(origResult, matCand, other);
            Static.FusionThresholdPercent = 10; // ±200
            Static.UseFvFusionMaterialTypes = false;

            var cache = BuildTypeCache();
            var rng = new Random(12345);
            string caseLabel;

            var chosen = FrenchVanillaUtils.ChooseReplacementForFusion(
                originalResult: origResult,
                excludeId: origResult.Id,
                rng: rng,
                cardsByTypeSortedByAttack: cache,
                cardsByTypeSortedByDefense: null,
                out caseLabel,
                materialType1: 3,
                materialType2: 7);

            Assert.IsNotNull(chosen, "Expected a chosen card");
            // Since we now support defense stats, the case label may include the stat used
            Assert.IsTrue(caseLabel.StartsWith("Case3-AnyTypeInRange"), "Expected fallback to any-type in-range when materials option disabled");
        }
    }
}
