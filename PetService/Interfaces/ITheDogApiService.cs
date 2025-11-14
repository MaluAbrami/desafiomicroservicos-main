using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using DesafioApi.Models;
using PetService.Models;

namespace PetService.Interfaces
{
    public interface ITheDogApiService
    {
        public List<Raca> ListarEArmazenarRacasNoBanco();
        public Imagem BuscarImagemPorRaca(int racaId);
        public RacaCachorro ExibirRaca(string racaId);
    }
}