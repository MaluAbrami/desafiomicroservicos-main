using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AG.Domain.DTO;
using AG.Domain.Models;
using AG.Service.Interfaces;
using AG.Service.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Swashbuckle.AspNetCore.Annotations;

namespace AG.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgendamentoController : ControllerBase
    {
        private readonly IAgendamentoService _service;
        private readonly IServiceProvider _serviceProvider;

        public AgendamentoController(IAgendamentoService service, IServiceProvider serviceProvider)
        {
            _service = service;
            _serviceProvider = serviceProvider;
        }

        [HttpPost]
        [SwaggerOperation(
            Summary = "Adiciona um novo agendamento",
            Description = "Preencha os campos para adicionar um novo agendamento no banco de dados"
        )]
        public async Task<IActionResult> AdicionarAgendamento([FromBody]AgendamentoDTO agendamentoDTO)
        {
            try
            {
                Agendamento agendamento = await _service.AdicionarAgendamento(agendamentoDTO);
                return Created("Agendamento criado com sucesso", agendamento);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao tentar adicionar agendamento: {ex.Message}");
            }
        }

        [HttpGet]
        [SwaggerOperation(
            Summary = "Lista todos os agendamentos",
            Description = "Lista todos os agendamentos cadastrados no banco de dados"
        )]
        public async Task<IActionResult> ListarAgendamentos()
        {
            try
            {
                List<Agendamento> agendamentos = await _service.ListarAgendamentos();

                if(agendamentos.Count == 0)
                {
                    return Ok("Não há nenhum agendamento cadastrado");
                }

                return Ok(agendamentos);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao tentar listar agendamentos cadastrados: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        [SwaggerOperation(
            Summary = "Busca um agendamento específico",
            Description = "Informe o ID do agendamento que deseja visualizar as informações que estão no banco de dados"
        )]
        public async Task<IActionResult> BuscarPorId(int id)
        {
            try
            {
                Agendamento agendamento = await _service.BuscarPorId(id);

                return Ok(agendamento);
            }
            catch (KeyNotFoundException e)
            {
                return NotFound(e.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao tentar buscar um agendamento: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        [SwaggerOperation(
            Summary = "Atualiza um agendamento específico",
            Description = "Informe o ID do agendamento que deseja atualizar e preencha os campos para atualizar o agendamento no banco de dados"
        )]
        public async Task<IActionResult> AtualizarAgendamento([FromBody]AgendamentoDTO agendamentoDTO, int id)
        {
            try
            {
                Agendamento agendamento = await _service.AtualizarAgendamento(agendamentoDTO, id);

                using (var scope = _serviceProvider.CreateScope())
                {
                    var agendamentoMensageria = scope.ServiceProvider.GetRequiredService<AgendamentoMensageriaService>();
                    agendamentoMensageria.EnviarMensagemParaNotificacao(agendamento);
                }

                return Ok(agendamento);
            }
            catch (KeyNotFoundException e)
            {
                return NotFound(e.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao tentar atualizar o agendamento: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(
            Summary = "Deleta um agendamento específico",
            Description = "Informe o ID do agendamento que deseja deletar do banco de dados"
        )]
        public IActionResult DeletarAgendamento(int id)
        {
            try
            {
                _service.DeletarAgendamento(id);

                return NoContent();
            }
            catch (KeyNotFoundException e)
            {
                return NotFound(e.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao tentar deletar o agendameto: {ex.Message}");
            }
        }
    }
}