using System.Runtime.Serialization;

namespace FMLib.Models
{
    /// <summary>
    /// Duelist info model
    /// </summary>
    [DataContract]
    public class Duelist
    {
        /// <summary>
        /// Default ctor for serializers
        /// </summary>
        public Duelist() { }

        /// <summary>
        /// Convenience ctor used by SLUS reader
        /// </summary>
        /// <param name="name"></param>
        public Duelist(string name)
        {
            Name = name;
        }

        /// <summary>
        /// Duelist id from JSON (duelistId)
        /// </summary>
        [DataMember(Name = "duelistId")]
        public int Id { get; set; }

        /// <summary>
        /// Duelist display name
        /// </summary>
        [DataMember(Name = "duelist")]
        public string Name { get; set; }

        /// <summary>
        /// Hand size from JSON
        /// </summary>
        [DataMember(Name = "handSize")]
        public int HandSize { get; set; }

        /// <summary>
        /// Duelist deck (not provided by JSON; populated elsewhere)
        /// </summary>
        public int[] Deck { get; set; } = new int[722];

        /// <summary>
        /// Drop table (not provided by JSON; populated elsewhere)
        /// </summary>
        public Rank Drop { get; set; } = new Rank();
    }
}
