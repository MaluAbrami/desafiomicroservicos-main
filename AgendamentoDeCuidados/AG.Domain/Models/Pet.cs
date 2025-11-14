using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AG.Domain.Models
{
    public class Pet
    {
        [JsonPropertyName("id")]
        public int Id {get;set;}
        [JsonPropertyName("racaId")]
        public int RacaId {get;set;}
        [JsonPropertyName("nome")]
        public string Nome {get;set;}
        [JsonPropertyName("especie")]
        public string Especie {get;set;}
        [JsonPropertyName("tutor")]
        public string Tutor {get;set;}
        [JsonPropertyName("emailTutor")]
        public string EmailTutor {get;set;}
        [JsonPropertyName("racaNome")]
        public string RacaNome {get;set;}
        [JsonPropertyName("idade")]
        public decimal Idade {get;set;}
        [JsonPropertyName("peso")]
        public decimal Peso {get;set;}
        [JsonPropertyName("cor")]
        public string Cor {get;set;}
        [JsonPropertyName("descricao")]
        public string Descricao {get;set;}
        [JsonPropertyName("imageUrl")]
        public string ImageUrl {get;set;}
        [JsonPropertyName("raca")]
        public Raca Raca {get;set;}

        public Pet() {}
    }
}