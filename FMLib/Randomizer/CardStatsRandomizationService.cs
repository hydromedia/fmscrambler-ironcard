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
                if (Static.RandomAtkdef)
                {
                    Static.Cards[i].Attack = _rng.Next(minAtk, maxAtk);
                    Static.Cards[i].Defense = _rng.Next(minDef, maxDef);
                }

                if (Static.GlitchAttributes)
                {
                    Static.Cards[i].Attribute = _rng.Next(1, 15);
                }

                if (Static.RandomGuardianStars)
                {
                    Static.Cards[i].GuardianStar1 = _rng.Next(1, 25);
                    Static.Cards[i].GuardianStar2 = _rng.Next(1, 25);
                }

                if (Static.RandomTypes)
                {
                    Static.Cards[i].Type = _rng.Next(1, 25);
                }

                if (Static.RandomEquips)
                {
                    for (int j = 0; j < _rng.Next(20); j++)
                    {
                        int rando = _rng.Next(1, 722);
                        Static.Cards[i].Equips.Add(rando);
                    }
                }

                if (Static.RandomStarchips)
                {
                    foreach (Card card in Static.Cards)
                    {
                        card.Starchip.Cost = _rng.Next(minCost, maxCost);
                    }
                }
            }
        }
    }
}
