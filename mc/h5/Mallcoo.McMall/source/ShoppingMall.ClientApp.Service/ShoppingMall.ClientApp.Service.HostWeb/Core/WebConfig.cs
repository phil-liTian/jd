using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.HostWeb.Core
{
    public static class WebConfig
    {
        /// <summary>
        /// 系统ID
        /// </summary>
        public static readonly string SystemID = "ec_api";

        /// <summary>
        /// 系统名称
        /// </summary>
        public static readonly string SystemName = "积分商城C端API";

        /// <summary>
        /// Kafka
        /// </summary>
        public static readonly string TracingLogKafkaBroker = System.Configuration.ConfigurationManager.AppSettings["TracingLogKafkaBroker"];

        public static readonly string EnvironmentType = System.Configuration.ConfigurationManager.AppSettings["EnvironmentType"];



        #region WebConfig配置字段
        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static readonly string DynamicImagePath = System.Configuration.ConfigurationManager.AppSettings["DynamicImagePath"];

        /// <summary>
        /// Mallcoo.API目录地址
        /// </summary>
        public static readonly string SiteDomain_MallcooAPI = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_MallcooAPI"];

        /// <summary>
        /// 订单等待支付时间（分钟）
        /// </summary>
        public static readonly double WaitPayTime = Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["WaitPayTime"]);

        /// <summary>
        /// UniqueCode服务
        /// </summary>
        public static readonly string SiteDomain_UniqueCodeService = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_UniqueCodeService"];

        /// <summary>
        /// 项目版数据库
        /// </summary>
        public static string MongoDB_Mallcoo = string.Empty;

        /// <summary>
        /// 用户中心服务
        /// </summary>
        public static string Service_User = System.Configuration.ConfigurationManager.AppSettings["Service_User"];

        /// <summary>
        /// 支付中心服务
        /// </summary>
        public static string Service_PayCenter = System.Configuration.ConfigurationManager.AppSettings["Service_PayCenter"];

        /// <summary>
        /// 付费会员服务
        /// </summary>
        public static string Service_VIP = System.Configuration.ConfigurationManager.AppSettings["Service_VIP"];
        
        /// <summary>
        /// 支付完成后跳转的url
        /// </summary>
        public static string CompletePay_Url = System.Configuration.ConfigurationManager.AppSettings["CompletePay_Url"];

        /// <summary>
        /// 支付单过期时间（单位：分钟，最少 5 分钟）
        /// </summary>
        public static int Pay_ExpireMintues = int.Parse(System.Configuration.ConfigurationManager.AppSettings["Pay_ExpireMintues"]);

        /// <summary>
        /// 订单自动确认收货时间 单位天
        /// </summary>
        public static int OrderAutoAcceptDay = int.Parse(System.Configuration.ConfigurationManager.AppSettings["OrderAutoAcceptDay"]);
        
        /// <summary>
        /// 标准版商场基础信息服务
        /// </summary>
        public static string Service_Mall = System.Configuration.ConfigurationManager.AppSettings[nameof(Service_Mall)];

        /// <summary>
        /// 卡券服务
        /// </summary>
        public static string Service_Coupon = System.Configuration.ConfigurationManager.AppSettings["Service_Coupon"];

        /// <summary>
        /// 优惠核心
        /// </summary>
        public static string PromotionServiceUrl = System.Configuration.ConfigurationManager.AppSettings["PromotionServiceUrl"];

        /// <summary>
        /// 视频基础地址
        /// </summary>
        public static string VideoBaseUrl = System.Configuration.ConfigurationManager.AppSettings["VideoBaseUrl"];

        /// <summary>
        /// 视频存放文件夹
        /// </summary>
        public static string VideoFolder = "medias";

        /// <summary>
        /// 自提码前缀
        /// </summary>
        public static string PickUpPrefix= System.Configuration.ConfigurationManager.AppSettings["PickUpPrefix"];

        /// <summary>
        /// ShoppingService
        /// </summary>
        public static string ShoppingService = System.Configuration.ConfigurationManager.AppSettings["ShoppingService"];

        /// <summary>
        /// 企微客服跳转地址
        /// </summary>
        public static string QyWxKfUrl = System.Configuration.ConfigurationManager.AppSettings["QyWxKfUrl"];

        #endregion

        #region 酒鬼酒定制

        /// <summary>
        /// 转库支付完成后跳转的url
        /// </summary>
        public static string CustomCompletePay_Url = System.Configuration.ConfigurationManager.AppSettings["CustomCompletePay_Url"];


        #endregion

        /// <summary>
        /// 批量定制支付完成后跳转的url
        /// </summary>
        public static string BCCompletePay_Url = System.Configuration.ConfigurationManager.AppSettings["BCCompletePay_Url"];

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            Dictionary<string, string> ConfigItem = new Dictionary<string, string>();

            MongoDB_Mallcoo = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_Mallcoo"].ConnectionString;

            ConfigItem.Add(nameof(MongoDB_Mallcoo), MongoDB_Mallcoo);

            DBConfigHelp.Init(ConfigItem);
        }
    }
}
