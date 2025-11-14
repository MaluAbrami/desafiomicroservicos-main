using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RabbitMQ.Client;

namespace NT.Service.Interfaces
{
    public interface IRabbitMqConnection
    {
        public IModel GetChannel();
    }
}