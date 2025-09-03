using System;
using System.Collections.Generic;
using System.Linq;
using FMLib.Models;

namespace FMLib.Utility
{
    /// <summary>
    /// Encapsulates French Vanilla fusion selection policy:
    /// - Compute dynamic attack threshold window based on percent
    /// - Prefer same-type candidates within window (exclude original)
    /// - Otherwise, pick closest-by-attack within same type (exclude original)
    /// - Otherwise, pick any-type candidate within window (exclude original)
    /// - Otherwise, pick a fully random card (exclude original)
    /// </summary>
    public static class FrenchVanillaUtils
    {
        public struct AttackWindow
        {
            public int Min;
            public int Max;
            public AttackWindow(int min, int max) { Min = min; Max = max; }
        }

        public static AttackWindow ComputeAttackWindow(int attack, int percent)
        {
            if (attack <= 0 || percent <= 0)
            {
                return new AttackWindow(attack <= 0 ? 0 : attack, attack <= 0 ? 0 : attack);
            }
            int delta = (int)Math.Ceiling(attack * (percent / 100.0));
            int minAtk = Math.Max(0, attack - delta);
            int maxAtk = attack + delta;
            return new AttackWindow(minAtk, maxAtk);
        }

        /// <summary>
        /// Choose replacement card ID for a fusion result under French Vanilla policy.
        /// Returns null if no suitable card is found (should not happen with valid Static.Cards).
        /// </summary>
        public static Card ChooseReplacementForFusion(Card originalResult, int excludeId, Random rng,
            Dictionary<int, List<Card>> cardsByTypeSortedByAttack, out string caseLabel)
        {
            caseLabel = null;
            if (originalResult == null) return null;
            int targetType = originalResult.Type;
            var window = ComputeAttackWindow(originalResult.Attack, Static.FusionThresholdPercent);

            // Case 1 & 2: same-type list via pre-sorted cache if provided
            if (cardsByTypeSortedByAttack != null && cardsByTypeSortedByAttack.TryGetValue(targetType, out var sameSorted))
            {
                int start = FMRandomizationUtils.LowerBoundByAttack(sameSorted, window.Min);
                int end = FMRandomizationUtils.UpperBoundByAttack(sameSorted, window.Max);
                var chosen1 = FMRandomizationUtils.PickRandomFromRange(sameSorted, start, end, excludeId, rng);
                if (chosen1 != null) { caseLabel = "Case1-SameTypeInRange"; return chosen1; }

                var chosen2 = FMRandomizationUtils.FindClosestByAttack(sameSorted, originalResult.Attack, excludeId);
                if (chosen2 != null) { caseLabel = "Case2-ClosestSameType"; return chosen2; }
            }

            // Case 3: any-type within window
            var candidates = Static.Cards.Where(c => c != null && c.Id != excludeId && c.Attack >= window.Min && c.Attack <= window.Max).ToList();
            if (candidates.Count > 0)
            {
                caseLabel = "Case3-AnyTypeInRange";
                return candidates[rng.Next(0, candidates.Count)];
            }

            // Case 4: fully random
            caseLabel = "Case4-FullyRandom";
            return FMRandomizationUtils.PickRandomFromAll(excludeId, rng);
        }

        /// <summary>
        /// Helper to map a 0-based index (card array position) through the French Vanilla policy.
        /// Returns the mapped 0-based index; if no mapping possible, returns the original index.
        /// </summary>
        public static int MapIndexThroughFrenchVanilla(int zeroBasedIndex, Random rng,
            Dictionary<int, List<Card>> cardsByTypeSortedByAttack)
        {
            int origId = zeroBasedIndex + 1;
            if (origId < 1 || origId > (Static.Cards?.Length ?? 0)) return zeroBasedIndex;
            var orig = Static.Cards[origId - 1];
            if (orig == null) return zeroBasedIndex;
            string _;
            var chosen = ChooseReplacementForFusion(orig, origId, rng ?? new Random(), cardsByTypeSortedByAttack, out _);
            return chosen == null ? zeroBasedIndex : chosen.Id - 1;
        }
    }
}
