using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DesafioApi.Interfaces;
using DesafioApi.Models;
using DesafioApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.Internal;
using PetService.DTO;
using PetService.Interfaces;
using PetService.Models;
using Swashbuckle.AspNetCore.Annotations;

namespace DesafioApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PetController : Controller
    {
        private readonly IPetsService _service;
        private readonly IRabbitMqService _rabbitService;

        public PetController(IPetsService service, IRabbitMqService rabbitMqService)
        {
            _service = service;
            _rabbitService = rabbitMqService;
        }

        [HttpPost]
        [SwaggerOperation(
            Summary = "Cadastra um novo pet",
            Description = "Preencha todas as informações necessárias para realizar o cadastro de um novo pet no banco de dados"
        )]
        public IActionResult Adicionar(PetDTO petDTO)
        {
            try
            {
                Pet pet = _service.AdicionarPet(petDTO);
                
                _rabbitService.EnviarMensagemParaAgendamentos(pet);

                return Created("Pet adicionado com sucesso", pet);
            }
            catch (Exception ex)
            {
                return BadRequest(new{mensagem = "Erro ao adicionar o pet.", ex.Message});
            }
        }

        [HttpGet("listAll")]
        [SwaggerOperation(
            Summary = "Lista todos os pets cadastrados",
            Description = "Lista todos os pets cadastrados no banco de dados, independete da diferença de espécie e raça"
        )]
        public IActionResult Listar()
        {
            try
            {
                List<Pet> pets = _service.ListarTodosOsPets();
                if(pets.Count == 0)
                    return Ok("Nenhum pet cadastrado");

                return Ok(pets);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao listar pets cadastrados: {ex.Message}");
            }
        }

        [HttpGet("porEspecie/{especie}")]
        [SwaggerOperation(
            Summary = "Lista todos os pets cadastrados de uma espécie específica",
            Description = "Informe a espécie que deseja para listar todos os pets dessa espécie que estão cadastrados no banco de dados"
        )]
        public IActionResult ListarPorEspecie(string especie)
        {
            try
            {
                List<Pet> pets = _service.ListarPetsPorEspecie(especie);
                if(pets.Count == 0)
                    return Ok("Não há pets cadastrados dessa espécie");

                return Ok(new {mensagem = $"Pets cadastrados da espécie {especie}", pets});
            }
            catch(Exception ex)
            {
                return BadRequest($"Erro ao listar pets cadastrados por especie: {ex.Message}");
            }
        }

        [HttpGet("porRaca/{nomeRaca}")]
        [SwaggerOperation(
            Summary = "Lista todos os pets cadastrados de uma raça específica",
            Description = "Informe a raça que deseja para listar todos os pets dessa raça que estão cadastrados no banco de dados"
        )]
        public IActionResult ListarPorRaca(string nomeRaca)
        {
            try
            {
                List<Pet> pets = _service.ListarPetsPorRaca(nomeRaca);
                if(pets.Count == 0)
                    return Ok("Não há pets cadastrados dessa raça");
                
                return Ok(new {mensagem = $"Pets cadastrados da raça {nomeRaca}", pets});
            }   
            catch (Exception ex)
            {
                return BadRequest($"Erro ao listar pets cadastrados por raça: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        [SwaggerOperation(
            Summary = "Busca pet específico",
            Description = "Informe o ID do pet que você deseja visualizar as informações no banco de dados"
        )]
        public IActionResult Buscar(int id)
        {
            try
            {
                Pet pet = _service.BuscarPorId(id);

                return Ok(new {mensagem = "Pet encontrado com sucesso", pet});
            }
            catch(KeyNotFoundException e)
            {
                return NotFound(e.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao tentar buscar pet: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        [SwaggerOperation(
            Summary = "Atualiza informações de um pet",
            Description = "Informe o ID do pet que você deseja atualizar, também preencha todas as informações do pet para realizar a atualização desse pet no banco de dados"
        )]
        public IActionResult Atualizar([FromBody]PetDTO petDTO, int id)
        {
            try
            {
                Pet pet = _service.AtualizarPet(petDTO, id);

                return Ok(new {mensagem = "Pet encontrado com sucesso", pet});
            }
            catch (KeyNotFoundException e)
            {
                return NotFound(e.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao atualizar o pet: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(
            Summary = "Deleta um pet específico",
            Description = "Informe o ID do pet que você deseja deletar do banco de dados."
        )]
        public async Task<IActionResult> Deletar(int id)
        {
            try
            {
                Pet pet = await _service.DeletarPet(id);

                return NoContent();
            }
            catch (KeyNotFoundException e)
            {
                return NotFound(e.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao deletar pet: {ex.Message}");
            }
        }
    }
}