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

        public static Card FindClosestByAttack(List<Card> sorted, int targetAttack, int excludeId)
        {
            if (sorted == null || sorted.Count == 0) return null;
            int pos = LowerBoundByAttack(sorted, targetAttack);
            int left = pos - 1;
            int right = pos;

            while (left >= 0 || right < sorted.Count)
            {
                // Advance left pointer to next non-excluded candidate
                int l = left;
                while (l >= 0 && (sorted[l] == null || sorted[l].Id == excludeId)) l--;
                // Advance right pointer to next non-excluded candidate
                int r = right;
                while (r < sorted.Count && (sorted[r] == null || sorted[r].Id == excludeId)) r++;

                bool hasLeft = l >= 0;
                bool hasRight = r < sorted.Count;
                if (!hasLeft && !hasRight) break;

                if (hasLeft && hasRight)
                {
                    int leftDiff = Math.Abs(sorted[l].Attack - targetAttack);
                    int rightDiff = Math.Abs(sorted[r].Attack - targetAttack);
                    // Prefer smaller diff; break ties by favoring left
                    if (leftDiff <= rightDiff)
                    {
                        return sorted[l];
                    }
                    else
                    {
                        return sorted[r];
                    }
                }
                else if (hasLeft)
                {
                    return sorted[l];
                }
                else // hasRight
                {
                    return sorted[r];
                }
            }
            return null;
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
