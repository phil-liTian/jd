using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.MQ.Service.Util
{
    public static class Config
    {
        public const string SystemID = "Custom_MQ";
        public const string SystemName = "定制站点消息订阅服务";
        /// <summary>
        /// 配置环境
        /// </summary>
        public static string EnvironmentType
        {
            get
            {
                return ConfigurationManager.AppSettings["EnvironmentType"];
            }
        }
        public static string OA_AppstoreID
        {
            get
            {
                return ConfigurationManager.AppSettings["OA_AppstoreID"]??"";
            }
        }

        public static string PMS_InviteProdCode
        {
            get
            {
                return ConfigurationManager.AppSettings["PMS_InviteProdCode"] ?? "";
            }
        }

        /// <summary>
        /// 邀新API
        /// </summary>
        public readonly static string Invite_API = ConfigurationManager.AppSettings["Invite_API"];

        /// <summary>
        /// CustomAPI
        /// </summary>
        public readonly static string CustomConfigService = ConfigurationManager.AppSettings["CustomConfigService"];

        /// <summary>
        /// AppStoreService
        /// </summary>
        public readonly static string AppStoreService = ConfigurationManager.AppSettings["AppStoreService"];

        /// <summary>
        /// AppStoreService
        /// </summary>
        public readonly static string PMSService = ConfigurationManager.AppSettings["PMS_Service"];

        /// <summary>
        /// 消息订阅服务器2 会员任务，会员邀请，付费会员
        /// </summary>
        public readonly static string MQ_User_ConnectionString = ConfigurationManager.ConnectionStrings["MQ_User_ConnectionString"].ConnectionString;


        #region 各任务商场ID配置

        ///// <summary>
        ///// wxevent.user_view_card.{mallid}
        ///// 微信查看会员卡事件推送-商城ID数组
        ///// </summary>
        //public readonly static long[] WXEventUserViewCardMallIDs = MallExConfig.GetMallIDsByJobName("WXEventUserViewCardMallIDs");

        ///// <summary>
        ///// wxevent.user_authorize_invoice.{mallid}.invoice
        ///// 会员任务完成事件推送-商场ID数组
        ///// </summary>
        //public readonly static long[] MemberQuestMallIDs = MallExConfig.GetMallIDsByJobName("MemberQuestMallIDs");

        ///// <summary>
        ///// 会员邀请注册-商场ID数组
        ///// </summary>
        //public readonly static long[] MallcardMemberInvitedMallIDs = MallExConfig.GetMallIDsByJobName("MallcardMemberInvitedMallIDs");

        /// <summary>
        /// 消费送奖励-商场ID数组
        /// </summary>
        public static long[] ConsumeRewardMallIDs { get; private set; }

        ///// <summary>
        ///// 会员开绑卡-商场ID数组
        ///// </summary>
        //public readonly static long[] MemberOpenOrBindingMallCardMallIDs = MallExConfig.GetMallIDsByJobName("MemberOpenOrBindingMallCardMallIDs");

        ///// <summary>
        ///// 付费会员状态变更-商场ID数组
        ///// </summary>
        //public readonly static long[] MemberProMemberPlusChangeStatusMallIDs = MallExConfig.GetMallIDsByJobName("MemberProMemberPlusChangeStatusMallIDs");

        #endregion

        /// <summary>
        /// UserCenterServiceUrl
        /// </summary>
        public readonly static string UserCenterServiceUrl = ConfigurationManager.AppSettings["UserCenterService"];

        public static void Init()
        {
            ConsumeRewardMallIDs = MallExConfig.GetMallIDsByJobName("ConsumeSendRewardMallIDs");
        }
    }
}
