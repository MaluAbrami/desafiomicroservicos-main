using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RabbitMQ.Client;

namespace AG.Service.Interfaces
{
    public interface IRabbitMqConnection
    {
        public IModel GetChannel();
    }
}