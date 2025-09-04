using System;
using System.Collections.Generic;
using System.Linq;
using FMLib.Models;
using FMLib.Utility;

namespace FMLib.Randomizer
{
    /// <summary>
    /// Randomizes duelist decks to contain 2048 total cards each, distributed randomly across card IDs.
    /// Supports French Vanilla mode to bias picks toward similar cards by type/attack window.
    /// </summary>
    public class DuelistDeckRandomizationService
    {
        private readonly Random _rng;
        private Dictionary<int, List<Card>> _cardsByTypeSortedByAttack;
        private Dictionary<int, List<Card>> _cardsByTypeSortedByDefense;
        private bool _needsCache = true;

        public DuelistDeckRandomizationService(Random rng)
        {
            _rng = rng ?? new Random();
        }

        private void BuildCaches()
        {
            _cardsByTypeSortedByAttack = new Dictionary<int, List<Card>>();
            _cardsByTypeSortedByDefense = new Dictionary<int, List<Card>>();
            if (Static.Cards == null) return;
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
            foreach (var kv in byType)
            {
                // Build attack-sorted cache
                _cardsByTypeSortedByAttack[kv.Key] = kv.Value.Where(x => x != null)
                    .OrderBy(x => x.Attack).ThenBy(x => x.Id).ToList();
                
                // Build defense-sorted cache
                _cardsByTypeSortedByDefense[kv.Key] = kv.Value.Where(x => x != null)
                    .OrderBy(x => x.Defense).ThenBy(x => x.Id).ToList();
            }
            _needsCache = false;
        }

        private void EnsureCaches()
        {
            if (_needsCache || _cardsByTypeSortedByAttack == null || _cardsByTypeSortedByAttack.Count == 0)
                BuildCaches();
        }

        public void Randomize()
        {
            if (!Static.RandomDecks || Static.Duelist == null) return;
            foreach (Duelist t1 in Static.Duelist)
            {
                if (t1 == null || t1.Deck == null) continue;
                // Clear existing counts
                for (int i = 0; i < t1.Deck.Length; i++) t1.Deck[i] = 0;
                for (int ix = 0; ix < 2048; ix++)
                {
                    int idx = _rng.Next(0, 722);
                    if (Static.RandomDecksFrenchVanilla)
                    {
                        EnsureCaches();
                        int mapped = MapWithLogging(idx, out var log);
                        try { Logger.Info($"DeckFV: duelist={t1.Name ?? "Unknown"} pick={log}"); } catch { }
                        idx = mapped;
                    }
                    else
                    {
                        try { Logger.Info($"Deck: duelist={t1.Name ?? "Unknown"} pick=idx={idx} id={idx + 1}:{Static.Cards[idx]?.Name ?? "Unknown"}"); } catch { }
                    }
                    t1.Deck[idx]++;
                }
            }
        }

        private int MapWithLogging(int pickIdx, out string log)
        {
            log = string.Empty;
            int origId = pickIdx + 1;
            string caseLabel = "Simple";
            string fromName = null;
            string toName = null;
            int mappedIdx = pickIdx;
            try
            {
                if (origId >= 1 && origId <= (Static.Cards?.Length ?? 0))
                {
                    var orig = Static.Cards[origId - 1];
                    fromName = orig?.Name ?? "Unknown";
                    if (orig != null)
                    {
                        // Pass both attack and defense sorted caches to consider the defense threshold
                        var chosen = FrenchVanillaUtils.ChooseReplacementForFusion(
                            orig, 
                            origId, 
                            _rng, 
                            _cardsByTypeSortedByAttack, 
                            _cardsByTypeSortedByDefense, 
                            out caseLabel);
                        
                        if (chosen != null)
                        {
                            mappedIdx = chosen.Id - 1;
                            toName = chosen.Name ?? "Unknown";
                        }
                    }
                }
            }
            catch { }
            log = $"idx={pickIdx} id={origId}:{fromName ?? "?"} -> {caseLabel} -> idx={mappedIdx} id={mappedIdx + 1}:{toName ?? fromName ?? "?"}";
            return mappedIdx;
        }
    }
}
