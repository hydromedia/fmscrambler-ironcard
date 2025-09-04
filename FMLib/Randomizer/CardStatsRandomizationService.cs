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

                // Short-circuit: Skip randomization for Equip and Magic cards
                if (card.TypeName == "Equip" || card.TypeName == "Magic")
                {
                    continue;
                }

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

                    // caps using decimal multiplier
                    long atkCap = (long)Math.Floor(origAtk * Static.MaximumStatVariance);
                    long defCap = (long)Math.Floor(origDef * Static.MaximumStatVariance);
                    if (newAtkL > atkCap) newAtkL = atkCap;
                    if (newDefL > defCap) newDefL = defCap;
                    if (newAtkL < 0) newAtkL = 0;
                    if (newDefL < 0) newDefL = 0;

                    int finalAtk = (int)newAtkL;
                    int finalDef = (int)newDefL;

                    Logger.Info($"CardStatsByTotals: id={card.Id}:{card.Name ?? "Unknown"} origAtk={origAtk} origDef={origDef} total={total} varPct={varPct} pickedPct={pct} deltaTotal={deltaTotal} split={split} deltaAtk={deltaAtk} deltaDef={deltaDef} atkCap={atkCap} defCap={defCap} finalAtk={finalAtk} finalDef={finalDef}");

                    card.Attack = finalAtk;
                    card.Defense = finalDef;
                }
                else if (Static.RandomAtkdef)
                {
                    int newAtk = _rng.Next(minAtk, maxAtk);
                    int newDef = _rng.Next(minDef, maxDef);
                    Logger.Info($"CardStatsSimple: id={card.Id}:{card.Name ?? "Unknown"} minAtk={minAtk} maxAtk={maxAtk} minDef={minDef} maxDef={maxDef} chosenAtk={newAtk} chosenDef={newDef}");
                    card.Attack = newAtk;
                    card.Defense = newDef;
                }

                if (Static.GlitchAttributes)
                {
                    int newAttr = _rng.Next(1, 15);
                    Logger.Info($"CardAttr: id={card.Id}:{card.Name ?? "Unknown"} -> attr={newAttr}");
                    card.Attribute = newAttr;
                }

                if (Static.RandomGuardianStars)
                {
                    int gs1 = _rng.Next(1, 25);
                    int gs2 = _rng.Next(1, 25);
                    Logger.Info($"CardGS: id={card.Id}:{card.Name ?? "Unknown"} -> GS1={gs1} GS2={gs2}");
                    card.GuardianStar1 = gs1;
                    card.GuardianStar2 = gs2;
                }

                if (Static.RandomTypes)
                {
                    int newType = _rng.Next(1, 25);
                    Logger.Info($"CardType: id={card.Id}:{card.Name ?? "Unknown"} -> type={newType}");
                    card.Type = newType;
                }

                if (Static.RandomEquips)
                {
                    int count = _rng.Next(20);
                    for (int j = 0; j < count; j++)
                    {
                        int rando = _rng.Next(1, 722);
                        card.Equips.Add(rando);
                    }
                    Logger.Info($"CardEquips: id={card.Id}:{card.Name ?? "Unknown"} added={count}");
                }

                if (Static.RandomStarchips && i == 0)
                {
                    foreach (Card c in Static.Cards)
                    {
                        if (c == null) continue;
                        int cost = _rng.Next(minCost, maxCost);
                        c.Starchip.Cost = cost;
                    }
                    Logger.Info($"StarchipCosts: range=[{minCost},{maxCost}] appliedToAllCards");
                }
            }
        }
    }
}
