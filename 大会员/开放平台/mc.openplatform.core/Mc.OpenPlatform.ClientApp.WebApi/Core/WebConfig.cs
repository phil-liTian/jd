using Mc.OpenPlatform.Repository;
using Mallcoo.AspNetCore;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.WebApi.Core
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public class WebConfig
    {
        #region 固定配置

        public static readonly string SystemID =Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Tracing:SystemID"];
        public static readonly string SystemName = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Tracing:SystemName"];

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        private static int? environmentType;

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static int EnvironmentType
        {
            get
            {
                if (!environmentType.HasValue)
                {
                    environmentType = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(EnvironmentType)]);
                }
                return environmentType.Value;
            }
        }

        /// <summary>
        /// Service_Open
        /// </summary>        
        public static readonly string Service_Open =Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Open)];

        /// <summary>
        /// Service_Open2
        /// </summary>        
        public static readonly string Service_Open2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Open2)];

        /// <summary>
        /// 应用ID
        /// </summary>
        public static readonly string AppID = string.Empty;
        /// <summary>
        /// 应用ID
        /// </summary>
        public static readonly string MallID = string.Empty;
        /// <summary>
        /// 公钥
        /// </summary>
        public static readonly string PublicKey = string.Empty;

        /// <summary>
        /// 基础信息
        /// </summary>
        public static readonly string BasicInfo = string.Empty;

        /// <summary>
        /// 时间戳(格式yyyyMMddHHmmss)
        /// </summary>
        public static readonly string TimeStamp = string.Empty;

        /// <summary>
        /// 签名字符串
        /// </summary>
        public static readonly string Sign = string.Empty;

        /// <summary>
        /// 传入数据
        /// </summary>
        public static readonly string Mc_JsonData = string.Empty;

        /// <summary>
        /// 日志追踪ID(第一次新增日志的主键ID)
        /// </summary>
        public static readonly string Mc_LogTraceID = string.Empty;

        #endregion

        #region 本站特有配置

        /// <summary>
        /// Ticket失效时间(单位分钟)
        /// </summary>
        public static readonly int TicketEndTime = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(TicketEndTime)].ToString());

        /// <summary>
        /// Token失效时间(单位天)
        /// </summary>
        public static readonly int TokenEndTime = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(TokenEndTime)].ToString());

        /// <summary>
        /// 获取用户券信息的每页最大支持条数
        /// </summary>
        public static readonly int CouponMaxPageSize = 100;

        #endregion

        #region 配置系统初始化的值

        /// <summary>
        /// 券系统接口服务（old）
        /// </summary>
        public static string Service_Coupon = string.Empty;

        /// <summary>
        /// 券系统V2版接口服务（最新版）
        /// </summary>
        public static string Service_Coupon2 = string.Empty;

        /// <summary>
        /// 武商券接口服务
        /// </summary>
        public static string Service_CouponWuShang = string.Empty;

        /// <summary>
        /// 用户中心ClientUserService的Api基本路径
        /// </summary>
        public static string Service_User = string.Empty;

        /// <summary>
        /// 活动优惠ClientHuiService的Api基本路径
        /// </summary>
        public static string Service_Hui = string.Empty;

        /// 标准版商场ClientMallService的Api基本路径
        /// </summary>
        public static string Service_Mall = string.Empty;

        /// <summary>
        /// 消息中心2.0ClientMessageService的Api基本路径
        /// </summary>
        public static string Service_MessageCenter2 = string.Empty;

        /// <summary>
        /// 车场ParkService的Api基本路径
        /// </summary>
        public static string Service_Park = string.Empty;

        /// <summary>
        /// 车场MovieService的Api基本路径
        /// </summary>
        public static string Service_Movie = string.Empty;

        /// c端站点
        /// </summary>
        public static string SiteDomain_WebSite = string.Empty;

        /// <summary>
        /// 礼品的Api基本路径
        /// </summary>
        public static string Service_Gift = string.Empty;

        /// <summary>
        /// 大礼包的Api基本路径
        /// </summary>
        public static string Service_GiftBag = string.Empty;

        /// <summary>
        /// 短信的Api基本路径
        /// </summary>
        public static string Service_3rdSms = string.Empty;

        /// <summary>
        /// 用户对接的Service
        /// </summary>
        public static string Service_UserConnect = string.Empty;

        /// <summary>
        /// 满赠Service
        /// </summary>
        public static string Service_Incentive = string.Empty;

        /// <summary>
        /// 拉卡拉 posPay Service
        /// </summary>
        public static string Service_Pay = string.Empty;

        /// <summary>
        /// 微信发送消息
        /// </summary>
        public static string Service_OPService = string.Empty;

        /// <summary>
        /// 团购
        /// </summary>
        public static string Service_Tuan = string.Empty;

        /// <summary>
        /// 短信验证码过期时间（分钟）
        /// </summary>
        public static string SMSExpiredTime = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(SMSExpiredTime)];

        /// <summary>
        /// 定制站点Service
        /// </summary>
        public static string Service_Custom = string.Empty;

        /// <summary>
        /// 付费会员Service
        /// </summary>
        public static string Service_VIP = string.Empty;

        /// <summary>
        /// BI数据Service
        /// </summary>
        public static string Service_BI = string.Empty;

        /// <summary>
        /// BI数据ServiceV2
        /// </summary>
        public static string Service_BI_V2 = string.Empty;

        /// <summary>
        /// 人脸识别
        /// </summary>
        public static string Service_Face = string.Empty;

        /// <summary>
        /// 车场ParkBI
        /// </summary>
        public static string Service_ParkBI = string.Empty;

        /// <summary>
        /// 后台用户服务
        /// </summary>
        public static string Service_MPAuth = string.Empty;

        /// <summary>
        /// 内容管理
        /// </summary>
        public static string Service_Content = string.Empty;

        /// <summary>
        /// IMS
        /// </summary>
        public static string Service_IMS = string.Empty;

        /// <summary>
        /// shopping.service
        /// </summary>
        public static string Service_Shopping = string.Empty;

        /// <summary>
        /// kafka配置
        /// </summary>
       public static string TracingLogKafkaBroker = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];

        /// <summary>
        /// 第三方认证服务接口
        /// </summary>
        public static string Site_InnerAuthAPI = string.Empty;

        /// <summary>
        /// 是否重定向
        /// </summary>
        internal static readonly string IsRedirect = string.Empty;
        #endregion
                
        #region 初始化配置信息(WebApi)

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init2()
        {
            Dictionary<string, string> ConfigItem = new Dictionary<string, string>();

            if (EnvironmentType != 10)
            {
                SiteDomain_WebSite = "https://m.mallcoo.cn/";
            }

            if (EnvironmentType == 10)
            {
                SiteDomain_WebSite = "https://m-t.mallcoo.cn/";
            }

            //读取WebConfig
            Service_Coupon = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Coupon)];
            ConfigItem.Add(nameof(Service_Coupon), Service_Coupon);

            Service_Coupon2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Coupon2)];
            ConfigItem.Add(nameof(Service_Coupon2), Service_Coupon2);

            Service_CouponWuShang = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_CouponWuShang)];
            ConfigItem.Add(nameof(Service_CouponWuShang), Service_CouponWuShang);

            Service_User = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_User)];
            ConfigItem.Add(nameof(Service_User), Service_User);

            Service_Hui = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Hui)];
            ConfigItem.Add(nameof(Service_Hui), Service_Hui);

            Service_Mall = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Mall)];
            ConfigItem.Add(nameof(Service_Mall), Service_Mall);

            Service_MessageCenter2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MessageCenter2)];
            ConfigItem.Add(nameof(Service_MessageCenter2), Service_MessageCenter2);

            Service_Park = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Park)];
            ConfigItem.Add(nameof(Service_Park), Service_Park);

            Service_Movie = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Movie)];
            ConfigItem.Add(nameof(Service_Movie), Service_Movie);

            Service_Gift = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Gift)];
            ConfigItem.Add(nameof(Service_Gift), Service_Gift);

            Service_GiftBag = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_GiftBag)];
            ConfigItem.Add(nameof(Service_GiftBag), Service_GiftBag);

            Service_3rdSms = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_3rdSms)];
            ConfigItem.Add(nameof(Service_3rdSms), Service_3rdSms);

            Service_UserConnect = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_UserConnect)];
            ConfigItem.Add(nameof(Service_UserConnect), Service_UserConnect);

            Service_Incentive = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Incentive)];
            ConfigItem.Add(nameof(Service_Incentive), Service_Incentive);

            Service_Pay = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Pay)];
            ConfigItem.Add(nameof(Service_Pay), Service_Pay);

            Service_OPService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_OPService)];
            ConfigItem.Add(nameof(Service_OPService), Service_OPService);

            Service_Custom = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Custom)];
            ConfigItem.Add(nameof(Service_Custom), Service_Custom);

            Service_Tuan = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Tuan)];
            ConfigItem.Add(nameof(Service_Tuan), Service_Tuan);

            Service_VIP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_VIP)];
            ConfigItem.Add(nameof(Service_VIP), Service_VIP);

            Service_BI = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_BI)];
            ConfigItem.Add(nameof(Service_BI), Service_BI);

            Service_BI_V2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_BI_V2)];
            ConfigItem.Add(nameof(Service_BI_V2), Service_BI_V2);

            Service_Face = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Face)];
            ConfigItem.Add(nameof(Service_Face), Service_Face);

            Service_ParkBI = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_ParkBI)];
            ConfigItem.Add(nameof(Service_ParkBI), Service_ParkBI);

            Service_MPAuth = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MPAuth)];
            ConfigItem.Add(nameof(Service_MPAuth), Service_MPAuth);

            Service_Content = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Content)];
            ConfigItem.Add(nameof(Service_Content), Service_Content);

            Service_IMS = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_IMS)];
            ConfigItem.Add(nameof(Service_IMS), Service_IMS);

            Site_InnerAuthAPI = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_InnerAuthAPI)];
            ConfigItem.Add(nameof(Site_InnerAuthAPI), Site_InnerAuthAPI);

            Service_Shopping = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Shopping)];
            ConfigItem.Add(nameof(Service_Shopping), Service_Shopping);

            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_OpenPlatform), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_OpenPlatform)]);
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Ext), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Ext)]);
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Log), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Log)]);
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_SP_Mall), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_SP_Mall)]);

            //初始化数据库配置信息
            DBConfigHelp.Init(ConfigItem);
        }

        #endregion
    }
}
