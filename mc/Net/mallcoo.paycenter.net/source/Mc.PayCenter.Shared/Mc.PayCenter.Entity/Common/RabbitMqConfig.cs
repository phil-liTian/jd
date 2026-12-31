using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Common
{
    public class RabbitMqConfig
    {
        public string RabbitMqExchange { get; set; }

        public string RoutingKey { get; set; }

        public string QueueName { get; set; }
    }
}
