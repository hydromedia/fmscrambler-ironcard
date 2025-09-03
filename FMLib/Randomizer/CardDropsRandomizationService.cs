using System;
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
        public CardDropsRandomizationService(Random rng)
        {
            _rng = rng ?? new Random();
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
                    t1.Drop.BcdPow[_rng.Next(0, 722)] += rate;
                    t1.Drop.SaPow[_rng.Next(0, 722)] += rate;
                    t1.Drop.SaTec[_rng.Next(0, 722)] += rate;
                    total_rate += rate;
                    if (total_rate == 2048) break;
                }
            }
        }
    }
}
