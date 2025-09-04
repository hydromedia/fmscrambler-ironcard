using System;
using System.Collections.Generic;
using System.Linq;
using FMLib.Models;

namespace FMLib.Utility
{
    /// <summary>
    /// Encapsulates French Vanilla fusion selection policy:
    /// - Check if defense is 50%+ greater than attack, if so use defense stat instead
    /// - Compute dynamic stat threshold window based on percent
    /// - Prefer same-type candidates within window (exclude original)
    /// - Optionally, when enabled and material types known, consider materials' types within window (exclude original)
    /// - Otherwise, pick any-type candidate within window (exclude original)
    /// - Otherwise, pick a fully random card (exclude original)
    /// </summary>
    public static class FrenchVanillaUtils
    {
        public struct StatWindow
        {
            public int Min;
            public int Max;
            public bool UseDefense; // Indicates whether window is for defense or attack
            public StatWindow(int min, int max, bool useDefense = false) { Min = min; Max = max; UseDefense = useDefense; }
        }
        
        /// <summary>
        /// Determines whether to use defense instead of attack based on the 50% rule.
        /// Returns true if defense is at least 50% more than attack.
        /// </summary>
        public static bool ShouldUseDefenseStat(int attack, int defense)
        {
            if (attack <= 0) return true; // Edge case - if attack is 0 or negative, use defense
            return defense >= attack * 1.5; // 50% more would be 1.5 times the attack
        }
        
        /// <summary>
        /// Computes a window (min/max range) for the given stat value and percentage
        /// </summary>
        public static StatWindow ComputeStatWindow(int statValue, int percent, bool useDefense)
        {
            if (statValue <= 0 || percent <= 0)
            {
                return new StatWindow(statValue <= 0 ? 0 : statValue, statValue <= 0 ? 0 : statValue, useDefense);
            }
            int delta = (int)Math.Ceiling(statValue * (percent / 100.0));
            int minVal = Math.Max(0, statValue - delta);
            int maxVal = statValue + delta;
            return new StatWindow(minVal, maxVal, useDefense);
        }
        
        // Helper methods to unify Attack/Defense logic without delegates/lambdas
        private static List<Card> TryGetSortedByType(Dictionary<int, List<Card>> byAttack, Dictionary<int, List<Card>> byDefense, int type, bool useDefense)
        {
            List<Card> list = null;
            if (useDefense)
            {
                if (byDefense != null) byDefense.TryGetValue(type, out list);
            }
            else
            {
                if (byAttack != null) byAttack.TryGetValue(type, out list);
            }
            return list;
        }
        
        private static int LowerBound(List<Card> list, int min, bool useDefense)
        {
            return useDefense ? FMRandomizationUtils.LowerBoundByDefense(list, min) : FMRandomizationUtils.LowerBoundByAttack(list, min);
        }
        
        private static int UpperBound(List<Card> list, int max, bool useDefense)
        {
            return useDefense ? FMRandomizationUtils.UpperBoundByDefense(list, max) : FMRandomizationUtils.UpperBoundByAttack(list, max);
        }
        
        private static Card PickRandomFromRangeByStat(List<Card> list, int start, int end, int excludeId, Random rng, bool useDefense)
        {
            return useDefense ? FMRandomizationUtils.PickRandomFromRangeByDefense(list, start, end, excludeId, rng) : FMRandomizationUtils.PickRandomFromRange(list, start, end, excludeId, rng);
        }
        
        private static int GetCardStat(Card c, bool useDefense)
        {
            return useDefense ? c.Defense : c.Attack;
        }
        
        private static List<Card> GetCandidatesAnyType(int excludeId, StatWindow window, bool useDefense)
        {
            var result = new List<Card>();
            foreach (var c in Static.Cards)
            {
                if (c == null || c.Id == excludeId) continue;
                int stat = GetCardStat(c, useDefense);
                if (stat >= window.Min && stat <= window.Max)
                {
                    result.Add(c);
                }
            }
            return result;
        }
        
        private static List<Card> GetCandidatesForTypesFromAllCards(HashSet<int> typeSet, int excludeId, StatWindow window, bool useDefense)
        {
            var list = new List<Card>();
            foreach (var c in Static.Cards)
            {
                if (c == null || c.Id == excludeId) continue;
                if (!typeSet.Contains(c.Type)) continue;
                int stat = GetCardStat(c, useDefense);
                if (stat >= window.Min && stat <= window.Max)
                {
                    list.Add(c);
                }
            }
            return list;
        }
        
        private static void AddCandidatesFromSortedRange(List<Card> acc, List<Card> list, int excludeId, int start, int end)
        {
            if (end > start)
            {
                for (int i = start; i < end; i++)
                {
                    var c = list[i];
                    if (c != null && c.Id != excludeId) acc.Add(c);
                }
            }
        }
        
