using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Net.Http.Headers;

namespace PetService.Models
{
    public class Pet
    {
        public int Id {get;set;}
        public int RacaId {get;set;}
        public string Nome {get;set;}
        public string Especie {get;set;}
        public string Tutor {get;set;}
        public string EmailTutor {get;set;}
        public string RacaNome {get;set;}
        public decimal Idade {get;set;}
        public decimal Peso {get;set;}
        public string Cor {get;set;}
        public string Descricao {get;set;}
        public string ImageUrl {get;set;}
        public virtual Raca Raca {get;set;}
    }
}