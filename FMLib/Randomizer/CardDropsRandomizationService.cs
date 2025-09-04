using System;
using System.Collections.Generic;
using System.Linq;
using FMLib.Models;
using FMLib.Utility;

namespace FMLib.Randomizer
{
    /// <summary>
    /// Handles randomization of duelist drop tables.
    /// </summary>
    public class CardDropsRandomizationService
    {
        private readonly Random _rng;
        private Dictionary<int, List<Card>> _cardsByTypeSortedByAttack;
        private Dictionary<int, List<Card>> _cardsByTypeSortedByDefense;
        private bool _needsCache = true;

        public CardDropsRandomizationService(Random rng)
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

        public void Randomize(int minDropRate, int maxDropRate)
        {
            if (!Static.RandomCardDrops) return;

            foreach (Duelist t1 in Static.Duelist)
            {
                if (t1 == null) continue;
                var total_rate = 0;
                while (true)
                {
                    var initialRate = _rng.Next(minDropRate, maxDropRate);
                    var rate = initialRate;
                    if (total_rate + rate > 2048)
                    {
                        rate = 2048 - total_rate;
                    }

                    int i1 = _rng.Next(0, 722);
                    int i2 = _rng.Next(0, 722);
                    int i3 = _rng.Next(0, 722);

                    if (Static.RandomDropsFrenchVanilla)
                    {
                        EnsureCaches();
                        // Map each pick with FV and log case labels
                        i1 = MapWithLogging(i1, out var log1);
                        i2 = MapWithLogging(i2, out var log2);
                        i3 = MapWithLogging(i3, out var log3);
                        try
                        {
                            Logger.Info($"DropsFV: duelist={t1.Name ?? "Unknown"} picks=({log1}),({log2}),({log3}) rate={rate} totalBefore={total_rate}");
                        }
                        catch { }
                    }
                    else
                    {
                        try
                        {
                            Logger.Info($"Drops: duelist={t1.Name ?? "Unknown"} picks=(BcdPow idx={i1}),(SaPow idx={i2}),(SaTec idx={i3}) rate={rate} totalBefore={total_rate}");
                        }
                        catch { }
                    }

                    t1.Drop.BcdPow[i1] += rate;
                    t1.Drop.SaPow[i2] += rate;
                    t1.Drop.SaTec[i3] += rate;
                    total_rate += rate;

                    if (total_rate == 2048) break;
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
