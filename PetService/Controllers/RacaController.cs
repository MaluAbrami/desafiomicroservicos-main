using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DesafioApi.Interfaces;
using DesafioApi.Models;
using DesafioApi.Services;
using Microsoft.AspNetCore.Mvc;
using PetService.Interfaces;
using PetService.Models;
using Swashbuckle.AspNetCore.Annotations;

namespace DesafioApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RacaController : Controller
    {
        private readonly ITheApiCatService _theApiCatService;
        private readonly ITheDogApiService _theDogApiService;
        private readonly IRacaService _racaService;

        public RacaController(ITheApiCatService theApiCatService, ITheDogApiService theDogApiService, IRacaService racaService)
        {
            _theApiCatService = theApiCatService;
            _theDogApiService = theDogApiService;
            _racaService = racaService;
        }

        [HttpPost("gatos")]
        [SwaggerOperation(
            Summary = "Adiciona todas as raças de gatos ao banco de dados",
            Description = "Recebe várias raças de gatos de uma API externa e as insere no seu banco de dados"
        )]
        public IActionResult AtualizarRacasGatosNoBanco()
        {
            try
            {
                _theApiCatService.ListarEArmazenarRacasNoBanco();
                return Ok("As raças de gatos no banco de dados foram atualizadas!");
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao atualizar raças de gatos no banco: {ex.Message}");
            }
        }

        [HttpPost("cachorros")]
        [SwaggerOperation(
            Summary = "Adiciona todas as raças de cachorros ao banco de dados",
            Description = "Recebe várias raças de cachorros de uma API externa e as insere no seu banco de dados"
        )]
        public IActionResult AtualizarRacasCachorrosNoBanco()
        {
            try
            {
                _theDogApiService.ListarEArmazenarRacasNoBanco();
                return Ok("As raças de cachorros no banco de dados foram atualizadas!");
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao atualizar raças de cachorros no banco: {ex.Message}");
            }
        }

        [HttpGet]
        [SwaggerOperation(
            Summary = "Lista todas as raças",
            Description = "Lista todas as raças de gatos e cachorros cadastradas no seu banco de dados"
        )]
        public IActionResult ListarRacas()
        {
            try
            {
                List<Raca> racas = _racaService.ListarRacasDisponiveis();
                return Ok(racas);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao tentar listar raças disponiveis no banco de dados {ex.Message}");
            }
        }

        [HttpGet("imagem/{nomeRaca}")]
        [SwaggerOperation(
            Summary = "Busca uma imagem aleatória de uma raça",
            Description = "Informe a raça que você deseja para receber uma imagem aleatória consumida da api externa"
        )]
        public IActionResult BuscarImagem(string nomeRaca)
        {
            try
            {
                Imagem img = new Imagem();
                Raca raca = _racaService.BuscarIdDaRaca(nomeRaca);

                if(raca.Especie.Equals("gato", StringComparison.OrdinalIgnoreCase))
                {
                    img = _theApiCatService.BuscarImagemPorRaca(raca.Raca_Id);
                }
                else
                {
                    img = _theDogApiService.BuscarImagemPorRaca(int.Parse(raca.Raca_Id));
                }
                return Ok(img);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao buscar imagem: {ex.Message}");
            }
        }

        [HttpGet("informaçõesExtras/{nomeRaca}")]
        [SwaggerOperation(
            Summary = "Busca uma raça específica na api externa",
            Description = "Informe a raça que você deseja para visualizar todas as informações disponíveis sobre a raça consumida da api externa"
        )]
        public IActionResult BuscarRacaNaApiExterna(string nomeRaca)
        {
            try
            {
                Raca raca = _racaService.BuscarIdDaRaca(nomeRaca);
                if(raca.Especie.Equals("gato", StringComparison.OrdinalIgnoreCase))
                {
                    RacaGato racaGato = _theApiCatService.ExibirRaca(raca.Raca_Id);
                    return Ok(racaGato);
                }
                else
                {
                    RacaCachorro racaCachorro = _theDogApiService.ExibirRaca(raca.Raca_Id);
                    return Ok(racaCachorro);
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao tentar exibir informações da raça retiradas da API externa {ex.Message}");
            }
        }
    }
}