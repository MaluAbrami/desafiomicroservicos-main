using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NT.Service.Interfaces;
using RabbitMQ.Client;

namespace NT.Service.RabbitMq
{
    public class RabbitMqConnection : IRabbitMqConnection
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;

        public RabbitMqConnection()
        {
            var factory = new ConnectionFactory() { HostName = "rabbitmq" };

            _connection = factory.CreateConnection();

            _channel = _connection.CreateModel();

            _channel.QueueDeclare(
                queue: "appointment_created",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );
        }

        public IModel GetChannel() => _channel;
    }
}