using System;
using System.Collections.Generic;
using System.Linq;
using FMLib.Models;
using FMLib.Utility;

namespace FMLib.Randomizer
{
    /// <summary>
    /// Handles all fusion randomization logic (pure random and French Vanilla type-aware mode).
    /// Maintains per-type caches and uses FMRandomizationUtils for search operations.
    /// </summary>
    public class FusionsRandomizationService
    {
        private readonly Random _rng;

        // Type-based caches for efficient candidate lookups
        private Dictionary<int, List<Card>> _cardsByType;
        private Dictionary<int, List<Card>> _cardsByTypeSortedByAttack;
        private bool _needsTypeCacheBuild = true;

        public FusionsRandomizationService(Random rng)
        {
            _rng = rng ?? new Random();
        }

        private void BuildTypeCaches()
        {
            _cardsByType = new Dictionary<int, List<Card>>();
            _cardsByTypeSortedByAttack = new Dictionary<int, List<Card>>();
            if (Static.Cards == null) return;

            foreach (var c in Static.Cards)
            {
                if (c == null) continue;
                var key = c.Type;
                if (!_cardsByType.TryGetValue(key, out var list))
                {
                    list = new List<Card>();
                    _cardsByType[key] = list;
                }
                list.Add(c);
            }
            foreach (var kv in _cardsByType)
            {
                _cardsByTypeSortedByAttack[kv.Key] = kv.Value.Where(x => x != null)
                    .OrderBy(x => x.Attack).ThenBy(x => x.Id).ToList();
            }
        }

        private void EnsureTypeCaches()
        {
            if (_needsTypeCacheBuild || _cardsByType == null || _cardsByType.Count == 0)
            {
                BuildTypeCaches();
                _needsTypeCacheBuild = false;
            }
        }

        public void RandomizeFusions()
        {
            if (Static.RandomFusions)
            {
                for (int i = 0; i < 722; i++)
                {
                    foreach (Fusion t in Static.Cards[i].Fusions)
                    {
                        t.Cards2 = _rng.Next(Static.HighId ? 1 : i, Static.CardCount);
                        t.Result = _rng.Next(Static.HighId ? 1 : i, Static.CardCount);
                    }
                }
            }

            if (!Static.RandomFusionsFrenchVanilla) return;

            _needsTypeCacheBuild = true; // Static.Cards may change before call
            EnsureTypeCaches();

            for (int i = 0; i < Static.Cards.Length; i++)
            {
                var card = Static.Cards[i];
                if (card == null || card.Fusions == null) continue;

                foreach (var t in card.Fusions)
                {
                    int origResultId = t.Result;
                    if (origResultId < 1 || origResultId > Static.Cards.Length) continue;
                    var origResult = Static.Cards[origResultId - 1];
                    if (origResult == null) continue;

                    // Delegate selection to the centralized French Vanilla utility
                    string caseLabel;
                    var chosen = FrenchVanillaUtils.ChooseReplacementForFusion(origResult, origResultId, _rng, _cardsByTypeSortedByAttack, out caseLabel);

                    if (chosen != null)
                    {
                        try
                        {
                            var m1Id = t.Cards1;
                            var m2Id = t.Cards2;
                            string m1Name = (m1Id >= 1 && m1Id <= Static.Cards.Length && Static.Cards[m1Id - 1] != null) ? Static.Cards[m1Id - 1].Name : "Unknown";
                            string m2Name = (m2Id >= 1 && m2Id <= Static.Cards.Length && Static.Cards[m2Id - 1] != null) ? Static.Cards[m2Id - 1].Name : "Unknown";
                            string origName = (origResultId >= 1 && origResultId <= Static.Cards.Length && Static.Cards[origResultId - 1] != null) ? Static.Cards[origResultId - 1].Name : "Unknown";
                            string chosenName = (chosen.Id >= 1 && chosen.Id <= Static.Cards.Length && Static.Cards[chosen.Id - 1] != null) ? Static.Cards[chosen.Id - 1].Name : "Unknown";
                            Logger.Info($"FrenchVanilla {caseLabel}: materials=({m1Id}:{m1Name}) + ({m2Id}:{m2Name}), originalResult={origResultId}:{origName}, chosenResult={chosen.Id}:{chosenName}");
                        }
                        catch { }

                        t.Result = chosen.Id;
                    }
                }
            }
        }
    }
}
