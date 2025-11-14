using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NT.Domain.Models;

namespace NT.Service.Interfaces
{
    public interface IEmailService
    {
        public void EnviarEmail(Agendamento agendamento);
    }
}