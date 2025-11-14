using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using DesafioApi.Interfaces;
using DesafioApi.Models;
using Newtonsoft.Json;
using PetService.Interfaces;
using PetService.Models;

namespace PetService.Services
{
    public class TheDogApiService : ITheDogApiService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://api.thedogapi.com/v1/";
        private const string ApiKey = "live_KGHTD3yP7JrU4qTKq8yspNUEMD2QA5TcEgoH6iltOfVfufh1pR9KySOC2xqz4NYG";
        private readonly IRacaRepository _repository;

        public TheDogApiService(HttpClient httpClient, IRacaRepository repository)
        {
            _httpClient = httpClient;
            httpClient.DefaultRequestHeaders.Add("x-api-key", ApiKey);
            _repository = repository;
        }

        public List<Raca> ListarEArmazenarRacasNoBanco()
        {
            HttpResponseMessage response = _httpClient.GetAsync($"{BaseUrl}breeds").Result;

            if (response.IsSuccessStatusCode)
            {
                var jsonString = response.Content.ReadAsStringAsync().Result;
                List<RacaCachorro> racas = JsonConvert.DeserializeObject<List<RacaCachorro>>(jsonString);

                List<Raca> listaRetorno = new List<Raca>();
                foreach (RacaCachorro r in racas)
                {
                    Raca racaExiste = _repository.VerificarSeRacaExistePorId(r.id.ToString());
                    if (racaExiste == null)
                    {
                        Raca novaRaca = new Raca()
                        {
                            Raca_Id = r.id.ToString(),
                            Especie = "cachorro",
                            Nome = r.name,
                            Expectativa_De_Vida = r.life_span,
                            Temperamento = r.temperament,
                            Origem = r.origin
                        };
                        _repository.AdicionarRaca(novaRaca);
                        listaRetorno.Add(novaRaca);
                    }
                }

                if (listaRetorno.Count == 0)
                    throw new Exception("As raças já estão atualizadas no banco de dados");

                return listaRetorno;
            }
            else
            {
                throw new Exception("Não foi possível acessar a API Externa");
            }
        }

        public Imagem BuscarImagemPorRaca(int racaId)
        {
            HttpResponseMessage response = _httpClient.GetAsync($"{BaseUrl}images/search?breed_ids={racaId}").Result;

            if (response.IsSuccessStatusCode)
            {
                var jsonString = response.Content.ReadAsStringAsync().Result;
                List<Imagem> img = JsonConvert.DeserializeObject<List<Imagem>>(jsonString);

                foreach (var imagem in img)
                {
                    Console.WriteLine($"ID: {imagem.id}, URL: {imagem.url}, Width: {imagem.width}, Height: {imagem.height}");
                }

                return img[0];
            }
            else
            {
                throw new Exception("Não foi possível acessar a API Externa");
            }
        }

        public RacaCachorro ExibirRaca(string racaId)
        {
            HttpResponseMessage response = _httpClient.GetAsync($"{BaseUrl}breeds/{racaId}").Result;

            if(response.IsSuccessStatusCode)
            {
                var jsonString = response.Content.ReadAsStringAsync().Result;
                RacaCachorro raca = JsonConvert.DeserializeObject<RacaCachorro>(jsonString);
                
                return raca;
            }
            else
            {
                throw new Exception("Não foi possível acessar a API Externa");
            }
        }
    }
}