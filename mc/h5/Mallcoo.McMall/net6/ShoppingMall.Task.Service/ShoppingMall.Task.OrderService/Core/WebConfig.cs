
using System.Configuration;

namespace ShoppingMall.Task.OrderService
{
    /// <summary>
    /// 配置文件
    /// </summary>
    public class WebConfig
    {
        /// <summary>
        /// 用户中心服务
        /// </summary>
        public static string Service_User = ConfigurationManager.AppSettings[nameof(Service_User)];

        /// <summary>
        /// 商城基础数据服务
        /// </summary>
        public static string Service_Mall = ConfigurationManager.AppSettings[nameof(Service_Mall)];

        /// <summary>
        /// 用户中心服务
        /// </summary>
        public static string Service_Coupon2 = ConfigurationManager.AppSettings[nameof(Service_Coupon2)];

        /// <summary>
        /// 积分商城下单成功推送任务消息队列 RouteKey
        /// </summary>
        public static string RabbitMq_ShoppingMall_PostSale_RouteKey = ConfigurationManager.AppSettings[nameof(RabbitMq_ShoppingMall_PostSale_RouteKey)];

        /// <summary>
        /// 积分商城退单成功推送任务消息队列 RouteKey
        /// </summary>
        public static string RabbitMq_ShoppingMall_PostSaleReturn_RouteKey { get { return ConfigurationManager.AppSettings[nameof(RabbitMq_ShoppingMall_PostSaleReturn_RouteKey)]; } }

        /// <summary>
        /// 积分商城自提订单自提成功推送任务消息队列 RouteKey
        /// </summary>
        public static string RabbitMq_ShoppingMall_PickUpSuccessed_RouteKey { get { return ConfigurationManager.AppSettings[nameof(RabbitMq_ShoppingMall_PickUpSuccessed_RouteKey)]; } }

        /// <summary>
        /// 积分商城发货成功推送任务消息队列 RouteKey
        /// </summary>
        public static string RabbitMq_ShoppingMall_OrderSendSuccess_RouteKey { get { return ConfigurationManager.AppSettings[nameof(RabbitMq_ShoppingMall_OrderSendSuccess_RouteKey)]; } }

        /// <summary>
        /// 积分商城用户收货地址变更推送任务消息队列 RouteKey
        /// </summary>
        public static string RabbitMq_ShoppingMall_UserAddressChange_RouteKey { get { return ConfigurationManager.AppSettings[nameof(RabbitMq_ShoppingMall_UserAddressChange_RouteKey)]; } }

        /// <summary>
        /// RabbitMQ消息队列地址
        /// </summary>
        public static string RabbitMq_Connection_String { get { return ConfigurationManager.AppSettings[nameof(RabbitMq_Connection_String)]; } }

        /// <summary>
        /// RabbitMQ通知消息队列 Exchange
        /// </summary>
        public static string RabbitMq_ShoppingMall_Exchange { get { return ConfigurationManager.AppSettings[nameof(RabbitMq_ShoppingMall_Exchange)]; } }

        /// <summary>
        /// 订单支付成功节点MQ RouteKey
        /// </summary>
        public static string RabbitMq_ShoppingMall_OrderPaid_RouteKey { get { return ConfigurationManager.AppSettings[nameof(RabbitMq_ShoppingMall_OrderPaid_RouteKey)]; } }

        /// <summary>
        /// 订单支付成功 bindKey 给Ims推送sku维度购买事件
        /// </summary>
        public static string ShoppingMall_OrderPaid_SkuBoughtTask { get { return ConfigurationManager.AppSettings[nameof(ShoppingMall_OrderPaid_SkuBoughtTask)]; } }
        /// <summary>
        /// 订单支付sku购买事件 RouteKey
        /// </summary>
        public static string RabbitMq_ShoppingMall_OrderSkuBought_RouteKey { get { return ConfigurationManager.AppSettings[nameof(RabbitMq_ShoppingMall_OrderSkuBought_RouteKey)]; } }

        /// <summary>
        /// 酉无忌 三五好友组局 消息队列RouteKey
        /// </summary>
        public static string RabbitMq_ShoppingMall_YOS_WineActivity => ConfigurationManager.AppSettings[nameof(RabbitMq_ShoppingMall_YOS_WineActivity)];

        /// <summary>
        /// 酉无忌 品鉴会 三五好友组局 消息队列RouteKey
        /// </summary>
        public static string RabbitMq_ShoppingMall_YOS_TastingActivity => ConfigurationManager.AppSettings[nameof(RabbitMq_ShoppingMall_YOS_TastingActivity)];

