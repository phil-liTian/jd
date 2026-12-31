using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Service.Config
{
    /// <summary>
    /// service层配置信息
    /// </summary>
    internal static class ServiceConfig
    {
        #region RabbitMQ配置
        /// <summary>
        /// 连接地址
        /// </summary>
        internal static readonly string RabbitMq_Uri = ConfigurationManager.AppSettings[nameof(RabbitMq_Uri)];

        /// <summary>
        /// 订单推送exchange
        /// </summary>
        internal static readonly string RabbitMq_OrderPush_Exchange = ConfigurationManager.AppSettings[nameof(RabbitMq_OrderPush_Exchange)];

        /// <summary>
        /// 订单推送RouteKey
        /// </summary>
        internal static readonly string RabbitMq_OrderPush_RouteKey = ConfigurationManager.AppSettings[nameof(RabbitMq_OrderPush_RouteKey)];
        #endregion
    }
}
