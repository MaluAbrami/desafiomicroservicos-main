using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DesafioApi.Data;
using DesafioApi.Interfaces;
using DesafioApi.Models;
using Microsoft.EntityFrameworkCore;
using PetService.Models;

namespace DesafioApi.Repository
{
    public class PetRepository : IPetRepository
    {
        private readonly ApplicationDbContext _database;

        public PetRepository(ApplicationDbContext database)
        {
            _database = database;
        }

        public Pet BuscarPorNome(string petNome)
        {
            return _database.Pets.FirstOrDefault(p => p.Nome.Equals(petNome, StringComparison.OrdinalIgnoreCase));
        }

        public void AdicionarPet(Pet pet)
        {
            _database.Pets.Add(pet);
            _database.SaveChanges();
        }

        public List<Pet> ListarPets()
        {
            return _database.Pets.ToList();
        }

        public Pet BuscarPorId(int id)
        {
            return _database.Pets.FirstOrDefault(g => g.Id == id);
        }

        public Pet AtualizarPet(Pet pet)
        {
            _database.Pets.Update(pet);
            _database.SaveChanges();
            return pet;
        }

        public void DeletarPet(Pet pet)
        {
            _database.Pets.Remove(pet);
            _database.SaveChanges();
        }
    }
}