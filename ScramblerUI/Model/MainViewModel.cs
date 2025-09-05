using System;
using System.ComponentModel;
using FMLib.Utility;

namespace FMScrambler.Model
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged = delegate { };

        public MainViewModel()
        {
            // Initialize Static flags to reflect default UI settings
            Static.RandomFusionsFrenchVanilla = _checkboxRandomFusionsFrenchVanilla;
            Static.RandomFusions = _checkboxRandomFusions;
            Static.RandomCardDrops = _checkboxRandomCardDrops;
            Static.RandomDecks = _checkboxRandomDecks;
            Static.Spoiler = _checkboxSpoilerFiles;
            Static.FusionThresholdPercent = _fusionThresholdPercent;
            // Initialize new stats-by-totals flags
            Static.RandomStatsByTotals = _checkboxRandomStatsByTotals;
            Static.RandomStatVariance = _randomStatVariance;
            Static.MaximumStatVariance = _maximumStatVariance;
            // Initialize new French Vanilla toggles for Drops/Decks
            Static.RandomDropsFrenchVanilla = _checkboxRandomDropsFrenchVanilla;
            Static.RandomDecksFrenchVanilla = _checkboxRandomDecksFrenchVanilla;
            // Initialize new FV fusion materials toggle
            Static.UseFvFusionMaterialTypes = _checkboxUseFvFusionMaterialTypes;
            // Ensure ISO filename preview reflects defaults
            onIsoCheckbox();
        }

        private string _labelPath = "Nothing selected.";
        private string _textboxSeed;
        private bool _checkboxRandomAttributes;
        private bool _checkboxRandomTypes;
        private bool _checkboxRandomGuardianStars;
        private bool _checkboxGlitchGuardianStars;
        private bool _checkboxRandomCardDrops = true;
        private bool _checkboxRandomDecks = true;
        private bool _checkboxAttackDefenseRandomizing;
        private bool _checkboxGlitchCards;
        private bool _checkboxRandomEquips;
        private bool _checkboxRandomFusions;
        private bool _checkboxRandomFusionsFrenchVanilla = true;
        private bool _checkboxRandomStarchips;
        private int _textboxMinAttack = 1000;
        // New FV toggles for Drops/Decks
        private bool _checkboxRandomDropsFrenchVanilla;
        private bool _checkboxRandomDecksFrenchVanilla;
        private int _fusionThresholdPercent = FMLib.Utility.Static.FusionThresholdPercent;
        // New FV fusion materials toggle backing field
        private bool _checkboxUseFvFusionMaterialTypes = FMLib.Utility.Static.UseFvFusionMaterialTypes;
        private int _textboxMaxAttack = 3000;
        private int _textboxMinDefense = 1000;
        private int _textboxMaxDefense = 3000;
        private int _textboxMinCost = 0;
        private int _textboxMaxCost = 1000;
        private int _textboxMinDropRate = 4;
        private int _textboxMaxDropRate = 50;
        private bool _checkboxIsoSeed = true;
        private bool _checkboxIsoDate;
        private bool _checkboxIsoOptions;
        private bool _checkboxSpoilerFiles = true;
        private string _labelIsoExample = "randomizer[12345678].bin";

        // New Stat Totals mode backing fields
        private bool _checkboxRandomStatsByTotals;
        private int _randomStatVariance = FMLib.Utility.Static.RandomStatVariance;
        private decimal _maximumStatVariance = FMLib.Utility.Static.MaximumStatVariance;

        public string LabelPath
        {
            get => _labelPath;
            set
            {
                _labelPath = value;
                PropertyChanged(this, new PropertyChangedEventArgs("LabelPath"));
            }
        }

        public string TextboxSeed
        {
            get => _textboxSeed;
            set
            {
                _textboxSeed = value;
                PropertyChanged(this, new PropertyChangedEventArgs("TextboxSeed"));
            }
        }

        public bool CheckboxRandomAttributes
        {
            get => _checkboxRandomAttributes;
            set
            {
                _checkboxRandomAttributes = value;
                Static.RandomAttributes = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxRandomAttributes"));
                onIsoCheckbox();
            }
        }

        public bool CheckboxRandomTypes
        {
            get => _checkboxRandomTypes;
            set
            {
                _checkboxRandomTypes = value;
                Static.RandomTypes = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxRandomTypes"));
                onIsoCheckbox();
            }
        }

        public bool CheckboxRandomGuardianStars
        {
            get => _checkboxRandomGuardianStars;
            set
            {
                _checkboxRandomGuardianStars = value;
                Static.RandomGuardianStars = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxRandomGuardianStars"));
                onIsoCheckbox();
            }
        }

        public bool CheckboxGlitchGuardianStars
        {
            get => _checkboxGlitchGuardianStars;
            set
            {
                _checkboxGlitchGuardianStars = value;
                Static.GlitchGuardianStars = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxGlitchGuardianStars"));
                onIsoCheckbox();
            }
        }

        public bool CheckboxRandomCardDrops
        {
            get => _checkboxRandomCardDrops;
            set
            {
                _checkboxRandomCardDrops = value;
                Static.RandomCardDrops = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxRandomCardDrops"));

                // Enforce mutual exclusivity with French Vanilla Drops
                if (!_suppressMutualExclusion && value)
                {
                    try
                    {
                        _suppressMutualExclusion = true;
                        if (_checkboxRandomDropsFrenchVanilla)
                        {
                            _checkboxRandomDropsFrenchVanilla = false;
                            Static.RandomDropsFrenchVanilla = false;
                            PropertyChanged(this, new PropertyChangedEventArgs("CheckboxRandomDropsFrenchVanilla"));
                        }
                    }
                    finally { _suppressMutualExclusion = false; }
                }

                onIsoCheckbox();
            }
        }

        public bool CheckboxRandomDecks
        {
            get => _checkboxRandomDecks;
            set
            {
                _checkboxRandomDecks = value;
                Static.RandomDecks = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxRandomDecks"));

                // Enforce mutual exclusivity with French Vanilla Decks
                if (!_suppressMutualExclusion && value)
                {
                    try
                    {
                        _suppressMutualExclusion = true;
                        if (_checkboxRandomDecksFrenchVanilla)
                        {
                            _checkboxRandomDecksFrenchVanilla = false;
                            Static.RandomDecksFrenchVanilla = false;
                            PropertyChanged(this, new PropertyChangedEventArgs("CheckboxRandomDecksFrenchVanilla"));
                        }
                    }
                    finally { _suppressMutualExclusion = false; }
                }

                onIsoCheckbox();
            }
        }

        // New: French Vanilla Drops toggle
        public bool CheckboxRandomDropsFrenchVanilla
        {
            get => _checkboxRandomDropsFrenchVanilla;
            set
            {
                _checkboxRandomDropsFrenchVanilla = value;
                Static.RandomDropsFrenchVanilla = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxRandomDropsFrenchVanilla"));

                // Enforce mutual exclusivity with Card Drops
                if (!_suppressMutualExclusion && value)
                {
                    try
                    {
                        _suppressMutualExclusion = true;
                        if (_checkboxRandomCardDrops)
                        {
                            _checkboxRandomCardDrops = false;
                            Static.RandomCardDrops = false;
                            PropertyChanged(this, new PropertyChangedEventArgs("CheckboxRandomCardDrops"));
                        }
                    }
                    finally { _suppressMutualExclusion = false; }
                }

                onIsoCheckbox();
            }
        }

        // New: French Vanilla Decks toggle
        public bool CheckboxRandomDecksFrenchVanilla
        {
            get => _checkboxRandomDecksFrenchVanilla;
            set
            {
                _checkboxRandomDecksFrenchVanilla = value;
                Static.RandomDecksFrenchVanilla = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxRandomDecksFrenchVanilla"));

                // Enforce mutual exclusivity with Randomize Decks
                if (!_suppressMutualExclusion && value)
                {
                    try
                    {
                        _suppressMutualExclusion = true;
                        if (_checkboxRandomDecks)
                        {
                            _checkboxRandomDecks = false;
                            Static.RandomDecks = false;
                            PropertyChanged(this, new PropertyChangedEventArgs("CheckboxRandomDecks"));
                        }
                    }
                    finally { _suppressMutualExclusion = false; }
                }

                onIsoCheckbox();
            }
        }

        public bool CheckboxAttackDefenseRandomizing
        {
            get => _checkboxAttackDefenseRandomizing;
            set
            {
                _checkboxAttackDefenseRandomizing = value;
                Static.RandomAtkdef = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxAttackDefenseRandomizing"));

                // Enforce mutual exclusivity with Stats-by-Totals
                if (!_suppressMutualExclusion && value)
                {
                    try
                    {
                        _suppressMutualExclusion = true;
                        if (_checkboxRandomStatsByTotals)
                        {
                            _checkboxRandomStatsByTotals = false;
                            Static.RandomStatsByTotals = false;
                            PropertyChanged(this, new PropertyChangedEventArgs("CheckboxRandomStatsByTotals"));
                        }
                    }
                    finally { _suppressMutualExclusion = false; }
                }

                onIsoCheckbox();
            }
        }

        // New: Stats by Totals mode
        public bool CheckboxRandomStatsByTotals
        {
            get => _checkboxRandomStatsByTotals;
            set
            {
                _checkboxRandomStatsByTotals = value;
                Static.RandomStatsByTotals = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxRandomStatsByTotals"));

                // Enforce mutual exclusivity with ATK/DEF Scramble
                if (!_suppressMutualExclusion && value)
                {
                    try
                    {
                        _suppressMutualExclusion = true;
                        if (_checkboxAttackDefenseRandomizing)
                        {
                            _checkboxAttackDefenseRandomizing = false;
                            Static.RandomAtkdef = false;
                            PropertyChanged(this, new PropertyChangedEventArgs("CheckboxAttackDefenseRandomizing"));
                        }
                    }
                    finally { _suppressMutualExclusion = false; }
                }

                onIsoCheckbox();
            }
        }

        public int RandomStatVariance
        {
            get => _randomStatVariance;
            set
            {
                if (value < 0) value = 0;
                if (value > 100) value = 100;
                _randomStatVariance = value;
                Static.RandomStatVariance = value;
                PropertyChanged(this, new PropertyChangedEventArgs("RandomStatVariance"));
            }
        }

        public decimal MaximumStatVariance
        {
            get => _maximumStatVariance;
            set
            {
                if (value < 1.0m) value = 1.0m;
                if (value > 10.0m) value = 10.0m;
                _maximumStatVariance = value;
                Static.MaximumStatVariance = value;
                PropertyChanged(this, new PropertyChangedEventArgs("MaximumStatVariance"));
            }
        }

        public bool CheckboxGlitchCards
        {
            get => _checkboxGlitchCards;
            set
            {
                _checkboxGlitchCards = value;
                Static.GlitchFusions = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxGlitchCards"));
                onIsoCheckbox();
            }
        }

        public bool CheckboxRandomEquips
        {
            get => _checkboxRandomEquips;
            set
            {
                _checkboxRandomEquips = value;
                Static.RandomEquips = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxRandomEquips"));
                onIsoCheckbox();
            }
        }

        private bool _suppressMutualExclusion;

        public bool CheckboxRandomFusions
        {
            get => _checkboxRandomFusions;
            set
            {
                _checkboxRandomFusions = value;
                Static.RandomFusions = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxRandomFusions"));

                // Enforce mutual exclusivity with French Vanilla
                if (!_suppressMutualExclusion && value)
                {
                    try
                    {
                        _suppressMutualExclusion = true;
                        if (_checkboxRandomFusionsFrenchVanilla)
                        {
                            _checkboxRandomFusionsFrenchVanilla = false;
                            Static.RandomFusionsFrenchVanilla = false;
                            PropertyChanged(this, new PropertyChangedEventArgs("CheckboxRandomFusionsFrenchVanilla"));
                        }
                    }
                    finally { _suppressMutualExclusion = false; }
                }

                onIsoCheckbox();
            }
        }

        public bool CheckboxRandomFusionsFrenchVanilla
        {
            get => _checkboxRandomFusionsFrenchVanilla;
            set
            {
                _checkboxRandomFusionsFrenchVanilla = value;
                Static.RandomFusionsFrenchVanilla = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxRandomFusionsFrenchVanilla"));

                // Enforce mutual exclusivity with Random Fusions
                if (!_suppressMutualExclusion && value)
                {
                    try
                    {
                        _suppressMutualExclusion = true;
                        if (_checkboxRandomFusions)
                        {
                            _checkboxRandomFusions = false;
                            Static.RandomFusions = false;
                            PropertyChanged(this, new PropertyChangedEventArgs("CheckboxRandomFusions"));
                        }
                    }
                    finally { _suppressMutualExclusion = false; }
                }

                onIsoCheckbox();
            }
        }

        public bool CheckboxUseFvFusionMaterialTypes
        {
            get => _checkboxUseFvFusionMaterialTypes;
            set
            {
                _checkboxUseFvFusionMaterialTypes = value;
                Static.UseFvFusionMaterialTypes = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxUseFvFusionMaterialTypes"));
                onIsoCheckbox();
            }
        }

        public bool CheckboxRandomStarchips
        {
            get => _checkboxRandomStarchips;
            set
            {
                _checkboxRandomStarchips = value;
                Static.RandomStarchips = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxRandomStarchips"));
                onIsoCheckbox();
            }
        }

        public int TextboxMinAttack
        {
            get => _textboxMinAttack;
            set
            {
                _textboxMinAttack = value;
                PropertyChanged(this, new PropertyChangedEventArgs("TextboxMinAttack"));
            }
        }

        public int TextboxMaxAttack
        {
            get => _textboxMaxAttack;
            set
            {
                _textboxMaxAttack = value;
                PropertyChanged(this, new PropertyChangedEventArgs("TextboxMaxAttack"));
            }
        }

        public int TextboxMinDefense
        {
            get => _textboxMinDefense;
            set
            {
                _textboxMinDefense = value;
                PropertyChanged(this, new PropertyChangedEventArgs("TextboxMinDefense"));
            }
        }

        public int TextboxMaxDefense
        {
            get => _textboxMaxDefense;
            set
            {
                _textboxMaxDefense = value;
                PropertyChanged(this, new PropertyChangedEventArgs("TextboxMaxDefense"));
            }
        }

        public int TextboxMinCost
        {
            get => _textboxMinCost;
            set
            {
                _textboxMinCost = value;
                PropertyChanged(this, new PropertyChangedEventArgs("TextboxMinCost"));
            }
        }

        public int TextboxMaxCost
        {
            get => _textboxMaxCost;
            set
            {
                _textboxMaxCost = value;
                PropertyChanged(this, new PropertyChangedEventArgs("TextboxMaxCost"));
            }
        }

        public int TextboxMinDropRate
        {
            get => _textboxMinDropRate;
            set
            {
                _textboxMinDropRate = value;
                PropertyChanged(this, new PropertyChangedEventArgs("TextboxMinDropRate"));
            }
        }

        public int TextboxMaxDropRate
        {
            get => _textboxMaxDropRate;
            set
            {
                _textboxMaxDropRate = value;
                PropertyChanged(this, new PropertyChangedEventArgs("TextboxMaxDropRate"));
            }
        }

        public string VersionMeta
                {
                    get
                    {
                        var majorMinor = $"{Meta.MajorVersion}.{Meta.MinorVersion}";
                        if (Meta.PatchVersion == 0) return $"{majorMinor} {Meta.VersionInfo}".Trim();
                        return $"{majorMinor}.{Meta.PatchVersion} {Meta.VersionInfo}".Trim();
                    }
                }

        public int FusionThresholdPercent
        {
            get => _fusionThresholdPercent;
            set
            {
                if (value < 0) value = 0;
                if (value > 100) value = 100;
                _fusionThresholdPercent = value;
                Static.FusionThresholdPercent = value;
                PropertyChanged(this, new PropertyChangedEventArgs("FusionThresholdPercent"));
                onIsoCheckbox();
            }
        }

        public bool CheckboxIsoSeed
        {
            get => _checkboxIsoSeed;
            set
            {
                _checkboxIsoSeed = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxIsoSeed"));
                onIsoCheckbox();
            }
        }

        public bool CheckboxIsoDate
        {
            get => _checkboxIsoDate;
            set
            {
                _checkboxIsoDate = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxIsoDate"));
                onIsoCheckbox();
            }
        }

        public bool CheckboxIsoOptions
        {
            get => _checkboxIsoOptions;
            set
            {
                _checkboxIsoOptions = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxIsoOptions"));
                onIsoCheckbox();
            }
        }

        public bool CheckboxSpoilerFiles
        {
            get => _checkboxSpoilerFiles;
            set
            {
                _checkboxSpoilerFiles = value;
                Static.Spoiler = value;
                PropertyChanged(this, new PropertyChangedEventArgs("CheckboxSpoilerFiles"));
            }
        }

        public string LabelIsoExample
        {
            get => _labelIsoExample;
            set
            {
                _labelIsoExample = value;
                PropertyChanged(this, new PropertyChangedEventArgs("LabelIsoExample"));
            }
        }

        private void onIsoCheckbox()
        {
            if (!CheckboxIsoSeed && !CheckboxIsoOptions && !CheckboxIsoDate) CheckboxIsoSeed = true; 

            LabelIsoExample = "ironcard_randomizer";

            if (CheckboxIsoSeed) LabelIsoExample += $"[{_textboxSeed}]";
            if (CheckboxIsoOptions)
            {
                var options_str = "";
                if (Static.RandomAtkdef) options_str += "[ATKDEF]";
                if (Static.RandomStatsByTotals) options_str += "[STAT_TOTALS]";
                if (Static.RandomAttributes) options_str += "[Attributes]";
                if (Static.RandomCardDrops) options_str += "[Drops]";
                if (Static.RandomDecks) options_str += "[Decks]";
                if (Static.RandomEquips) options_str += "[Equips]";
                if (Static.RandomFusions) options_str += "[Fusions]";
                if (Static.RandomGuardianStars) options_str += "[Guardian_Stars]";
                if (Static.RandomTypes) options_str += "[Types]";
                if (Static.RandomStarchips) options_str += "[Starchips]";
                LabelIsoExample += options_str;
            }
            if (CheckboxIsoDate) LabelIsoExample += $"[{DateTime.Now.Year}-{DateTime.Now.Month}-{DateTime.Now.Day}]";

            Static.RandomizerFileName = LabelIsoExample;

            LabelIsoExample += ".bin";
        }

    }
}
