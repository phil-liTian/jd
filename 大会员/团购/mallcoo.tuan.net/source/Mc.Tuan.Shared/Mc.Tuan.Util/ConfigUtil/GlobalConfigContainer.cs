namespace Mc.Tuan.Util
{

    /// <summary>
    /// 配置
    /// </summary>
    public class GlobalConfigContainer
    {

        /// <summary>
        /// redis地址
        /// </summary>
        public string? Tuan_Redis { get; set; }
        /// <summary>
        /// redis库
        /// </summary>
        public string? Tuan_RedisDB { get; set; }

        /// <summary>
        /// 消息中心
        /// </summary>
        public string? Service_User { get; set; }
        /// <summary>
        /// 支付中心
        /// </summary>
        public string? Service_PayCenter { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? Service_Common { get; set; }

        ///// <summary>
        ///// 消息中心
        ///// </summary>
        //public string? Service_MsgCenter { get; set; }

        /// <summary>
        /// 消息中心2.0
        /// </summary>
        public string? Service_MsgCenter2 { get; set; }
        /// <summary>
        /// 付费会员
        /// </summary>
        public string? Service_Member { get; set; }
        /// <summary>
        /// 卡券
        /// </summary>
        public string? Service_Coupon_v2 { get; set; }
        /// <summary>
        /// 营销活动
        /// </summary>
        public string? Service_Market { get; set; }

        /// <summary>
        /// C端订单支付结果页面地址
        /// </summary>
        public string? PayResultUrl { get; set; }

        /// <summary>
        /// 退款订单列表
        /// </summary>
        public string? RefundOrderListUrl { get; set; }

        /// <summary>
        /// 消息队列
        /// </summary>
        public string? Tuan_RabbitMQ { get; set; }

        /// <summary>
        /// Subscribe消息队列地址
        /// </summary>
        public string? SubscribeMQ { get; set; }

        /// <summary>
        /// Bi消息队列地址
        /// </summary>
        public string? TuanBi_RabbitMQ { get; set; }

        /// <summary>
        /// 卡券消息队列地址
        /// </summary>
        public string? Coupon_RabbitMQUrl { get; set; }

        /// <summary>
        /// 获取拼团默认头像地址
        /// </summary>
        public string? GroupDefaultAvatarUrl { get; set; }



        /// <summary>
        /// 团购商品详情地址
        /// </summary>
        public string? TuanGoodsDetail_Url { get; set; }

        /// <summary>
        /// 团购商品列表地址
        /// </summary>
        public string? TuanGoodsList_Url { get; set; }

        /// <summary>
        /// 维保服务地址
        /// </summary>
        public string? PMS_Service { get; set; }



        /// <summary>
        /// 企微服务地址
        /// </summary>
        public string? Enterprise_Service { get; set; }

        /// <summary>
        /// 企微业务码
        /// </summary>
        public string? EnterpriseBusinessCode { get; set; }

        /// <summary>
        /// 卡券后台地址
        /// </summary>
        public string? SiteDomain_CardVoucherMP { get; set; }

        /// <summary>
        /// 付费会员营销活动Code
        /// </summary>
        public string? PaiedMembersOnlyMarketCode { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? PaiedGroupMarketCode { get; set; }
        

        /// <summary>
        /// 需要加载的仓储
        /// </summary>
        public string[]? Dependency { get; set; }

        /// <summary>
        /// MongoDB_PayCenter的mongodb配置
        /// </summary>
        public MongoDBSetting? MongoDB_Tuan { get; set; }

        /// <summary>
        /// 团购mysql配置
        /// </summary>
        public string? TuanMySqlDB { get; set; }


        /// <summary>
        /// Tracing配置
        /// </summary>
        public TracingSetting? Tracing { get; set; }


        /// <summary>
        /// 支付中心消息队列地址
        /// </summary>
        public string? PayCenter_RabbitMQUrl { get; set; }

        /// <summary>
        /// 支付中心Mp后台
        /// </summary>
        public string? SiteDomain_PayCenterMP { get; set; }
        /// <summary>
        /// 消息队列MQ
        /// </summary>
        public string? RabbitMq_Connection_String { get; set; }

        /// <summary>
        /// 后台用户地址
        /// </summary>
        public string? MPUserService { get; set; }
    }

    /// <summary>
    /// Transfer的mongodb配置
    /// </summary>
    public class MongoDBSetting
    {
        public string? ConnString { get; set; }


        public string? DbName { get; set; }
    }


    public class TracingSetting
    {
        public string? ConnString { get; set; }
        /// <summary>
        /// 系统Id
        /// </summary>
        public string? SystemID { get; set; }
        /// <summary>
        /// 系统名称
        /// </summary>
        public string? SystemName { get; set; }
        /// <summary>
        /// 环境
        /// </summary>
        public string? Environment { get; set; }
    }
}
