using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.AllClientService.RMQ
{
    internal class TuanRabbitMQLog : ILog
    {
        void ILog.LogDebug(string info, object dataObj)
        {
            Console.WriteLine(info);
        }

        void ILog.LogError(string errorMessage, Exception ex, object dataObj)
        {
            Console.WriteLine(errorMessage);
            Console.WriteLine(ex);
        }
    }
}
