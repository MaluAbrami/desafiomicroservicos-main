using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AG.Domain.Models;

namespace AG.Repository.Interfaces
{
    public interface IAgendamentosRepository
    {
        void AdicionarAgendamento(Agendamento agendamento);
        List<Agendamento> ListarAgendamentos();
        Agendamento BuscarPorId(int id);
        Agendamento AtualizarAgendamento(Agendamento agendamento);
        void DeletarAgendamento(Agendamento agendamento);
    }
}