namespace Mc.CatCoupon.Util
{

    /// <summary>
    /// 配置
    /// </summary>
    public class GlobalConfigContainer
    {

        /// <summary>
        /// redis地址
        /// </summary>
        public string? Redis_CatCoupon { get; set; }
        /// <summary>
        /// redis库
        /// </summary>
        public string? Redis_CatCoupon_DB { get; set; }

        /// <summary>
        /// 消息中心
        /// </summary>
        public string? Service_OPService { get; set; }
        /// <summary>
        /// 支付中心
        /// </summary>
        public string? Service_LiteAppService { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? Service_Coupon2 { get; set; }

        /// <summary>
        /// 消息中心
        /// </summary>
        public string? Service_User { get; set; }

        /// <summary>
        /// -调用op接口获取二维码失败时候，会触发该地址的接口
        /// </summary>
        public string? SendCoupon_MallcooCallback { get; set; }

        /// <summary>
        /// 图片虚拟目录地址
        /// </summary>
        public string? Site_i1 { get; set; }

        /// <summary>
        /// 猫管家消息队列
        /// </summary>
        public string? RabbitMQ_CatCoupon { get; set; }

        /// <summary>
        /// 猫管家发券消息推送图片地址
        /// </summary>
        public string? SendCoupon_WXCallback_PicUrl { get; set; }
        /// <summary>
        /// 标准版卡券C端
        /// </summary>
        public string? Site_MP_CatCoupon { get; set; }
        /// <summary>
        /// 猫管家发券消息推送详情跳转地址
        /// </summary>
        public string? SendCoupon_WXCallback_Url2 { get; set; }
        /// <summary>
        /// 用来跳转券包页面
        /// </summary>
        public string? Site_MP_Coupon { get; set; }
        /// <summary>
        /// 猫管家服务地址
        /// </summary>
        public string? Service_CatCoupon { get; set; }

        /// <summary>
        /// 需要加载的仓储
        /// </summary>
        public string[]? Dependency { get; set; }

        /// <summary>
        /// MongoDB_PayCenter的mongodb配置
        /// </summary>
        public MongoDBSetting? MongoDB_MP_SP_Mall { get; set; }




        /// <summary>
        /// MongoDB_PayCenter的mongodb配置
        /// </summary>
        public MongoDBSetting? MongoDB_MP_CatCoupon { get; set; }

        /// <summary>
        /// Tracing配置
        /// </summary>
        public TracingSetting? Tracing { get; set; }

        /// <summary>
        /// 过期券的查询天数
        /// </summary>
        public string? CouponVerdueCount { get; set; }



        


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
