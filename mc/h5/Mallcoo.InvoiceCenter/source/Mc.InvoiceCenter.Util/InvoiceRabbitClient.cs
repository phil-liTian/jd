using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.Util
{
    public class InvoiceRabbitClient
    {

        private static IRabbitClient _mqclient;

        /// <summary>
        /// 客户端
        /// </summary>
        public static IRabbitClient MQClient
        {
            get
            {
                if (_mqclient == null)
                {
                    var config = new ClientConfiguration
                    {
                        Uri = System.Configuration.ConfigurationManager.AppSettings["RabbitMQ_Data"],
                        Name = "Invoicerabbit",
                        SerializerType = SerializerType.NewtonsoftJson
                    };
                    _mqclient = ClientFactory.Create(config,new Log());
                }
                return _mqclient;
            }
        }
    }
    public class Log : ILog
    {
        public void LogDebug(string info, object dataObj)
        {
            //Mc.Util.Loger.GetInstance.LogInfo(info);
        }

        public void LogError(string errorMessage, Exception ex, object dataObj)
        {
            //Mc.Util.Loger.GetInstance.LogError(ex,dataObj);
        }
    }
}
