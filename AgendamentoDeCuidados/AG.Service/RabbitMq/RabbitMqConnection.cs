using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AG.Service.Interfaces;
using RabbitMQ.Client;

namespace AG.Service.RabbitMq
{
    public class RabbitMqConnection : IRabbitMqConnection
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;

        public RabbitMqConnection()
        {
            var factory = new ConnectionFactory() { HostName = "rabbitmq", UserName = "guest", Password = "guest" };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();
            
            _channel.QueueDeclare(
                queue: "pet_created",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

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