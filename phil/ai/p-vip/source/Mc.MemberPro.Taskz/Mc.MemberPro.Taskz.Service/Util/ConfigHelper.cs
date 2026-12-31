using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Service
{
    public class ConfigHelper
    {
        #region 固定配置

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static readonly int EnvironmentType = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(EnvironmentType)]);

        #endregion

        #region 动态配置

        /// <summary>
        /// 用户中心接口服务
        /// </summary>
        public static string Service_User { get { return ConfigurationManager.AppSettings[nameof(Service_User)]; } }

        /// <summary>
        /// 付费会员接口服务
        /// </summary>
        public static string Service_VIP { get { return ConfigurationManager.AppSettings[nameof(Service_VIP)]; } }

        /// <summary>
        /// 唯一码服务
        /// </summary>
        public static string Service_UCode { get { return ConfigurationManager.AppSettings[nameof(Service_UCode)]; } }

        /// <summary>
        /// 券中心服务
        /// </summary>
        public static string Service_Coupon => ConfigurationManager.AppSettings[nameof(Service_Coupon)];

        /// <summary>
        /// 支付中心服务
        /// </summary>
        public static string Service_PayCenter => ConfigurationManager.AppSettings[nameof(Service_PayCenter)];

        /// <summary>
        /// 优惠核心服务
        /// </summary>
        public static string Park_Discount { get { return ConfigurationManager.AppSettings[nameof(Park_Discount)]; } }

        /// <summary>
        /// 消息中心接口服务
        /// </summary>
        public static string Service_MessageCenter { get { return ConfigurationManager.AppSettings[nameof(Service_MessageCenter)]; } }

        /// <summary>
        /// 消息中心2.0接口服务
        /// </summary>
        public static string Service_MessageCenter2 { get { return ConfigurationManager.AppSettings[nameof(Service_MessageCenter2)]; } }


        /// <summary>
        /// 订单自动过期任务执行间隔（单位：秒）
        /// </summary>
        public static int OrderExpireInterval { get { return int.Parse(ConfigurationManager.AppSettings[nameof(OrderExpireInterval)]); } }

        /// <summary>
        /// 付费会员自动过期任务执行时间
        /// </summary>
        public static string MemberPlusExpireTimes { get { return ConfigurationManager.AppSettings[nameof(MemberPlusExpireTimes)]; } }

        /// <summary>
        /// 付费会员状态变更推送任务执行间隔（单位：秒）
        /// </summary>
        public static int MemberPlus_ChangeStatus_Push_Time { get { return int.Parse(ConfigurationManager.AppSettings[nameof(MemberPlus_ChangeStatus_Push_Time)]); } }

        /// <summary>
        /// 付费会员过期前推送消息通知任务执行间隔（单位：秒）
        /// </summary>
        public static int MemberPlus_BeAboutToExpire_Time { get { return int.Parse(ConfigurationManager.AppSettings[nameof(MemberPlus_BeAboutToExpire_Time)]); } }

        /// <summary>
        /// 付费会员消息通知任务执行间隔（单位：秒）
        /// </summary>
        public static int MemberPlus_PushMessage_Time { get { return int.Parse(ConfigurationManager.AppSettings[nameof(MemberPlus_PushMessage_Time)]); } }

        /// <summary>
        /// RabbitMQ消息队列地址
        /// </summary>
        public static string RabbitMq_Connection_String { get { return ConfigurationManager.AppSettings[nameof(RabbitMq_Connection_String)]; } }

        /// <summary>
        /// RabbitMQ通知消息队列 Exchange
        /// </summary>
        public static string RabbitMq_MemberPro_Exchange { get { return ConfigurationManager.AppSettings[nameof(RabbitMq_MemberPro_Exchange)]; } }

        /// <summary>
        /// 付费会员状态变更推送任务消息队列 RouteKey
        /// </summary>
        public static string RabbitMq_MemberPlus_ChangeStatus_RouteKey { get { return ConfigurationManager.AppSettings[nameof(RabbitMq_MemberPlus_ChangeStatus_RouteKey)]; } }


        #region 权益发放记录上传配置
        /// <summary>
        /// 权益发放记录上传任务执行间隔（单位：秒）
        /// </summary>
        public static int Privilege_UpLoadData_Time { get { return int.Parse(ConfigurationManager.AppSettings[nameof(Privilege_UpLoadData_Time)]); } }
        /// <summary>
        /// 权益发放记录上传 - 消息队列Exchange
        /// </summary>
        public static string Privilege_UpLoadData_MQ_Exchange { get { return ConfigurationManager.AppSettings[nameof(Privilege_UpLoadData_MQ_Exchange)]; } }
        /// <summary>
        /// 权益发放记录上传 - 消息队列RouteKey
        /// </summary>
        public static string Privilege_UpLoadData_MQ_RouteKey { get { return ConfigurationManager.AppSettings[nameof(Privilege_UpLoadData_MQ_RouteKey)]; } }
        /// <summary>
        /// 权益发放记录上传 - 消息队列Queue
        /// </summary>
        public static string Privilege_UpLoadData_MQ_Queue { get { return ConfigurationManager.AppSettings[nameof(Privilege_UpLoadData_MQ_Queue)]; } }

        /// <summary>
        /// 权益发放记录上传 - 退款 - 消息队列Queue
        /// </summary>
        public static string Privilege_Refund_UpLoadData_MQ_Queue => ConfigurationManager.AppSettings[nameof(Privilege_Refund_UpLoadData_MQ_Queue)];
        #endregion

        #endregion
    }
}
