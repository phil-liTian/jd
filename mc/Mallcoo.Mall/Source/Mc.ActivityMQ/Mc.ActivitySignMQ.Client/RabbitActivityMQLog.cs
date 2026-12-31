using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.ActivitySignMQ.Client
{
    internal class RabbitActivityMQLog : ILog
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
