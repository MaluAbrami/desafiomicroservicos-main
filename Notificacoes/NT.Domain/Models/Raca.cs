using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NT.Domain.Models
{
    public class Raca
    {
        public int Id {get;set;}
        public string Raca_Id {get;set;}
        public string Especie {get;set;}
        public string Nome {get;set;}
        public string Expectativa_De_Vida {get;set;}
        public string Temperamento {get;set;}
        public string Origem {get;set;}
    }
}