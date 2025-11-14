using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AG.Domain.Models;
using AG.Repository.Database;
using AG.Repository.Interfaces;

namespace AG.Repository.Repository
{
    public class AgendamentosRepository : IAgendamentosRepository
    {
        public readonly ApplicationDbContext _database;

        public AgendamentosRepository(ApplicationDbContext database)
        {
            _database = database;
        }

        public void AdicionarAgendamento(Agendamento agendamento)
        {
            try
            {
                _database.Agendamentos.Add(agendamento);
                _database.SaveChanges();
                Console.WriteLine($"Agendamento com o PetId {agendamento.PetId} foi salvo com sucesso.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao salvar agendamento: {ex.Message}");
            }
        }

        public List<Agendamento> ListarAgendamentos()
        {
            return _database.Agendamentos.ToList();
        }

        public Agendamento BuscarPorId(int id)
        {
            return _database.Agendamentos.FirstOrDefault(a => a.Id == id);
        }

        public Agendamento AtualizarAgendamento(Agendamento agendamento)
        {
            _database.Agendamentos.Update(agendamento);
            _database.SaveChanges();
            return agendamento;
        }

        public void DeletarAgendamento(Agendamento agendamento)
        {
            _database.Agendamentos.Remove(agendamento);
            _database.SaveChanges();
        }
    }
}