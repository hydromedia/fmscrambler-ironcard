using System;
using System.Collections.Generic;
using System.Linq;
using FMLib.Models;

namespace FMLib.Utility
{
    /// <summary>
    /// Common helper utilities used by randomization services.
    /// Kept free of service-specific state.
    /// </summary>
    public static class FMRandomizationUtils
    {
        // Binary search: first index with Attack >= target
        public static int LowerBoundByAttack(List<Card> sorted, int targetAttack)
        {
            int lo = 0, hi = sorted.Count; // [lo, hi)
            while (lo < hi)
            {
                int mid = lo + ((hi - lo) >> 1);
                if (sorted[mid].Attack < targetAttack) lo = mid + 1; else hi = mid;
            }
            return lo; // may equal Count
        }

        // Binary search: first index with Attack > target
        public static int UpperBoundByAttack(List<Card> sorted, int targetAttack)
        {
            int lo = 0, hi = sorted.Count; // [lo, hi)
            while (lo < hi)
            {
                int mid = lo + ((hi - lo) >> 1);
                if (sorted[mid].Attack <= targetAttack) lo = mid + 1; else hi = mid;
            }
            return lo;
        }
        
        // Binary search: first index with Defense >= target
        public static int LowerBoundByDefense(List<Card> sorted, int targetDefense)
        {
            int lo = 0, hi = sorted.Count; // [lo, hi)
            while (lo < hi)
            {
                int mid = lo + ((hi - lo) >> 1);
                if (sorted[mid].Defense < targetDefense) lo = mid + 1; else hi = mid;
            }
            return lo; // may equal Count
        }

        // Binary search: first index with Defense > target
        public static int UpperBoundByDefense(List<Card> sorted, int targetDefense)
        {
            int lo = 0, hi = sorted.Count; // [lo, hi)
            while (lo < hi)
            {
                int mid = lo + ((hi - lo) >> 1);
                if (sorted[mid].Defense <= targetDefense) lo = mid + 1; else hi = mid;
            }
            return lo;
        }

        public static Card PickRandomFromRange(List<Card> sorted, int startIdx, int endExclusive, int excludeId, Random rng)
        {
            if (sorted == null) return null;
            int count = endExclusive - startIdx;
            if (count <= 0) return null;
            for (int tries = 0; tries < 8; tries++)
            {
                int pickIdx = startIdx + rng.Next(0, count);
                var c = sorted[pickIdx];
                if (c != null && c.Id != excludeId) return c;
            }
            for (int i = startIdx; i < endExclusive; i++)
            {
                var c = sorted[i];
                if (c != null && c.Id != excludeId) return c;
            }
            return null;
        }
        
        // Defense-based version for picking from range is identical in implementation
        // but kept separate to maintain semantic clarity in calling code
        public static Card PickRandomFromRangeByDefense(List<Card> sorted, int startIdx, int endExclusive, int excludeId, Random rng)
        {
            return PickRandomFromRange(sorted, startIdx, endExclusive, excludeId, rng);
        }

        public static Card PickRandomFromAll(int excludeId, Random rng)
        {
            if (Static.Cards == null || Static.Cards.Length == 0) return null;
            for (int tries = 0; tries < 16; tries++)
            {
                var c = Static.Cards[rng.Next(0, Static.Cards.Length)];
                if (c != null && c.Id != excludeId) return c;
            }
            foreach (var c in Static.Cards)
            {
                if (c != null && c.Id != excludeId) return c;
            }
            return null;
        }
    }
}
