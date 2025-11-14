using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DesafioApi.Data;
using DesafioApi.Interfaces;
using DesafioApi.Models;
using PetService.Models;

namespace DesafioApi.Repository
{
    public class RacaRepository : IRacaRepository
    {
        private readonly ApplicationDbContext _database;

        public RacaRepository(ApplicationDbContext database)
        {
            _database = database;
        }

        public Raca BuscarRacaPorId(int id)
        {
            return _database.Racas.FirstOrDefault(r => r.Id == id);
        }

        public Raca VerificarSeRacaExistePorId(string id)
        {
            Raca raca = _database.Racas.FirstOrDefault(r => r.Raca_Id == id);
            return raca;
        }

        public Raca VerificarSeRacaExistePorNome(string raca)
        {
            return _database.Racas.FirstOrDefault(r => r.Nome == raca);
        }

        public void AdicionarRaca(Raca raca)
        {
            _database.Racas.Add(raca);
            _database.SaveChanges();
        }

        public List<Raca> ListarRacas()
        {
            return _database.Racas.ToList();
        }
    }
}