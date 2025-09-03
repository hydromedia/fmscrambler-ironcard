using System;
using FMLib.Models;
using FMLib.Utility;

namespace FMLib.Randomizer
{
    /// <summary>
    /// Handles randomization of card stats and related flags (attributes, types, guardian stars, equips, starchips).
    /// </summary>
    public class CardStatsRandomizationService
    {
        private readonly Random _rng;

        public CardStatsRandomizationService(Random rng)
        {
            _rng = rng ?? new Random();
        }

        public void Randomize(int minAtk, int maxAtk, int minDef, int maxDef, int minCost, int maxCost)
        {
            for (int i = 0; i < 722; i++)
            {
                var card = Static.Cards[i];
                if (card == null) continue;

                if (Static.RandomStatsByTotals)
                {
                    int origAtk = card.Attack;
                    int origDef = card.Defense;
                    long total = (long)origAtk + origDef;

                    // percent in [-variance, +variance]
                    int varPct = Static.RandomStatVariance;
                    int pct = _rng.Next(-varPct, varPct + 1);
                    // compute delta total, integer rounding
                    long deltaTotal = (long)Math.Round(total * (pct / 100.0));

                    // split randomly between atk/def
                    int split = _rng.Next(0, Math.Abs((int)deltaTotal) + 1);
                    if (deltaTotal < 0) split = -split;
                    long deltaAtk = split;
                    long deltaDef = deltaTotal - deltaAtk;

                    long newAtkL = origAtk + deltaAtk;
                    long newDefL = origDef + deltaDef;

                    // caps
                    long atkCap = (long)origAtk * Static.MaximumStatVariance;
                    long defCap = (long)origDef * Static.MaximumStatVariance;
                    if (newAtkL > atkCap) newAtkL = atkCap;
                    if (newDefL > defCap) newDefL = defCap;
                    if (newAtkL < 0) newAtkL = 0;
                    if (newDefL < 0) newDefL = 0;

                    card.Attack = (int)newAtkL;
                    card.Defense = (int)newDefL;
                }
                else if (Static.RandomAtkdef)
                {
                    card.Attack = _rng.Next(minAtk, maxAtk);
                    card.Defense = _rng.Next(minDef, maxDef);
                }

                if (Static.GlitchAttributes)
                {
                    card.Attribute = _rng.Next(1, 15);
                }

                if (Static.RandomGuardianStars)
                {
                    card.GuardianStar1 = _rng.Next(1, 25);
                    card.GuardianStar2 = _rng.Next(1, 25);
                }

                if (Static.RandomTypes)
                {
                    card.Type = _rng.Next(1, 25);
                }

                if (Static.RandomEquips)
                {
                    for (int j = 0; j < _rng.Next(20); j++)
                    {
                        int rando = _rng.Next(1, 722);
                        card.Equips.Add(rando);
                    }
                }

                if (Static.RandomStarchips)
                {
                    foreach (Card c in Static.Cards)
                    {
                        if (c == null) continue;
                        c.Starchip.Cost = _rng.Next(minCost, maxCost);
                    }
                }
            }
        }
    }
}
