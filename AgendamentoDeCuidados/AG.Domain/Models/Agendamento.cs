using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;

namespace AG.Domain.Models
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
        [NotMapped] //Não será armazenado no banco de dados
        public Pet Pet {get;set;}
    }
}