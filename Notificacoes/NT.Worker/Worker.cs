using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NT.Domain.Models;
using NT.Service.Interfaces;
using Org.BouncyCastle.Asn1.Cms;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace NT.Worker
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly IRabbitMqConnection _rabbitMqConnection;

        public Worker(ILogger<Worker> logger, IServiceProvider serviceProvider, IRabbitMqConnection rabbitMqConnection)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _rabbitMqConnection = rabbitMqConnection;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var channel = _rabbitMqConnection.GetChannel();
            
            var consumer = new EventingBasicConsumer(channel);

            while (!stoppingToken.IsCancellationRequested)
            {
                consumer.Received += (model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);

                    var agendamento = JsonConvert.DeserializeObject<Agendamento>(message);
                    Console.WriteLine($"Mensagem recebida! Agendamento de ID {agendamento.Id}");

                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
                        emailService.EnviarEmail(agendamento);
                    }

                    Console.WriteLine($"Email do agendamento de id {agendamento.Id} foi encaminhado com sucesso!");
                };

                channel.BasicConsume(queue: "appointment_created", autoAck: true, consumer: consumer);

                _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);
            }
        }
    }
}
