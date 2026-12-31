using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Message.RabbitMQ;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace Mc.Custom.MP.WebSite.Controllers.MQ
{
    /// <summary>
    /// 定制站点消息队列
    /// </summary>
    public class CustomRabbitClient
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
                        Uri = ConfigurationManager.AppSettings["RabbitMQ_Data"],
                        Name = "rabbit",
                        SerializerType = SerializerType.NewtonsoftJson
                    };
                    _mqclient = ClientFactory.Create(config);
                }
                return _mqclient;
            }
        }


        public const string AddMQEventEXCHANGE = "Custom.AddMQEvent.Notify";
        public const string AddMQEventRouteKey = "Custom.AddMQEvent";

        /// <summary>
        /// 定制站点路由
        /// </summary>
        public const string EXCHANGE = "custom";


        /// <summary>
        /// 物品租借
        /// </summary>
        public const string EXCHANGE_LEASE = "mbp.custom.direct";


        /// <summary>
        /// 物品租借 订单完结 - routeKey
        /// </summary>
        public const string LeaseOrderSuccessRouteKey = "mbp.custom.LeaseOrderSuccessNotify";

    }
}
