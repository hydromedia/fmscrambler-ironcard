using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using FMLib.Models;

namespace FMLib.Utility
{
    /// <summary>
    /// Centralized service for loading and saving data serialized in JSON (cards, duelists, fusions).
    /// </summary>
    public class DataSerializationService
    {
        // DTO to safely deserialize cardinfo.json where numeric fields may be null
        [DataContract]
        private class CardJsonDto
        {
            [DataMember(Name = "cardId")] public int cardId { get; set; }
            [DataMember(Name = "cardName")] public string cardName { get; set; }
            [DataMember(Name = "description")] public string description { get; set; }
            [DataMember(Name = "guardianStar1")] public string guardianStar1 { get; set; }
            [DataMember(Name = "guardianStar2")] public string guardianStar2 { get; set; }
            [DataMember(Name = "level")] public int? level { get; set; }
            [DataMember(Name = "type")] public string type { get; set; }
            [DataMember(Name = "attack")] public int? attack { get; set; }
            [DataMember(Name = "defense")] public int? defense { get; set; }
            [DataMember(Name = "attribute")] public string attribute { get; set; }
            [DataMember(Name = "password")] public string password { get; set; }
            [DataMember(Name = "starchipCost")] public int? starchipCost { get; set; }
        }

        /// <summary>
        /// Resolves a data file path by probing common locations relative to the app base directory and current directory.
        /// </summary>
        public string ResolveDataPath(string fileName)
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var candidates = new[]
            {
                System.IO.Path.Combine(baseDir, "Data", fileName),
                System.IO.Path.Combine(baseDir, "FMLib", "Data", fileName),
                System.IO.Path.Combine(Environment.CurrentDirectory, "FMLib", "Data", fileName),
                System.IO.Path.Combine(Environment.CurrentDirectory, "Data", fileName),
            };
            foreach (var c in candidates)
            {
                if (File.Exists(c)) return c;
            }
            throw new FileNotFoundException($"Could not locate {fileName}. Tried common locations.");
        }

        /// <summary>
        /// Loads cards from cardinfo.json using a tolerant DTO and maps to runtime Card objects.
        /// </summary>
        public List<Card> LoadCards(string path = null)
        {
            var cardsPath = path ?? ResolveDataPath("cardinfo.json");
            using (var fs = File.OpenRead(cardsPath))
            {
                var serializer = new DataContractJsonSerializer(typeof(List<CardJsonDto>));
                var dtoList = (List<CardJsonDto>)serializer.ReadObject(fs);
                var mapped = new List<Card>(dtoList.Count);
                foreach (var d in dtoList)
                {
                    var card = new Card
                    {
                        Id = d.cardId,
                        Name = d.cardName,
                        Description = d.description,
                        Attack = d.attack ?? 0,
                        Defense = d.defense ?? 0,
                        // These numeric fields are filled from SLUS later
                        Attribute = 0,
                        Type = 0,
                        GuardianStar1 = 0,
                        GuardianStar2 = 0,
                        // Preserve textual fields for reference
                        AttributeName = d.attribute,
                        TypeName = d.type,
                        GuardianStar1Name = d.guardianStar1,
                        GuardianStar2Name = d.guardianStar2,
                        PasswordString = d.password,
                        Starchip = new Starchips()
                    };
                    int parsedPassword; int.TryParse(d.password, out parsedPassword);
                    card.Starchip.Cost = d.starchipCost ?? 0;
                    card.Starchip.Password = parsedPassword;
                    card.Starchip.PasswordStr = d.password ?? string.Empty;
                    // Level retained as metadata; runtime level comes from SLUS
                    card.Level = d.level ?? 0;
                    mapped.Add(card);
                }
                return mapped;
            }
        }

        /// <summary>
        /// Loads duelists from duelistinfo.json.
        /// </summary>
        public List<Duelist> LoadDuelists(string path = null)
        {
            var duelistsPath = path ?? ResolveDataPath("duelistinfo.json");
            using (var fs = File.OpenRead(duelistsPath))
            {
                var serializer = new DataContractJsonSerializer(typeof(List<Duelist>));
                return (List<Duelist>)serializer.ReadObject(fs);
            }
        }

        /// <summary>
        /// Loads fusions via FusionIndex and returns the list.
        /// </summary>
        public List<Fusion> LoadFusions(string path = null)
        {
            FusionIndex.Load(path);
            return new List<Fusion>(FusionIndex.All);
        }
    }
}
