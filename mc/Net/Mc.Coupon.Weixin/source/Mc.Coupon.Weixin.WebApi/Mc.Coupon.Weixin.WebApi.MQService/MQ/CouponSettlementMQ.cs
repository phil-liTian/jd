using Mc.Coupon.Weixin.WebApi.MQService.Client;
using Mc.Coupon.Weixin.WebApi.MQService.Model;
using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.WebApi.MQService.MQ
{
    public class CouponSettlementMQ
    {
        #region GetInstance

        private static Lazy<CouponSettlementMQ> _instance = new Lazy<CouponSettlementMQ>(() => new CouponSettlementMQ());

        public static CouponSettlementMQ GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private static string QUNEUE_NAME = "Settlement.BusinessUse";
        private static string ROUTE_KEY = "Settlement.RoteKey";
        private static string EXCHANGE = "Settlement.Notify";
        private static IRabbitClient _clinet = RabbitMQClient.GetClient;
        public bool Publish(CouponSettlementDetail detail)
        {
            return _clinet.Publish(detail, ROUTE_KEY, EXCHANGE);
        }

        public bool Send(CouponSettlementDetail detail)
        {
            return _clinet.Send(detail, QUNEUE_NAME);
        }
    }
}