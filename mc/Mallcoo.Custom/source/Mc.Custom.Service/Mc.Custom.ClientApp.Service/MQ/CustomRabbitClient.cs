using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.MQ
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
                        Uri = System.Configuration.ConfigurationManager.AppSettings["RabbitMQ_Data"],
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
        /// 微众银行激活用户消息发布routeKey
        /// </summary>
        public const string WEBANKREGISTERPUBLISHROUTEKEY = "webank.register.notify";

        /// <summary>
        /// 券同步错误重试 - routeKey
        /// </summary>
        public const string CouponSyncErrorRetryRouteKey = "couponSync.ErrorRetry";


        /// <summary>
        /// park1903 储值卡 充值成功 - routeKey
        /// </summary>
        public const string DepositRechargeSuccessRouteKey = "deposit.recharge.notify";

        /// <summary>
        /// 宜家荟聚双会员绑定解绑事件
        /// </summary>
        public const string YJHJDoubleMember = "yjhj.doublemember.notify";

        /// <summary>
        /// park1903 储值卡 消费成功 - routeKey
        /// </summary>
        public const string DepositConsumptionSuccessRouteKey = "deposit.consumption.notify";

        /// <summary>
        /// park1903 储值卡 兑换成功 - routeKey
        /// </summary>
        public const string DepositExchangeSuccessRouteKey = "deposit.exchange.notify";

        /// <summary>
        /// 物品租借 订单完结 - routeKey
        /// </summary>
        public const string LeaseOrderSuccessRouteKey = "mbp.custom.LeaseOrderSuccessNotify";

    }
}
