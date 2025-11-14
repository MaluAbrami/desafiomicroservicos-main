using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AG.Domain.Models
{
    public class Raca
    {
        [JsonPropertyName("id")]
        public int Id {get;set;}
        [JsonPropertyName("raca_Id")]
        public string Raca_Id {get;set;}
        [JsonPropertyName("especie")]
        public string Especie {get;set;}
        [JsonPropertyName("nome")]
        public string Nome {get;set;}
        [JsonPropertyName("expectativa_De_Vida")]
        public string Expectativa_De_Vida {get;set;}
        [JsonPropertyName("temperamento")]
        public string Temperamento {get;set;}
        [JsonPropertyName("origem")]
        public string Origem {get;set;}
    }
}