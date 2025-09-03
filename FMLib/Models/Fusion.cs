using System.Runtime.Serialization;

namespace FMLib.Models
{
    /// <summary>
    /// Fusion Model Class
    /// </summary>
    [DataContract]
    public class Fusion
    {
        /// <summary>
        /// Default constructor for serializers
        /// </summary>
        public Fusion() { }

        /// <summary>
        /// Convenience constructor
        /// </summary>
        /// <param name="card1">First Card Material</param>
        /// <param name="card2">Second Card Material</param>
        /// <param name="result">Resulting Fusion</param>
        public Fusion(int card1, int card2, int result)
        {
            this.Cards1 = card1;
            this.Cards2 = card2;
            this.Result = result;
        }

        /// <summary>
        /// Fusion record identifier from JSON (fusionCardId)
        /// </summary>
        [DataMember(Name = "fusionCardId")] 
        public int FusionId { get; set; }

        /// <summary>
        /// First Card Material ID as Integer
        /// </summary>
        [DataMember(Name = "material1")]
        public int Cards1 { set; get; }

        /// <summary>
        /// Second Card Material ID as Integer
        /// </summary>
        [DataMember(Name = "material2")]
        public int Cards2 { set; get; }

        /// <summary>
        /// Resulting Fusion ID as Integer
        /// </summary>
        [DataMember(Name = "result")]
        public int Result { set; get; }

    }
}
