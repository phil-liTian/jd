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
    public class CouponConsumeMQ
    {
        #region GetInstance

        private static Lazy<CouponConsumeMQ> _instance = new Lazy<CouponConsumeMQ>(() => new CouponConsumeMQ());

        public static CouponConsumeMQ GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private static string ROUTE_KEY = "CouponCenter.UseStatus";
        private static string EXCHANGE = "CouponCenter.Notify.UseStatus";
        private static IRabbitClient _clinet = RabbitMQClient.GetClient;
        public bool Publish(UploadCouponUseModel couponuse)
        {
            return _clinet.Publish(couponuse, ROUTE_KEY, EXCHANGE);
        }
    }
}