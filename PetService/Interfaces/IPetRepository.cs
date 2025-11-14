using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DesafioApi.Models;
using PetService.Models;

namespace DesafioApi.Interfaces
{
    public interface IPetRepository
    {
        public Pet BuscarPorNome(string petNome);
        public void AdicionarPet(Pet pet);
        public List<Pet> ListarPets();
        public Pet BuscarPorId(int id);
        public Pet AtualizarPet(Pet pet);
        public void DeletarPet(Pet pet);
    }
}