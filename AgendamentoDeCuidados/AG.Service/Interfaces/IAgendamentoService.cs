using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AG.Domain.DTO;
using AG.Domain.Models;

namespace AG.Service.Interfaces
{
    public interface IAgendamentoService
    {
        Task<Agendamento> AdicionarAgendamento(AgendamentoDTO agendamentoDTO);
        Task<List<Agendamento>> ListarAgendamentos();
        Task<Agendamento> BuscarPorId(int id);
        Task<Agendamento> AtualizarAgendamento(AgendamentoDTO agendamentoDTO, int id);
        public void DeletarAgendamento(int id);
    }
}