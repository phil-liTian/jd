using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.Coupon.Weixin.Task.HostWeb.Core
{
    /// <summary>
    /// 项目配置
    /// </summary>
    public static class WebConfig
    {
        /// <summary>
        /// 系统ID
        /// </summary>
        public static readonly string SystemID = "tsp.couponwx.task";

        /// <summary>
        /// 系统名称
        /// </summary>
        public static readonly string SystemName = "微信券任务站点";

        /// <summary>
        /// Kafka
        /// </summary>
        public static readonly string TracingLogKafkaBroker = ConfigurationManager.AppSettings["TracingLogKafkaBroker"];

        /// <summary>
        /// 环境类型
        /// </summary>
        public static readonly string EnvironmentType = ConfigurationManager.AppSettings["EnvironmentType"];

        
        /// <summary>
        /// 业务消息队列
        /// </summary>
        public static string RabbitMq_Connection => ConfigurationManager.AppSettings[nameof(RabbitMq_Connection)];


        /// <summary>
        /// 清结算中心service
        /// </summary>
        public static string Service_Settlement => ConfigurationManager.AppSettings[nameof(Service_Settlement)];

        /// <summary>
        /// 微信券service
        /// </summary>
        public static string Service_CouponWX => ConfigurationManager.AppSettings[nameof(Service_CouponWX)];

    }
}