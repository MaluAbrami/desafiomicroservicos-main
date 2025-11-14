using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AG.Domain.Models;
using AG.Repository.Interfaces;
using Newtonsoft.Json;
using AG.Service.Interfaces;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AG.Service.Services
{
    public class AgendamentoMensageriaService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IRabbitMqConnection _rabbitMqConnection;
        private readonly IModel _channel;
        private readonly ILogger<AgendamentoMensageriaService> _logger;

        public AgendamentoMensageriaService(IServiceProvider serviceProvider, IRabbitMqConnection rabbitMqConnection, ILogger<AgendamentoMensageriaService> logger)
        {
            _serviceProvider = serviceProvider;
            _rabbitMqConnection = rabbitMqConnection;
            _channel = _rabbitMqConnection.GetChannel(); 
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var consumer = new EventingBasicConsumer(_channel);

            _channel.QueueDeclare(queue: "pet_created", durable: true, exclusive: false, autoDelete: false, arguments: null);
            string queueName = "pet_created";
            
            bool queueExists = false;
            while (!queueExists && !stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _channel.QueueDeclare(queue: "pet_created", durable: true, exclusive: false, autoDelete: false, arguments: null);
                    queueExists = true;  
                    _logger.LogInformation("Fila '{queueName}' criada com sucesso.");
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Erro ao tentar criar a fila: {ex.Message}. Tentando novamente em 5 segundos.");
                    await Task.Delay(5000, stoppingToken); 
                }
            }

            while(!stoppingToken.IsCancellationRequested)
            {
                consumer.Received += (model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);

                    var pet = JsonConvert.DeserializeObject<Pet>(message);
                    Console.WriteLine("Mensagem recebida");

                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var agendamentoRepository = scope.ServiceProvider.GetRequiredService<IAgendamentosRepository>();
                        Agendamento agendamento = new Agendamento
                        {
                            PetId = pet.Id,
                            Automatico = true,
                            Status = "Pendente",
                            Pet = pet
                        };

                        if (pet.Especie.Equals("cachorro", StringComparison.OrdinalIgnoreCase))
                        {
                            if (pet.Idade <= 1)
                            {
                                agendamento.TipoServico = TipoServico.Vacina;
                            }
                            else if (pet.Idade <= 8)
                            {
                                agendamento.TipoServico = TipoServico.Banho;
                            }
                            else
                            {
                                agendamento.TipoServico = TipoServico.ConsultaVeterinaria;
                            }
                        }
                        else
                        {
                            if (pet.Idade <= 6)
                            {
                                agendamento.TipoServico = TipoServico.Vacina;
                            }
                            else
                            {
                                agendamento.TipoServico = TipoServico.ConsultaVeterinaria;
                            }
                        }

                        agendamento.Observacoes = $"Primeiro registro do pet {pet.Nome}! Ganhou {Enum.GetName(agendamento.TipoServico)} grátis!";
                        Console.WriteLine($"Salvando no banco de dados agendamento do pet de id {agendamento.PetId}");
                        agendamentoRepository.AdicionarAgendamento(agendamento);

                        EnviarMensagemParaNotificacao(agendamento);
                    }
                };

                _channel.BasicConsume(queue: "pet_created", autoAck: true, consumer: consumer);

                _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);
            }
        }

        public void EnviarMensagemParaNotificacao(Agendamento agendamento)
        {
            if (_channel == null)
            {
                throw new InvalidOperationException("Canal de comunicação não estabilizado");
            }

            string message = System.Text.Json.JsonSerializer.Serialize(agendamento);
            var body = Encoding.UTF8.GetBytes(message);

            _channel.BasicPublish(
                exchange: "",
                routingKey: "appointment_created",
                basicProperties: null,
                body: body
            );

            Console.WriteLine($"Mensagem enviada: {message}");
        }
    }
}