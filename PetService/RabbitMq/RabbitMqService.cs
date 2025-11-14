using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using PetService.Interfaces;
using PetService.Models;
using RabbitMQ.Client;

namespace PetService.RabbitMq
{
    public class RabbitMqService : IRabbitMqService
    {
        private readonly IConnection _connection;

        public RabbitMqService()
        {
            var factory = new ConnectionFactory()
            {
                HostName = "rabbitmq",
                Port = 5672,
                UserName = "guest",
                Password = "guest"
            };

            _connection = factory.CreateConnection();
        }

        public void EnviarMensagemParaAgendamentos(Pet pet)
        {
            if(_connection == null)
            {
                throw new InvalidOperationException("Conexão não estabilizada");
            }

            using (var channel = _connection.CreateModel())
            {
                channel.QueueDeclare
                (
                    queue: "pet_created",
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null
                );

                string message = JsonSerializer.Serialize(pet);
                var body = Encoding.UTF8.GetBytes(message);

                channel.BasicPublish(exchange: "",
                                    routingKey: "pet_created",
                                    basicProperties: null,
                                    body: body);

                Console.WriteLine($"Mensagem enviada: {message}");
            }
        }
    }
}