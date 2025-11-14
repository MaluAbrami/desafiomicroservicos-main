using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using DesafioApi.Interfaces;
using DesafioApi.Models;
using DesafioApi.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Extensions;
using Newtonsoft.Json.Linq;
using PetService.DTO;
using PetService.Interfaces;
using PetService.Models;

namespace PetService.Services
{
    public class PetsService : IPetsService
    {
        private readonly IPetRepository _petRepository;
        private readonly IRacaRepository _racaRepository;
        private readonly ITheApiCatService _theCatApiService;
        private readonly ITheDogApiService _theDogApiService;
        private readonly HttpClient _httpClient;

        public PetsService(IPetRepository petRepository, IRacaRepository racaRepository, ITheApiCatService theCatApiService, ITheDogApiService theDogApiService, HttpClient httpClient)
        {
            _petRepository = petRepository;
            _racaRepository = racaRepository;
            _theCatApiService = theCatApiService;
            _theDogApiService = theDogApiService;
            _httpClient = httpClient;
        }

        public Pet AdicionarPet(PetDTO petDTO)
        {
            if
            (
                string.IsNullOrEmpty(petDTO.Nome) || string.IsNullOrEmpty(petDTO.Especie) || 
                string.IsNullOrEmpty(petDTO.Tutor) || string.IsNullOrEmpty(petDTO.EmailTutor) ||
                string.IsNullOrEmpty(petDTO.Raca) || string.IsNullOrEmpty(petDTO.Cor) || string.IsNullOrEmpty(petDTO.Descricao)
            )
            {
                throw new ArgumentException("Todos os campos são obrigatórios");
            }
            if(petDTO.Idade < 0)
            {
                throw new ArgumentException("A idade não pode ser menor que 0");
            }
            if(petDTO.Peso <= 0)
            {
                throw new ArgumentException("O peso não pode ser menor ou igual que 0");
            }
            if(!petDTO.Especie.Equals("gato", StringComparison.OrdinalIgnoreCase) && !petDTO.Especie.Equals("cachorro", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Espécie inválida! A espécie precisa ser gato ou cachorro");
            }
            if (_racaRepository.ListarRacas().Count == 0)
            {
                throw new Exception("Não há nenhuma raça no seu banco de dados. Atualize seu banco de dados no endpoint de POST /api/Raca/gatos");
            }

            Pet petExiste = _petRepository.BuscarPorNome(petDTO.Nome);
            if(petExiste != null)
            {
                if(petExiste.Especie.Equals(petDTO.Especie, StringComparison.OrdinalIgnoreCase) && petExiste.Tutor.Equals(petDTO.Tutor, StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException($"Seu pet {petExiste.Nome} da espécie {petExiste.Especie}, já está cadastrado no sistema");
                }
            }

            try
            {
                Raca racaExiste = _racaRepository.VerificarSeRacaExistePorNome(petDTO.Raca);
                if (racaExiste == null)
                    throw new ArgumentException("Essa raça não existe no banco de dados");
                if(!racaExiste.Especie.Equals(petDTO.Especie, StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Essa raça não pertence a espécie informada");

                Pet pet = new Pet()
                {
                    Nome = petDTO.Nome,
                    Tutor = petDTO.Tutor,
                    EmailTutor = petDTO.EmailTutor,
                    Especie = petDTO.Especie,
                    RacaNome = petDTO.Raca,
                    Idade = petDTO.Idade,
                    Peso = petDTO.Peso,
                    Cor = petDTO.Cor,
                    Descricao = petDTO.Descricao,
                    Raca = racaExiste
                };

                if(pet.Especie.Equals("gato", StringComparison.OrdinalIgnoreCase))
                {
                    Imagem img = _theCatApiService.BuscarImagemPorRaca(racaExiste.Raca_Id);
                    pet.ImageUrl = img.url;
                }
                else
                {
                    Imagem img = _theDogApiService.BuscarImagemPorRaca(int.Parse(racaExiste.Raca_Id));
                    pet.ImageUrl = img.url;
                }

                _petRepository.AdicionarPet(pet);

                return pet;
            }
            catch(Exception ex)
            {
                throw new Exception($"Não foi possível adicionar um novo pet. Erro: {ex}");
            }
        }

        public List<Pet> ListarTodosOsPets()
        {
            List<Pet> pets = _petRepository.ListarPets();

            foreach(Pet p in pets)
            {
                Raca raca = _racaRepository.BuscarRacaPorId(p.RacaId);
                p.Raca = raca;
            }
                
            return pets;
        }

        public List<Pet> ListarPetsPorRaca(string nomeRaca)
        {
            List<Pet> pets = new List<Pet>();
            List<Pet> petsDaRaca = new List<Pet>();

            Raca raca = _racaRepository.VerificarSeRacaExistePorNome(nomeRaca);
            if(raca != null)
            {
                pets = _petRepository.ListarPets();
                foreach(Pet p in pets)
                {
                    if(p.RacaNome.Equals(nomeRaca))
                    {
                        p.Raca = raca;
                        petsDaRaca.Add(p);
                    }
                }
                return petsDaRaca;
            }
            else
            {
                throw new ArgumentException("Raça informada não existe");
            } 
        }

        public List<Pet> ListarPetsPorEspecie(string especie)
        {
            List<Pet> pets = _petRepository.ListarPets();
            List<Pet> petsDaEspecie = new List<Pet>();

            if(especie.Equals("gato", StringComparison.OrdinalIgnoreCase) || especie.Equals("cachorro", StringComparison.OrdinalIgnoreCase))
            {
                foreach(Pet p in pets)
                {
                    if(p.Especie.Equals(especie, StringComparison.OrdinalIgnoreCase))
                    {
                        Raca raca = _racaRepository.BuscarRacaPorId(p.RacaId);
                        p.Raca = raca;
                        petsDaEspecie.Add(p);
                    }
                }

                return petsDaEspecie;
            }
            else
            {
                throw new ArgumentException("Especie informada é inválida");
            }
        }

        public Pet BuscarPorId(int id)
        {
            if(id <= 0)
            {
                throw new ArgumentException("Formado do ID inválido");
            }
            Pet pet = _petRepository.BuscarPorId(id);
            
            if(pet == null)
            {
                throw new KeyNotFoundException($"Não há nenhum pet cadastrado com esse ID: {id}");
            }

            Raca raca = _racaRepository.BuscarRacaPorId(pet.RacaId);
            pet.Raca = raca;

            return pet;
        }

        public Pet AtualizarPet(PetDTO petDTO, int id)
        {
            if(id <= 0)
            {
                throw new ArgumentException("Formado do ID inválido");
            }

            Pet pet = _petRepository.BuscarPorId(id);
            if(pet == null)
                throw new KeyNotFoundException($"Não há nenhum pet cadastrado com esse ID: {id}");
            
            if
            (
                string.IsNullOrEmpty(petDTO.Nome) || string.IsNullOrEmpty(petDTO.Especie) || 
                string.IsNullOrEmpty(petDTO.Tutor) || string.IsNullOrEmpty(petDTO.EmailTutor) ||
                string.IsNullOrEmpty(petDTO.Raca) || string.IsNullOrEmpty(petDTO.Cor) || string.IsNullOrEmpty(petDTO.Descricao)
            )
            {
                throw new ArgumentException("Todos os campos são obrigatórios");
            }
            if(petDTO.Idade <= 0)
            {
                throw new ArgumentException("A idade não pode ser menor ou igual que 0");
            }
            if(petDTO.Peso <= 0)
            {
                throw new ArgumentException("O peso não pode ser menor ou igual que 0");
            }

            try
            {
                if(pet.Raca.Nome != petDTO.Raca)
                {
                    Raca racaExiste = _racaRepository.VerificarSeRacaExistePorNome(petDTO.Raca);
                    if (racaExiste == null)
                        throw new ArgumentException("Essa raça não existe no banco de dados");
                    if(racaExiste.Especie != petDTO.Especie)
                        throw new ArgumentException("Essa raça não pertence a espécie informada");
                    
                    pet.Raca = racaExiste;
                }
                else
                {
                    Raca raca = _racaRepository.BuscarRacaPorId(pet.RacaId);
                    pet.Raca = raca;
                }
                
                pet.Nome = petDTO.Nome;
                pet.Tutor = petDTO.Tutor;
                pet.Especie = petDTO.Especie;
                pet.EmailTutor = petDTO.EmailTutor;
                pet.RacaNome = petDTO.Raca;
                pet.Idade = petDTO.Idade;
                pet.Peso = petDTO.Peso;
                pet.Cor = petDTO.Cor;
                pet.Descricao = petDTO.Descricao;

                _petRepository.AtualizarPet(pet);
                return pet;
            }
            catch(Exception ex)
            {
                throw new Exception($"Não foi possível atualizar um novo pet. Erro: {ex}");
            }
        }

        public async Task<Pet> DeletarPet(int id)
        {
            Pet pet = _petRepository.BuscarPorId(id);
            if (pet == null)
                throw new KeyNotFoundException($"Não há nenhum pet cadastrado com o ID: {id}");

            HttpResponseMessage response = await _httpClient.GetAsync("http://agendamento_api_container:5225/api/Agendamento");

            if(response.IsSuccessStatusCode)
            {
                var jsonString = response.Content.ReadAsStringAsync().Result;
                
                if(jsonString != "Não há nenhum agendamento cadastrado")
                {
                    using JsonDocument doc = JsonDocument.Parse(jsonString);

                    var petIds = doc.RootElement.EnumerateArray()
                                .Where(element => element.TryGetProperty("petId", out _))
                                .Select(element => element.GetProperty("petId").GetInt32())
                                .ToList();        

                    foreach(int petId in petIds)
                    {
                        if(petId == id)
                        {
                            throw new Exception("Não é possível deletar esse pet, pois ele está associado a um ou mais agendamentos");
                        }
                    }
                }

                Raca raca = _racaRepository.BuscarRacaPorId(pet.RacaId);
                pet.Raca = raca;

                _petRepository.DeletarPet(pet);
                return pet;
            }
            else
            {
                throw new Exception("Não foi possível acessar a api de agendamento de cuidados");
            }
        }
    }
}