using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DesafioApi.Models;
using PetService.Models;

namespace DesafioApi.Interfaces
{
    public interface IRacaService
    {
        public List<Raca> ListarRacasDisponiveis();
        public Raca BuscarIdDaRaca(string nomeRaca);
        public Raca BuscarRacaPorId(string racaId);
    }
}