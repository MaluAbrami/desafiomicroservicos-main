using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AG.Domain.DTO
{
    public class AgendamentoDTO
    {
        public int PetId {get;set;}
        public string TipoServico {get;set;}
        public DateTime DataHora {get;set;}
        public string Observacoes {get;set;}
    }
}