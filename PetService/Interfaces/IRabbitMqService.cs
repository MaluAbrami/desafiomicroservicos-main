using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PetService.Models;

namespace PetService.Interfaces
{
    public interface IRabbitMqService
    {
        void EnviarMensagemParaAgendamentos(Pet pet);
    }
}