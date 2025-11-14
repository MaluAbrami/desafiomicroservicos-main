using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DesafioApi.Models;
using PetService.Models;

namespace DesafioApi.Interfaces
{
    public interface ITheApiCatService
    {
        public List<Raca> ListarEArmazenarRacasNoBanco();
        public Imagem BuscarImagemPorRaca(string racaId);
        public RacaGato ExibirRaca(string racaId);
    }
}