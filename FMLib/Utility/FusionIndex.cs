using System;
using System.Collections.Generic;
using FMLib.Models;

namespace FMLib.Utility
{
    /// <summary>
    /// Provides access to fusion data and prebuilt dictionaries.
    /// </summary>
    public static class FusionIndex
    {
        /// <summary>
        /// All fusion records loaded from the JSON file.
        /// </summary>
        public static List<Fusion> All { get; private set; } = new List<Fusion>();

        /// <summary>
        /// Map: fusionId -> result card id
        /// </summary>
        public static Dictionary<int, int> FusionToResult { get; private set; } = new Dictionary<int, int>();

        /// <summary>
        /// Map: fusionId -> other fusion card id (material2)
        /// </summary>
        public static Dictionary<int, int> FusionToOther { get; private set; } = new Dictionary<int, int>();

        /// <summary>
        /// Loads fusion data from fusions.json and builds the maps.
        /// If filePath is null, attempts to locate the file in common locations.
        /// </summary>
        public static void Load(string filePath = null)
        {
            // Resolve path if not provided
            if (string.IsNullOrWhiteSpace(filePath))
            {
                var baseDir = AppDomain.CurrentDomain.BaseDirectory;
                var candidates = new[]
                {
                    System.IO.Path.Combine(baseDir, "Data", "fusions.json"),
                    System.IO.Path.Combine(baseDir, "FMLib", "Data", "fusions.json"),
                    System.IO.Path.Combine(Environment.CurrentDirectory, "FMLib", "Data", "fusions.json"),
                    System.IO.Path.Combine(Environment.CurrentDirectory, "Data", "fusions.json"),
                };

                foreach (var c in candidates)
                {
                    if (System.IO.File.Exists(c))
                    {
                        filePath = c;
                        break;
                    }
                }

                if (string.IsNullOrWhiteSpace(filePath))
                {
                    throw new System.IO.FileNotFoundException("Could not locate fusions.json. Tried common locations.");
                }
            }

            // Deserialize
            using (var fs = System.IO.File.OpenRead(filePath))
            {
                var serializer = new System.Runtime.Serialization.Json.DataContractJsonSerializer(typeof(List<Fusion>));
                All = (List<Fusion>)serializer.ReadObject(fs);
            }

            // Build dictionaries
            var f2r = new Dictionary<int, int>(All.Count);
            var f2o = new Dictionary<int, int>(All.Count);

            foreach (var f in All)
            {
                // Using fusionCardId as key, map to result and to the other material card id
                f2r[f.FusionId] = f.Result;
                f2o[f.FusionId] = f.Cards2; // "other" as material2 per requirement
            }

            FusionToResult = f2r;
            FusionToOther = f2o;
        }
    }
}
