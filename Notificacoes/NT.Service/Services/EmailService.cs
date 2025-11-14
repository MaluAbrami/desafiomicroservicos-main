using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using NT.Domain.Models;
using NT.Service.Interfaces;

namespace NT.Service.Services
{
    public class EmailService : IEmailService
    {
        private const string emailSender = "maluteste0801@gmail.com";
        private const string nameSender = "Pet Service";
        private const string fromPassword = "iopo dmbz eixe ulbk";

        public void EnviarEmail(Agendamento agendamento)
        {
            try
            {
                var fromAdress = new MailAddress(emailSender, nameSender);
                var toAdress = new MailAddress(agendamento.Pet.EmailTutor, agendamento.Pet.Tutor);
                const string subject = "Agendamento Confirmado!";
                string body;

                if(agendamento.Automatico && agendamento.Status == "Pendente")
                {
                    body = @"
                    Olá {nomeTutor},

                    Temos uma ótima notícia! O(a) {nomePet} acaba de ser cadastrado(a) pela primeira vez no Pet Service! 🐾
                    E para celebrar, ele(a) acaba de ganhar {tipoServico} grátis! 🎉😍

                    Para confirmar seu agendamento e garantir esse presente especial, basta acessar nossos serviços, escolher a data e horário que mais se adequam para você e seu pet! 😊

                    Se precisar de ajuda ou tiver alguma dúvida, estamos aqui para apoiar você!

                    🗝️ Agendamento ID: {agendamentoId}
                    📕 Observações: {observacoes}

                    Estamos ansiosos para cuidar do seu pet com muito carinho! ❤️

                    Atenciosamente,  
                    🐾 Pet Service - Cuidando do seu pet com amor!";
                }
                else
                {
                    body = @"
                    Olá {nomeTutor},

                    Temos uma ótima notícia! O agendamento do(a) {nomePet} está confirmado! ✅🐾

                    🗝️ Agendamento ID: {agendamentoId}
                    📅⏰ Data e Horário: {dataAgendamento}
                    🛁 Serviço: {tipoServico}
                    📕 Observações: {observacoes}

                    Estamos ansiosos para cuidar do seu pet com muito carinho!❤️  
                    Se precisar remarcar ou tiver alguma dúvida, entre em contato conosco.☎️

                    📢 Fique atento a data e horário para não se atrasar no dia!

                    Atenciosamente,  
                    🐾 Pet Service - Cuidando do seu pet com amor!";
                }

                string emailBody = body.Replace("{nomeTutor}", agendamento.Pet.Tutor)
                       .Replace("{nomePet}", agendamento.Pet.Nome)
                       .Replace("{agendamentoId}", agendamento.Id.ToString())
                       .Replace("{dataAgendamento}", agendamento.DataHora.ToString())
                       .Replace("{tipoServico}", Enum.GetName(agendamento.TipoServico))
                       .Replace("{observacoes}", agendamento.Observacoes);

                var smtp = new SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    Credentials = new NetworkCredential(fromAdress.Address, fromPassword)
                };

                var message = new MailMessage(fromAdress, toAdress)
                {
                    Subject = subject,
                    Body = emailBody
                };

                smtp.Send(message);
                Console.WriteLine($"E-mail enviado com sucesso! Mensagem do email: {message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao enviar o e-mail: {ex.Message}");
            }
        }
    }
}