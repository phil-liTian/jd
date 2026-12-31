using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.Config
{
    /// <summary>
    /// service层配置信息
    /// </summary>
    internal static class ServiceConfig
    {
        #region 发券接口后续流程补全任务
        /// <summary>
        /// 发券接口后续流程补全任务Hangfire_AppID
        /// </summary>
        internal static string Hangfire_AppID_SendCouponFollowUpTask => ConfigurationManager.AppSettings[nameof(Hangfire_AppID_SendCouponFollowUpTask)];

        /// <summary>
        /// 发券接口后续流程补全任务Hangfire_Route
        /// </summary>
        internal static string Hangfire_Route_SendCouponFollowUpTask => ConfigurationManager.AppSettings[nameof(Hangfire_Route_SendCouponFollowUpTask)];
        #endregion

        #region 核销接口后续流程补全任务
        /// <summary>
        /// 核销接口后续流程补全任务Hangfire_AppID
        /// </summary>
        internal static string Hangfire_AppID_UseCouponFollowUpTask => ConfigurationManager.AppSettings[nameof(Hangfire_AppID_UseCouponFollowUpTask)];

        /// <summary>
        /// 核销接口后续流程补全任务Hangfire_Route
        /// </summary>
        internal static string Hangfire_Route_UseCouponFollowUpTask => ConfigurationManager.AppSettings[nameof(Hangfire_Route_UseCouponFollowUpTask)];
        #endregion

        #region 券状态变更通知任务
        /// <summary>
        /// 券状态变更通知任务Hangfire_AppID
        /// </summary>
        internal static string Hangfire_AppID_UseStateNotifyTask => ConfigurationManager.AppSettings[nameof(Hangfire_AppID_UseStateNotifyTask)];

        /// <summary>
        /// 券状态变更通知任务Hangfire_Route
        /// </summary>
        internal static string Hangfire_Route_UseStateNotifyTask => ConfigurationManager.AppSettings[nameof(Hangfire_Route_UseStateNotifyTask)];
        #endregion

        #region 消息队列
        /// <summary>
        /// 券核销消息队列RouteKey
        /// </summary>
        internal static string RabbitMq_Use_RouteKey => ConfigurationManager.AppSettings[nameof(RabbitMq_Use_RouteKey)];

        /// <summary>
        /// 券核销变更消息队列Exchange
        /// </summary>
        internal static string RabbitMq_Use_Exchange => ConfigurationManager.AppSettings[nameof(RabbitMq_Use_Exchange)];

        /// <summary>
        /// 券发放消息队列Exchange
        /// </summary>
        internal static string RabbitMq_Send_Exchange => ConfigurationManager.AppSettings[nameof(RabbitMq_Send_Exchange)];

        /// <summary>
        /// 券发放消息队列RouteKey
        /// </summary>
        internal static string RabbitMq_Send_RouteKey => ConfigurationManager.AppSettings[nameof(RabbitMq_Send_RouteKey)];

        /// <summary>
        /// 券过期消息队列RouteKey
        /// </summary>
        internal static string RabbitMq_Expire_RouteKey => ConfigurationManager.AppSettings[nameof(RabbitMq_Expire_RouteKey)];

        /// <summary>
        /// 券作废消息队列RouteKey
        /// </summary>
        internal static string RabbitMq_Invalid_RouteKey => ConfigurationManager.AppSettings[nameof(RabbitMq_Invalid_RouteKey)];

        /// <summary>
        /// 券撤销核销消息队列RouteKey
        /// </summary>
        internal static string RabbitMq_UseCancel_RouteKey => ConfigurationManager.AppSettings[nameof(RabbitMq_UseCancel_RouteKey)];

        /// <summary>
        /// 券转赠消息队列RouteKey
        /// </summary>
        internal static string RabbitMq_Donation_RouteKey = ConfigurationManager.AppSettings[nameof(RabbitMq_Donation_RouteKey)];
        #endregion

        #region 消息队列V2
        /// <summary>
        /// 券发放消息队列Exchange V2 用于topic template
        /// </summary>
        internal static string RabbitMq_Send_ExchangeV2 => ConfigurationManager.AppSettings[nameof(RabbitMq_Send_ExchangeV2)];

        /// <summary>
        /// 券发放消息队列RouteKey V2 用于topic template
        /// </summary>
        internal static string RabbitMq_Send_RouteKeyV2 => ConfigurationManager.AppSettings[nameof(RabbitMq_Send_RouteKeyV2)];

        /// <summary>
        /// 券核销变更消息队列Exchange V2 用于topic template
        /// </summary>
        internal static string RabbitMq_Use_ExchangeV2 => ConfigurationManager.AppSettings[nameof(RabbitMq_Use_ExchangeV2)];

        /// <summary>
        /// 券过期消息队列RouteKey V2 用于topic template
        /// </summary>
        internal static string RabbitMq_Expire_RouteKeyV2 => ConfigurationManager.AppSettings[nameof(RabbitMq_Expire_RouteKeyV2)];
        #endregion


        #region 后台发券
        /// <summary>
        /// 后台发券调用发券接口任务Hangfire_AppID
        /// </summary>
        internal static string Hangfire_AppID_MPSendRequestTask => ConfigurationManager.AppSettings[nameof(Hangfire_AppID_MPSendRequestTask)];
        /// <summary>
        /// 后台发券调用发券接口任务Hangfire_Route
        /// </summary>
        internal static string Hangfire_Route_MPSendRequestTask => ConfigurationManager.AppSettings[nameof(Hangfire_Route_MPSendRequestTask)];
        #endregion


        #region 定制配置

        #region 定制-发券通知-指定商场ID集合

        private static List<long> _customSendMQMallIDList;

        /// <summary>
        /// 定制-发券通知-指定商场ID集合
        /// </summary>
        public static List<long> CustomSendMQMallIDList
        {
            get
            {
                if (_customSendMQMallIDList == null)
                {
                    var value = System.Configuration.ConfigurationManager.AppSettings["Custom_Send_MQ_MallIDList"];
                    _customSendMQMallIDList = value.Split(",").Select(x => long.Parse(x)).ToList();
                }
                return _customSendMQMallIDList;
            }
        }

        #endregion

        #region 定制-发券通知-指定券类型枚举值集合

        private static List<long> _customSendMQTypeList;

        /// <summary>
        /// 定制-发券通知-指定券类型枚举值集合
        /// </summary>
        public static List<long> CustomSendMQTypeList
        {
            get
            {
                if (_customSendMQTypeList == null)
                {
                    var value = System.Configuration.ConfigurationManager.AppSettings["Custom_Send_MQ_TypeList"];
                    _customSendMQTypeList = value.Split(",").Select(x => long.Parse(x)).ToList(); ;
                }
                return _customSendMQTypeList;
            }
        }

        #endregion

        #region 定制 - 券发放状态变更体通知
        /// <summary>
        /// 券发放消息队列Exchange Custom 用于topic template
        /// </summary>
        internal static string Custom_RabbitMq_Send_Exchange => ConfigurationManager.AppSettings[nameof(Custom_RabbitMq_Send_Exchange)];

        /// <summary>
        /// 券发放消息队列RouteKey Custom 用于topic template
        /// </summary>
        internal static string Custom_RabbitMq_Send_RouteKey => ConfigurationManager.AppSettings[nameof(Custom_RabbitMq_Send_RouteKey)];
        #endregion

        #endregion
    }
}
