using Mc.Content.ClientApp.MQService.Client;
using Mc.Content.ClientApp.Service.ContractModel;
using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Content.ClientApp.MQService.MQ
{
    public class SalesDataMQ
    {
        #region GetInstance

        private static Lazy<SalesDataMQ> _instance = new Lazy<SalesDataMQ>(() => new SalesDataMQ());

        public static SalesDataMQ GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private static string QUNEUE_NAME = "Content.SalesData";
        private static string ROUTE_KEY = "Content.SalesData.RoteKey";
        private static string EXCHANGE = "Content.SalesData.Notify";
        private static IRabbitClient _clinet = RabbitMQClient.GetClient;
        public bool Publish(List<SalesDataModel> detail)
        {
            return _clinet.Publish(detail, ROUTE_KEY, EXCHANGE);
        }
    }
}
