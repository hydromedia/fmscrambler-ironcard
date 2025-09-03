using System;
using FMLib.Models;
using FMLib.Utility;

namespace FMLib.Randomizer
{
    /// <summary>
    /// Handles randomization of duelist decks.
    /// </summary>
    public class DuelistDeckRandomizationService
    {
        private readonly Random _rng;
        public DuelistDeckRandomizationService(Random rng)
        {
            _rng = rng ?? new Random();
        }

        public void Randomize()
        {
            if (!Static.RandomDecks) return;

            foreach (Duelist t1 in Static.Duelist)
            {
                for (int ix = 0; ix < 2048; ix++)
                {
                    t1.Deck[_rng.Next(0, 722)]++;
                }
            }
        }
    }
}
