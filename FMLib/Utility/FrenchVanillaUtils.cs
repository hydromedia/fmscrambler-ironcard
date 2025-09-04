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
            List<Card> sameSorted = null;
            if (useDefense && cardsByTypeSortedByDefense != null)
            {
                // Use defense-sorted cache if using defense and it's available
                cardsByTypeSortedByDefense.TryGetValue(targetType, out sameSorted);
                if (sameSorted != null)
                {
                    int start = FMRandomizationUtils.LowerBoundByDefense(sameSorted, window.Min);
                    int end = FMRandomizationUtils.UpperBoundByDefense(sameSorted, window.Max);
                    var chosen1 = FMRandomizationUtils.PickRandomFromRangeByDefense(sameSorted, start, end, excludeId, rng);
                    if (chosen1 != null)
                    {
                        caseLabel = $"Case1-SameTypeInRange-{statUsed}"; return chosen1;
                    }
                }
            }
            else if (!useDefense && cardsByTypeSortedByAttack != null)
            {
                // Use attack-sorted cache if using attack and it's available
                cardsByTypeSortedByAttack.TryGetValue(targetType, out sameSorted);
                if (sameSorted != null)
                {
                    int start = FMRandomizationUtils.LowerBoundByAttack(sameSorted, window.Min);
                    int end = FMRandomizationUtils.UpperBoundByAttack(sameSorted, window.Max);
                    var chosen1 = FMRandomizationUtils.PickRandomFromRange(sameSorted, start, end, excludeId, rng);
                    if (chosen1 != null)
                    {
                        caseLabel = $"Case1-SameTypeInRange-{statUsed}"; return chosen1;
                    }
                }
            }

            // Case 2.5: material-types within window (optional, only for fusions when enabled)
            if (Static.UseFvFusionMaterialTypes && (materialType1.HasValue || materialType2.HasValue))
            {
                var typeSet = new HashSet<int>();
                if (materialType1.HasValue) typeSet.Add(materialType1.Value);
                if (materialType2.HasValue) typeSet.Add(materialType2.Value);
                List<Card> matCandidates = null;
                
                if (useDefense && cardsByTypeSortedByDefense != null && typeSet.Count > 0)
                {
                    // Use defense for material type search
                    matCandidates = new List<Card>();
                    foreach (var t in typeSet)
                    {
                        if (cardsByTypeSortedByDefense.TryGetValue(t, out var list) && list != null && list.Count > 0)
                        {
                            int s = FMRandomizationUtils.LowerBoundByDefense(list, window.Min);
                            int e = FMRandomizationUtils.UpperBoundByDefense(list, window.Max);
                            if (e > s)
                            {
                                for (int i = s; i < e; i++)
                                {
                                    var c = list[i];
                                    if (c != null && c.Id != excludeId) matCandidates.Add(c);
                                }
                            }
                        }
                    }
                }
                else if (!useDefense && cardsByTypeSortedByAttack != null && typeSet.Count > 0)
                {
                    // Use attack for material type search
                    matCandidates = new List<Card>();
                    foreach (var t in typeSet)
                    {
                        if (cardsByTypeSortedByAttack.TryGetValue(t, out var list) && list != null && list.Count > 0)
                        {
                            int s = FMRandomizationUtils.LowerBoundByAttack(list, window.Min);
                            int e = FMRandomizationUtils.UpperBoundByAttack(list, window.Max);
                            if (e > s)
                            {
                                for (int i = s; i < e; i++)
                                {
                                    var c = list[i];
                                    if (c != null && c.Id != excludeId) matCandidates.Add(c);
                                }
                            }
                        }
                    }
                }
                else
                {
                    // Fallback if no cache provided: scan all cards
                    if (useDefense)
                    {
                        matCandidates = Static.Cards.Where(c => c != null && c.Id != excludeId && 
                            c.Defense >= window.Min && c.Defense <= window.Max && 
                            typeSet.Contains(c.Type)).ToList();
                    }
                    else
                    {
                        matCandidates = Static.Cards.Where(c => c != null && c.Id != excludeId && 
                            c.Attack >= window.Min && c.Attack <= window.Max && 
                            typeSet.Contains(c.Type)).ToList();
                    }
                }
                
                if (matCandidates != null && matCandidates.Count > 0)
                {
                    caseLabel = $"Case2_5-MaterialTypesInRange-{statUsed}";
                    return matCandidates[rng.Next(0, matCandidates.Count)];
                }
            }

            // Case 3: any-type within window
            List<Card> candidates;
            if (useDefense)
            {
                candidates = Static.Cards.Where(c => c != null && c.Id != excludeId && 
                    c.Defense >= window.Min && c.Defense <= window.Max).ToList();
            }
            else
            {
                candidates = Static.Cards.Where(c => c != null && c.Id != excludeId && 
                    c.Attack >= window.Min && c.Attack <= window.Max).ToList();
            }
            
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