        /// <summary>
        /// 酉无忌送祝福活动 消息队列RouteKey
        /// </summary>
        public static string RabbitMq_ShoppingMall_YOS_WineBlessActivity => ConfigurationManager.AppSettings[nameof(RabbitMq_ShoppingMall_YOS_WineBlessActivity)];

        /// <summary>
        /// 酉无忌加企微消息推送 消息队列RouteKey
        /// </summary>
        public static string RabbitMq_ShoppingMall_YOS_WeChatActivity => ConfigurationManager.AppSettings[nameof(RabbitMq_ShoppingMall_YOS_WeChatActivity)];

        /// <summary>
        /// 酉无忌  京东外呼 消息队列RouteKey
        /// </summary>
        public static string RabbitMq_ShoppingMall_YOS_WeChatJDActivity => ConfigurationManager.AppSettings[nameof(RabbitMq_ShoppingMall_YOS_WeChatJDActivity)];
         
        /// <summary>
        /// 酉无忌  员工分相关拉新活动 消息队列RouteKey
        /// </summary>
        public static string RabbitMq_ShoppingMall_YOS_StaffLaXinActivity => ConfigurationManager.AppSettings[nameof(RabbitMq_ShoppingMall_YOS_StaffLaXinActivity)];


        //退还积分任务定时间隔（单位：秒）
        public static int BonusReturnTaskTime = int.Parse(ConfigurationManager.AppSettings[nameof(BonusReturnTaskTime)]);

        //JD商品导入任务（单位：秒）
        public static int JDProductImportTaskTime = int.Parse(ConfigurationManager.AppSettings[nameof(JDProductImportTaskTime)]);

        //第三方自主下单任务（单位：秒）
        public static int ThirdPartyOrderBuyTaskTime = int.Parse(ConfigurationManager.AppSettings[nameof(ThirdPartyOrderBuyTaskTime)]);

        #region 公共商品虚拟商户信息
        /// <summary>
        /// 公共商品虚拟商户信息-商户ID
        /// </summary>
        public static readonly long VirtulShopID = int.Parse(ConfigurationManager.AppSettings[nameof(VirtulShopID)]);
        /// <summary>
        /// 公共商品虚拟商户信息-商户名称
        /// </summary>
        public static readonly string VirtulShopName = ConfigurationManager.AppSettings[nameof(VirtulShopName)];
        #endregion

        #region 券过期通知

        public static string Coupon_Notify_MQ_Exchange { get { return ConfigurationManager.AppSettings[nameof(Coupon_Notify_MQ_Exchange)]; } }
        public static string Coupon_NotifyExpire_MQ_RouteKey { get { return ConfigurationManager.AppSettings[nameof(Coupon_NotifyExpire_MQ_RouteKey)]; } }
        public static string Coupon_NotifyExpire_MQ_Queue { get { return ConfigurationManager.AppSettings[nameof(Coupon_NotifyExpire_MQ_Queue)]; } }

        //-----券过期topic 模式 Start---------

        /// <summary>
        /// 券过期 exchange
        /// </summary>
        public static string Coupon_Expire_Exchange { get { return ConfigurationManager.AppSettings[nameof(Coupon_Expire_Exchange)]; } }

        /// <summary>
        /// 电商标准
        /// </summary>
        public static string Coupon_Expire_RouteKey_Shopping { get { return ConfigurationManager.AppSettings[nameof(Coupon_Expire_RouteKey_Shopping)]; } }

        /// <summary>
        /// 电商标准队列
        /// </summary>
        public static string Coupon_Expire_Queue_Shopping { get { return ConfigurationManager.AppSettings[nameof(Coupon_Expire_Queue_Shopping)]; } }

        /// <summary>
        /// 抖音电商标准
        /// </summary>
        public static string Coupon_Expire_RouteKey_Shopping_Tiktok { get { return ConfigurationManager.AppSettings[nameof(Coupon_Expire_RouteKey_Shopping_Tiktok)]; } }

        /// <summary>
        /// 抖音电商标准队列
        /// </summary>
        public static string Coupon_Expire_Queue_Shopping_Tiktok { get { return ConfigurationManager.AppSettings[nameof(Coupon_Expire_Queue_Shopping_Tiktok)]; } }

        //-----券过期topic 模式 End---------
        #endregion

        /// <summary>
        //消费积分加积分定时间隔（单位：秒）
        public static int ConsumeTaskTime = int.Parse(ConfigurationManager.AppSettings[nameof(ConsumeTaskTime)]);

        //京东速配重新下单定时间隔（单位：秒）
        public static int JDSendCreateRetryTime = int.Parse(ConfigurationManager.AppSettings[nameof(JDSendCreateRetryTime)]);

