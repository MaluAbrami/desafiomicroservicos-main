using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DesafioApi.Models;
using PetService.DTO;
using PetService.Models;

namespace DesafioApi.Interfaces
{
    public interface IPetsService
    {
        public Pet AdicionarPet(PetDTO petDTO);
        public List<Pet> ListarTodosOsPets();
        public List<Pet> ListarPetsPorRaca(string nomeRaca);
        public List<Pet> ListarPetsPorEspecie(string especie);
        public Pet BuscarPorId(int id);
        public Pet AtualizarPet(PetDTO petDTO, int id);
        Task<Pet> DeletarPet(int id);
    }
}