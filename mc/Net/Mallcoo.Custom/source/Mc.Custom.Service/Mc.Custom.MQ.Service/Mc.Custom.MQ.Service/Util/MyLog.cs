using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Util
{
    public class MyLog : ILog
    {
        public void LogDebug(string info, object dataObj)
        {
            //Mc.Util.Loger.GetInstance.LogInfo(info);
        }

        public void LogError(string errorMessage, Exception ex, object dataObj)
        {
            Mc.Util.Loger.GetInstance.LogError(ex, dataObj);
        }
    }
}
