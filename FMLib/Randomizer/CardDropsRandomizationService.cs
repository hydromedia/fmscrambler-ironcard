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
        private bool _needsCache = true;

        public CardDropsRandomizationService(Random rng)
        {
            _rng = rng ?? new Random();
        }

        private void BuildCaches()
        {
            _cardsByTypeSortedByAttack = new Dictionary<int, List<Card>>();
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
                _cardsByTypeSortedByAttack[kv.Key] = kv.Value.Where(x => x != null)
                    .OrderBy(x => x.Attack).ThenBy(x => x.Id).ToList();
            }
            _needsCache = false;
        }

        private void EnsureCaches()
        {
            if (_needsCache || _cardsByTypeSortedByAttack == null || _cardsByTypeSortedByAttack.Count == 0)
                BuildCaches();
        }

        private int MapThroughFrenchVanilla(int pickIdx)
        {
            int origId = pickIdx + 1;
            if (origId < 1 || origId > Static.Cards.Length) return pickIdx;
            var orig = Static.Cards[origId - 1];
            if (orig == null) return pickIdx;
            EnsureCaches();
            string caseLabel;
            var chosen = FrenchVanillaUtils.ChooseReplacementForFusion(orig, origId, _rng, _cardsByTypeSortedByAttack, out caseLabel);
            if (chosen == null) return pickIdx;
            return chosen.Id - 1;
        }

        public void Randomize(int minDropRate, int maxDropRate)
        {
            if (!Static.RandomCardDrops) return;

            foreach (Duelist t1 in Static.Duelist)
            {
                var total_rate = 0;
                while (true)
                {
                    var rate = _rng.Next(minDropRate, maxDropRate);
                    if (total_rate + rate > 2048)
                    {
                        rate = 2048 - total_rate;
                    }

                    int i1 = _rng.Next(0, 722);
                    int i2 = _rng.Next(0, 722);
                    int i3 = _rng.Next(0, 722);

                    if (Static.RandomDropsFrenchVanilla)
                    {
                        i1 = MapThroughFrenchVanilla(i1);
                        i2 = MapThroughFrenchVanilla(i2);
                        i3 = MapThroughFrenchVanilla(i3);
                    }

                    t1.Drop.BcdPow[i1] += rate;
                    t1.Drop.SaPow[i2] += rate;
                    t1.Drop.SaTec[i3] += rate;
                    total_rate += rate;
                    if (total_rate == 2048) break;
                }
            }
        }
    }
}
