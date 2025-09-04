using System;
using System.Collections.Generic;
using FMLib.Models;

namespace FMLib.Utility
{
    /// <summary>
    /// Static Variables for application wide useage
    /// </summary>
    public class Static
    {
        /// <summary>
        /// Options (true / false)
        /// </summary>

        public static bool RandomFusions = false;
        public static bool RandomFusionsFrenchVanilla = false;
        // When enabled, FV fusion selection may consider the materials' types as a secondary step
        public static bool UseFvFusionMaterialTypes = false;

        /// <summary>
        /// Fusion threshold percentage (0..100). Used as ±percent window for attack similarity.
        /// Default 25. UI should clamp values to this range; setter also enforces bounds.
        /// </summary>
        private static int _fusionThresholdPercent = 25;
        public static int FusionThresholdPercent
        {
            get { return _fusionThresholdPercent; }
            set
            {
                if (value < 0) value = 0;
                if (value > 100) value = 100;
                _fusionThresholdPercent = value;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        public static bool GlitchFusions = false;
        /// <summary>
        /// 
        /// </summary>
        public static bool RandomAttributes = false;
        /// <summary>
        /// 
        /// </summary>
        public static bool RandomGuardianStars = false;
        /// <summary>
        /// 
        /// </summary>
        public static bool RandomCardDrops = false;
        /// <summary>
        /// 
        /// </summary>
        public static bool RandomTypes = false;
        /// <summary>
        /// 
        /// </summary>
        public static bool RandomStarchips = false;
        /// <summary>
        /// 
        /// </summary>
        public static bool GlitchGuardianStars = false;
        /// <summary>
        /// 
        /// </summary>
        public static bool RandomDecks = false;
        /// <summary>
        /// 
        /// </summary>
        public static bool GlitchAttributes = false;
        /// <summary>
        /// 
        /// </summary>
        public static bool RandomEquips = false;
        /// <summary>
        /// 
        /// </summary>
        public static bool HighId = false;
        /// <summary>
        /// 
        /// </summary>
        public static bool RandomAtkdef = false;

        // New stats randomization approach (by totals)
        public static bool RandomStatsByTotals = false;
        // Percentage variance for total stats delta (0..100 typical). Example: 20 => ±20% of total.
        private static int _randomStatVariance = 20;
        public static int RandomStatVariance
        {
            get { return _randomStatVariance; }
            set { _randomStatVariance = value < 0 ? 0 : value; }
        }
        // Maximum per-stat multiplier cap. Example: 2.0 => cap each stat at 2x its original value.
        private static decimal _maximumStatVariance = 2.0m;
        public static decimal MaximumStatVariance
        {
            get { return _maximumStatVariance; }
            set { _maximumStatVariance = value < 1.0m ? 1.0m : value; }
        }

        // French Vanilla modes for drops and decks
        public static bool RandomDropsFrenchVanilla = false;
        public static bool RandomDecksFrenchVanilla = false;
        /// <summary>
        /// 
        /// </summary>
        public static bool Spoiler = true;

        /// <summary>
        /// Count of Cards as Integer
        /// </summary>
        public static int CardCount;

        /// <summary>
        /// Card Array for all the 722 Cards in the game
        /// </summary>
        public static Card[] Cards = new Card[722];

        /// <summary>
        /// 
        /// </summary>
        public static Duelist[] Duelist = new Duelist[39];

        /// <summary>
        /// Method to set the Card Count
        /// </summary>
        /// <param name="c">Card Count as Integer</param>
        public static void SetCardCount(int c)
        {
            CardCount = c;
        }

        /// <summary>
        /// Path to the Game Folder
        /// </summary>
        public static string GameBinPath = string.Empty;
        /// <summary>
        /// 
        /// </summary>
        public static string SlusPath;
        /// <summary>
        /// 
        /// </summary>
        public static string WaPath;
        /// <summary>
        /// 
        /// </summary>
        public static string IsoPath;

        /// <summary>
        /// 
        /// </summary>
        public static bool UsedIso = false;
        /// <summary>
        /// 
        /// </summary>
        public static string RandomizerFileName;

        /// <summary>
        /// Helper - Dictionary to map chars from data to readable chars
        /// </summary>
        public static Dictionary<byte, char> Dict = new Dictionary<byte, char>();
        /// <summary>
        /// 
        /// </summary>
        public static Dictionary<char, byte> RDict = new Dictionary<char, byte>();
    }
}

