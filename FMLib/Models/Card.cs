using System.Collections.Generic;
using System.Runtime.Serialization;

namespace FMLib.Models
{
    /// <summary>
    /// Model Class for a Card
    /// </summary>
    [DataContract]
    public class Card
    {
        /// <summary>
        /// Default ctor for serializers
        /// </summary>
        public Card() { }

        /// <summary>
        /// ID of the Card as Integer
        /// </summary>
        [DataMember(Name = "cardId")] 
        public int Id { get; set; }

        /// <summary>
        /// Name of the Card as String
        /// </summary>
        [DataMember(Name = "cardName")] 
        public string Name { get; set; }

        /// <summary>
        /// Description of the Card as String
        /// </summary>
        [DataMember(Name = "description")] 
        public string Description { get; set; }

        /// <summary>
        /// Attack Value of the Card as Integer
        /// </summary>
        [DataMember(Name = "attack")] 
        public int Attack { get; set; }

        /// <summary>
        /// Defense Value of the Card as Integer
        /// </summary>
        [DataMember(Name = "defense")] 
        public int Defense { get; set; }

        /// <summary>
        /// Attribute of the Card as Integer
        /// </summary>
        public int Attribute { get; set; }

        /// <summary>
        /// Level of the Card as Integer
        /// </summary>
        [DataMember(Name = "level")] 
        public int Level { get; set; }

        /// <summary>
        /// Type of the Card as Integer
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// Guardian Star 1 of the Card as Integer
        /// </summary>
        public int GuardianStar1 { get; set; }
        
        /// <summary>
        /// Guardian Star 2 of the Card as Integer
        /// </summary>
        public int GuardianStar2 { get; set; }
        
        /// <summary>
        /// Fusions of the Card as a List
        /// </summary>
        public List<Fusion> Fusions { get; set; } = new List<Fusion>();

        /// <summary>
        /// Equips of the Card as a List
        /// </summary>
        public List<int> Equips { get; set; } = new List<int>();

        /// <summary>
        /// Ritual of the Card as Ritual
        /// </summary>
        public Ritual Rituals { get; set; }

        /// <summary>
        /// Starchip information on the card Cost/Password
        /// </summary>
        public Starchips Starchip { get; set; }

        // The JSON provides string representations for these values. Capture them
        // and normalize in an OnDeserialized callback.
        [DataMember(Name = "attribute")]
        public string AttributeName { get; set; }

        [DataMember(Name = "type")]
        public string TypeName { get; set; }

        [DataMember(Name = "guardianStar1")]
        public string GuardianStar1Name { get; set; }

        [DataMember(Name = "guardianStar2")]
        public string GuardianStar2Name { get; set; }

        [DataMember(Name = "password")]
        public string PasswordString { get; set; }

        [DataMember(Name = "starchipCost")]
        public int StarchipCost { get; set; }

        [OnDeserialized]
        private void OnDeserialized(StreamingContext ctx)
        {
            // Populate nested Starchip info
            int parsedPassword;
            int.TryParse(PasswordString, out parsedPassword);
            Starchip = new Starchips
            {
                Cost = StarchipCost,
                Password = parsedPassword,
                PasswordStr = PasswordString
            };
            // Note: Mapping of Attribute/Type/GuardianStars string values to the
            // numeric codes used by the game is intentionally deferred. Existing
            // code paths fill these numeric fields from game data; JSON here is
            // primarily for metadata and tooling.
        }
    }
}