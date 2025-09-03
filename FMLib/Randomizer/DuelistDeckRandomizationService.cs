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
        private bool _needsCache = true;

        public DuelistDeckRandomizationService(Random rng)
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
                        idx = FrenchVanillaUtils.MapIndexThroughFrenchVanilla(idx, _rng, _cardsByTypeSortedByAttack);
                    }
                    t1.Deck[idx]++;
                }
            }
        }
    }
}
