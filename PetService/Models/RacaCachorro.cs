using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using DesafioApi.Models;

namespace PetService.Models
{
    public class RacaCachorro
    {
        [JsonIgnore]
        public Weight weight {get;set;}
        [JsonIgnore]
        public Height height {get;set;}
        public int id {get;set;}
        public string name {get;set;}
        public string bred_for {get;set;}
        public string breed_group {get;set;}
        public string life_span {get;set;}
        public string temperament {get;set;}
        public string origin {get;set;}
        public string reference_image_id {get;set;}
    }
}