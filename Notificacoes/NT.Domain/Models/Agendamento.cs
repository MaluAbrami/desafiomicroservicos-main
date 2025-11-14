using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace NT.Domain.Models
{
    public class Agendamento
    {
        public int Id {get;set;}
        public int PetId {get;set;}
        public TipoServico TipoServico {get;set;}
        public DateTime DataHora {get;set;}
        public string Observacoes {get;set;}
        public bool Automatico {get;set;}
        public string Status {get;set;}
        public Pet Pet {get;set;}
    }
}