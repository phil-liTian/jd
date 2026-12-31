using System;
using System.Configuration;

namespace Mc.CardVoucher.TaskService
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public static class ConfigHelper
    {
        #region 固定配置

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static readonly int EnvironmentType = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(EnvironmentType)]);

        #endregion

        #region 本地配置

        /// <summary>
        /// 项目存放路径
        /// </summary>
        public static string ProjectPath = ConfigurationManager.AppSettings["ProjectPath"];

        /// <summary>
        /// 获取消息队列时间间隔（毫秒）
        /// </summary>
        public static double GetQueueTime = Convert.ToDouble(ConfigurationManager.AppSettings["GetQueueTime"]);

        /// <summary>
        /// 获取推送消息队列时间间隔（毫秒）
        /// </summary>
        public static double GetPushQueueTime = Convert.ToDouble(ConfigurationManager.AppSettings["GetPushQueueTime"]);

        /// <summary>
        /// 修改券审核状态时间间隔（毫秒）
        /// </summary>
        public static double UpdateCheckStateTime = Convert.ToDouble(ConfigurationManager.AppSettings["UpdateCheckStateTime"]);

        /// <summary>
        /// 券领取推送消息间隔（毫秒）
        /// </summary>
        public static int SendCouponNoticeTime = Convert.ToInt32(ConfigurationManager.AppSettings["SendCouponNoticeTime"]);

        /// <summary>
        /// 券过期通知相关业务系统任务间隔（毫秒）
        /// </summary>
        public static int CouponExpiredNoticeTime = Convert.ToInt32(ConfigurationManager.AppSettings["CouponExpiredNoticeTime"]);

        /// <summary>
        /// 定时切割数据任务执行间隔（秒）
        /// </summary>
        public static int HistoryDataKeepTime = Convert.ToInt32(ConfigurationManager.AppSettings["HistoryDataKeepTime"]);

        /// <summary>
        /// 导出数据最大数量
        /// </summary>
        public static int MaxExportCount = Convert.ToInt32(ConfigurationManager.AppSettings["MaxExportCount"]);

        /// <summary>
        /// 图片虚拟目录地址
        /// </summary>
        public static string DynamicImagePath = ConfigurationManager.AppSettings["DynamicImagePath"];

        /// <summary>
        /// 生成临时二维码时间间隔
        /// </summary>
        public static double GenerateCodePDFTime = Convert.ToDouble(ConfigurationManager.AppSettings["GenerateCodePDFTime"]);

        /// <summary>
        /// 回调生成临时二维码时间间隔
        /// </summary>
        public static double CallGenerateCodeTime = Convert.ToDouble(ConfigurationManager.AppSettings["CallGenerateCodeTime"]);


        /// <summary>
        /// 异常结束数据重启秒数
        /// </summary>
        public static int GenerateCodeRestartTime = Convert.ToInt32(ConfigurationManager.AppSettings["GenerateCodeRestartTime"]);

        /// <summary>
        /// 导出单次查询数据的数量
        /// </summary>
        public static int SingleQueryCount = Convert.ToInt32(ConfigurationManager.AppSettings["SingleQueryCount"]);

        /// <summary>
        /// 导出文件保存天数
        /// </summary>
        public static int ExportSaveDays = Convert.ToInt32(ConfigurationManager.AppSettings["ExportSaveDays"]);

        /// <summary>
        /// 每日一次的任务执行时间
        /// </summary>
        public static string TaskTimes = ConfigurationManager.AppSettings["TaskTimes"];

        /// <summary>
        /// 券Vcode时间间隔（毫秒）
        /// </summary>
        public static double UpdateVcodeTime = Convert.ToDouble(ConfigurationManager.AppSettings["UpdateVcodeTime"]);

        /// <summary>
        /// 后台发券时间间隔
        /// </summary>
        public static double MPPutInCouponTime = Convert.ToDouble(ConfigurationManager.AppSettings["MPPutInCouponTime"]);

        /// <summary>
        /// 后台发券任务推送hangfire失败重试任务时间间隔（单位：秒）
        /// </summary>
        public static int MPSendRequestTaskRetryTime = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(MPSendRequestTaskRetryTime)]);

        /// <summary>
        /// 券解冻时间间隔
        /// </summary>
        public static double UnFreezeTime = Convert.ToDouble(ConfigurationManager.AppSettings["UnFreezeTime"]);
        /// 填充券操作记录时间间隔
        /// </summary>
        public static double FillCouponOperatingTime = Convert.ToDouble(ConfigurationManager.AppSettings["FillCouponOperatingTime"]);

        ///// 补偿券的用户信息
        ///// </summary>
        //public static double MakeUpCounponTime = Convert.ToDouble(ConfigurationManager.AppSettings["MakeUpCounponTime"]);

        ///// 补偿券的用户信息（发券快速补偿）【临时】
        ///// </summary>
        //public static double MakeUpSendCoupleTime = Convert.ToDouble(ConfigurationManager.AppSettings["MakeUpSendCoupleTime"]);

        /// <summary>
        /// 卡券用户信息补全任务（全量）执行间隔
        /// </summary>
        public static int AllMakeCouponUserTaskTime => Convert.ToInt32(ConfigurationManager.AppSettings["AllMakeCouponUserTaskTime"]);

        /// <summary>
        /// 卡券用户信息补全任务（快速补全新任务）
        /// </summary>
        public static int QuickMakeCouponUserTaskTime => Convert.ToInt32(ConfigurationManager.AppSettings["QuickMakeCouponUserTaskTime"]);

        /// 补偿券的用户信息
        /// </summary>
        public static double ImportBIMPPutInCouponTime = Convert.ToDouble(ConfigurationManager.AppSettings["ImportBIMPPutInCouponTime"]);

        /// <summary>
        /// 卡券自动过期任务执行间隔（单位：秒）
        /// </summary>
        public static int CouponExpiredTaskTime = Convert.ToInt32(ConfigurationManager.AppSettings["CouponExpiredTaskTime"]);

        /// <summary>
        /// 券状态变更推送任务执行间隔（单位：秒）
        /// </summary>
        public static int CouponUseStateNotifyTaskTime => Convert.ToInt32(ConfigurationManager.AppSettings["CouponUseStateNotifyTaskTime"]);

        /// <summary>
        /// 券模板变更适用商场任务执行间隔（单位：秒）
        /// </summary>
        public static int RuleEditJoinPartTaskTime => Convert.ToInt32(ConfigurationManager.AppSettings[nameof(RuleEditJoinPartTaskTime)]);

        #region 消息队列

        /// <summary>
        /// RabbitMQ通知消息队列
        /// </summary>
        public static string RabbitMq_Connection_String = ConfigurationManager.AppSettings["RabbitMq_Connection_String"];

        /// <summary>
        /// 券核销消息队列RouteKey
        /// </summary>
        public static string RabbitMq_Use_RouteKey => ConfigurationManager.AppSettings[nameof(RabbitMq_Use_RouteKey)];

        /// <summary>
        /// 券核销变更消息队列Exchange
        /// </summary>
        public static string RabbitMq_Use_Exchange => ConfigurationManager.AppSettings[nameof(RabbitMq_Use_Exchange)];

        /// <summary>
        /// 券发放消息队列Exchange
        /// </summary>
        public static string RabbitMq_Send_Exchange => ConfigurationManager.AppSettings[nameof(RabbitMq_Send_Exchange)];

        /// <summary>
        /// 券发放消息队列RouteKey
        /// </summary>
        public static string RabbitMq_Send_RouteKey => ConfigurationManager.AppSettings[nameof(RabbitMq_Send_RouteKey)];

        /// <summary>
        /// 券过期消息队列RouteKey
        /// </summary>
        public static string RabbitMq_Expire_RouteKey => ConfigurationManager.AppSettings[nameof(RabbitMq_Expire_RouteKey)];

        /// <summary>
        /// 券作废消息队列RouteKey
        /// </summary>
        public static string RabbitMq_Invalid_RouteKey => ConfigurationManager.AppSettings[nameof(RabbitMq_Invalid_RouteKey)];

        /// <summary>
        /// 券撤销核销消息队列RouteKey
        /// </summary>
        public static string RabbitMq_UseCancel_RouteKey => ConfigurationManager.AppSettings[nameof(RabbitMq_UseCancel_RouteKey)];


        /// <summary>
        ///猫管家图文消息发送时间间隔（毫秒）
        /// </summary>
        public static double MallNewsMessageSendTaskTime = Convert.ToDouble(ConfigurationManager.AppSettings["MallNewsMessageSendTaskTime"]);
        #endregion

        #endregion

        #region 动态配置

        /// <summary>
        /// OpService
        /// </summary>
        public static string Service_OPService = ConfigurationManager.AppSettings[nameof(Service_OPService)];

        /// <summary>
        /// 消息中心服务地址
        /// </summary>
        public static string Service_MessageCenter = ConfigurationManager.AppSettings[nameof(Service_MessageCenter)];

        /// <summary>
        /// VCode生成服务地址
        /// </summary>
        public static string Service_UCode = ConfigurationManager.AppSettings[nameof(Service_UCode)];

        /// <summary>
        /// 卡券后台地址
        /// </summary>
        public static string Site_Coupon = ConfigurationManager.AppSettings[nameof(Site_Coupon)];

        /// <summary>
        /// 用户中心接口服务
        /// </summary>
        public static string Service_User = ConfigurationManager.AppSettings[nameof(Service_User)];

        /// <summary>
        /// BI服务
        /// </summary>
        public static string Service_eyes = ConfigurationManager.AppSettings[nameof(Service_eyes)];

        /// <summary>
        /// 卡券2服务
        /// </summary>
        public static string Service_Coupon2 = ConfigurationManager.AppSettings[nameof(Service_Coupon2)];

        /// <summary>
        /// 卡券服务
        /// </summary>
        public static string Service_Coupon = ConfigurationManager.AppSettings[nameof(Service_Coupon)];

        /// <summary>
        /// 团购Service
        /// </summary>
        public static string Service_Tuan = ConfigurationManager.AppSettings[nameof(Service_Tuan)];

        /// <summary>
        /// CMS用户身份服务
        /// </summary>
        public static string Service_MPAuth = ConfigurationManager.AppSettings[nameof(Service_MPAuth)];

        /// <summary>
        /// MP标准版 SiteID
        /// </summary>
        public static int MPStandardEditionSiteID = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(MPStandardEditionSiteID)]);

        /// <summary>
        /// 导出敏感数据 权限名称
        /// </summary>
        public static string SensitiveDataExportPermission = ConfigurationManager.AppSettings[nameof(SensitiveDataExportPermission)];

        /// <summary>
        /// 文件上传域名
        /// </summary>
        public static string Site_Upload = ConfigurationManager.AppSettings[nameof(Site_Upload)];

        /// <summary>
        /// 上传文件目录的Key
        /// </summary>
        public static string UploadBaseKey = ConfigurationManager.AppSettings[nameof(UploadBaseKey)];

        /// <summary>
        /// 邮件服务
        /// </summary>
        public static string EMailService= ConfigurationManager.AppSettings[nameof(EMailService)];

        /// <summary>
        /// 邮件账号
        /// </summary>
        public static string EMailAccount= ConfigurationManager.AppSettings[nameof(EMailAccount)];

        /// <summary>
        /// 券后台地址
        /// </summary>
        public static string Coupon_MP_Url = ConfigurationManager.AppSettings[nameof(Coupon_MP_Url)];
        #endregion

        #region Hangfire

        #region 后台发券
        /// <summary>
        /// 后台发券调用发券接口任务Hangfire_AppID
        /// </summary>
        public static string Hangfire_AppID_MPSendRequestTask = ConfigurationManager.AppSettings[nameof(Hangfire_AppID_MPSendRequestTask)];
        /// <summary>
        /// 后台发券调用发券接口任务Hangfire_Route
        /// </summary>
        public static string Hangfire_Route_MPSendRequestTask = ConfigurationManager.AppSettings[nameof(Hangfire_Route_MPSendRequestTask)];
        #endregion

        #endregion

        #region 默认构造函数

        /// <summary>
        /// 默认构造函数
        /// </summary>
        static ConfigHelper()
        {
            if (string.IsNullOrWhiteSpace(ProjectPath))
            {
                ProjectPath = AppDomain.CurrentDomain.BaseDirectory;
            }
        }

        #endregion
    }
}
