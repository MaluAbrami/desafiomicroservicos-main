using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DesafioApi.Interfaces;
using DesafioApi.Models;
using PetService.Models;

namespace DesafioApi.Services
{
    public class RacaService : IRacaService
    {
        private readonly IRacaRepository _repository;

        public RacaService(IRacaRepository repository)
        {
            _repository = repository;
        }

        public List<Raca> ListarRacasDisponiveis()
        {
            List<Raca> racas = _repository.ListarRacas();

            if(racas.Count == 0)
                throw new Exception("Ainda não há raças cadastradas no banco de dados. Atualize suas raças e tente novamente.");

            return racas;
        }

        public Raca BuscarIdDaRaca(string nomeRaca)
        {
            Raca raca = _repository.VerificarSeRacaExistePorNome(nomeRaca);
            if(raca == null)
                throw new Exception("Raça não existe");

            return raca;
        }

        public Raca BuscarRacaPorId(string racaId)
        {
            return _repository.VerificarSeRacaExistePorId(racaId);
        }
    }
}