        /// <summary>
        /// Overload that accepts both attack and defense sorted caches
        /// </summary>
        public static Card ChooseReplacementForFusion(Card originalResult, int excludeId, Random rng,
            Dictionary<int, List<Card>> cardsByTypeSortedByAttack, 
            Dictionary<int, List<Card>> cardsByTypeSortedByDefense, 
            out string caseLabel)
        {
            return ChooseReplacementForFusion(originalResult, excludeId, rng, cardsByTypeSortedByAttack, cardsByTypeSortedByDefense, out caseLabel, null, null);
        }

        /// <summary>
        /// Main implementation that handles defense threshold check and can accept both attack and defense sorted caches
        /// </summary>
        public static Card ChooseReplacementForFusion(Card originalResult, int excludeId, Random rng,
            Dictionary<int, List<Card>> cardsByTypeSortedByAttack, 
            Dictionary<int, List<Card>> cardsByTypeSortedByDefense,
            out string caseLabel,
            int? materialType1, int? materialType2)
        {
            caseLabel = null;
            if (originalResult == null) return null;
            
            // Short-circuit: Skip randomization for Equip and Magic cards
            if (originalResult.TypeName == "Equip" || originalResult.TypeName == "Magic")
            {
                caseLabel = "SkippedEquipMagic";
                return originalResult;
            }
            
            // Determine whether to use defense based on 50% threshold rule
            bool useDefense = ShouldUseDefenseStat(originalResult.Attack, originalResult.Defense);
            int targetType = originalResult.Type;
            
            // Compute appropriate window based on which stat we're using
            StatWindow window;
            if (useDefense) {
                window = ComputeStatWindow(originalResult.Defense, Static.FusionThresholdPercent, true);
            } else {
                window = ComputeStatWindow(originalResult.Attack, Static.FusionThresholdPercent, false);
            }
            
            string statUsed = useDefense ? "Defense" : "Attack";

            // Case 1: same-type in-range via pre-sorted cache if provided
            List<Card> sameSorted = TryGetSortedByType(cardsByTypeSortedByAttack, cardsByTypeSortedByDefense, targetType, useDefense);
            if (sameSorted != null)
            {
                int start = LowerBound(sameSorted, window.Min, useDefense);
                int end = UpperBound(sameSorted, window.Max, useDefense);
                var chosen1 = PickRandomFromRangeByStat(sameSorted, start, end, excludeId, rng, useDefense);
                if (chosen1 != null)
                {
                    caseLabel = $"Case1-SameTypeInRange-{statUsed}"; return chosen1;
                }
            }

            // Case 2.5: material-types within window (optional, only for fusions when enabled)
            if (Static.UseFvFusionMaterialTypes && (materialType1.HasValue || materialType2.HasValue))
            {
                var typeSet = new HashSet<int>();
                if (materialType1.HasValue) typeSet.Add(materialType1.Value);
                if (materialType2.HasValue) typeSet.Add(materialType2.Value);

                List<Card> matCandidates = null;
                if (typeSet.Count > 0)
                {
                    // Try caches first (attack/defense chosen by useDefense)
                    matCandidates = new List<Card>();
                    foreach (var t in typeSet)
                    {
                        var list = TryGetSortedByType(cardsByTypeSortedByAttack, cardsByTypeSortedByDefense, t, useDefense);
                        if (list != null && list.Count > 0)
                        {
                            int s = LowerBound(list, window.Min, useDefense);
                            int e = UpperBound(list, window.Max, useDefense);
                            AddCandidatesFromSortedRange(matCandidates, list, excludeId, s, e);
                        }
                    }

                    // Fallback to all-cards if no candidates from caches
                    if (matCandidates.Count == 0)
                    {
                        matCandidates = GetCandidatesForTypesFromAllCards(typeSet, excludeId, window, useDefense);
                    }
                }

                if (matCandidates != null && matCandidates.Count > 0)
                {
                    caseLabel = $"Case2_5-MaterialTypesInRange-{statUsed}";
                    return matCandidates[rng.Next(0, matCandidates.Count)];
                }
            }

            // Case 3: any-type within window (unified)
            var candidates = GetCandidatesAnyType(excludeId, window, useDefense);
            if (candidates.Count > 0)
            {
                caseLabel = $"Case3-AnyTypeInRange-{statUsed}";
                return candidates[rng.Next(0, candidates.Count)];
            }

            // Case 4: fully random
            caseLabel = "Case4-FullyRandom";
            return FMRandomizationUtils.PickRandomFromAll(excludeId, rng);
        }
    }
}