        //分账交易单解冻定时间隔（单位：秒）
        public static int TradeRebateThawTime = int.Parse(ConfigurationManager.AppSettings[nameof(TradeRebateThawTime)]);

        //京东速配-青龙业主号
        public static string VendorCode = ConfigurationManager.AppSettings[nameof(VendorCode)];

        //京东速配-青龙业主号
        public static string VendorName = ConfigurationManager.AppSettings[nameof(VendorName)];

        /// <summary>
        /// 定时将新的积分商城商户刷新到商户展示配置表中任务执行间隔（单位：秒）
        /// </summary>
        public static int ShowShopListTaskTime = int.Parse(ConfigurationManager.AppSettings[nameof(ShowShopListTaskTime)]);

        //优惠核心服务地址
        public static string PromotionServiceUrl = ConfigurationManager.AppSettings[nameof(PromotionServiceUrl)];

        //支付中心服务
        public static string Service_PayCenter = ConfigurationManager.AppSettings[nameof(Service_PayCenter)];

        //积分商城ShoppingServiceClient
        public static string ShoppingMallService = ConfigurationManager.AppSettings[nameof(ShoppingMallService)];

        //拼团机器人头像
        public static string GroupRobotHeadImg = ConfigurationManager.AppSettings[nameof(GroupRobotHeadImg)];

        //消息中心接口服务
        public static string Service_MessageCenter = ConfigurationManager.AppSettings[nameof(Service_MessageCenter)];

        //CMS用户身份服务
        public static readonly string SiteDomain_CMSAuthService = ConfigurationManager.AppSettings["SiteDomain_CMSAuthService"].ToString();

        //消息中心接口服务
        public static string Service_Transfer = ConfigurationManager.AppSettings[nameof(Service_Transfer)];

        #region 券核销通知
        public static string Coupon_Use_MQ_RouteKey { get { return ConfigurationManager.AppSettings[nameof(Coupon_Use_MQ_RouteKey)]; } }
        public static string Coupon_Use_MQ_Queue { get { return ConfigurationManager.AppSettings[nameof(Coupon_Use_MQ_Queue)]; } }

        #endregion

        //消息中心2.0服务
        public static string Service_Message2 = ConfigurationManager.AppSettings[nameof(Service_Message2)];

        //金币乐园
        public static string GoldPark_Service = ConfigurationManager.AppSettings[nameof(GoldPark_Service)];

        //开票中心
        public static string Service_Invoice = ConfigurationManager.AppSettings[nameof(Service_Invoice)];

        //公共商品库开票绑定商场
        public static string InvoiceMall = ConfigurationManager.AppSettings[nameof(InvoiceMall)];

        //hangfire
        public static string TSPAppID = ConfigurationManager.AppSettings["TSP.AppID"].ToString();

        /// <summary>
        /// 新版mall serivce 接口
        /// </summary>

        public static string MC_MallService = ConfigurationManager.AppSettings[nameof(MC_MallService)];

        /// <summary>
        /// C端接口地址
        /// </summary>
        public static string CBase_Url = ConfigurationManager.AppSettings[nameof(CBase_Url)];


        #region 海库

        /// <summary>
        /// 支付单清关接口回调RouteKey
        /// </summary>
        public static string HK_Custom_Declare_RouteKey = ConfigurationManager.AppSettings[nameof(HK_Custom_Declare_RouteKey)];

        /// <summary>
        /// 支付单清关接口回调Exchange
        /// </summary>
        public static string HK_Custom_Declare_Exchange = ConfigurationManager.AppSettings[nameof(HK_Custom_Declare_Exchange)];

        /// <summary>
        /// 支付单清关接口回调Queue
        /// </summary>
        public static string HK_Custom_Declare_Queue = ConfigurationManager.AppSettings[nameof(HK_Custom_Declare_Queue)];

        /// <summary>
        /// 融创，在海库中固定配置值
        /// </summary>
        public static string HK_ShopNick => ConfigurationManager.AppSettings[nameof(HK_ShopNick)];

        /// <summary>
        /// 金陵海关不在微信的里面，要统一传GUANGZHOU_ZS
        /// </summary>
        public static string HK_Customs => ConfigurationManager.AppSettings[nameof(HK_Customs)];

        /// <summary>
        /// 电商平台代码
        /// </summary>
        public static string HK_MchCustomsNo => ConfigurationManager.AppSettings[nameof(HK_MchCustomsNo)];
        #endregion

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
                    environmentType = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(EnvironmentType)]);
                }
                return environmentType.Value;
            }
        }

        public static string SystemID = "ts-shopping.task";

        public static string SystemName = "电商任务站点";

        public static string TracingLogKafkaBroker = ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];


    }
}
