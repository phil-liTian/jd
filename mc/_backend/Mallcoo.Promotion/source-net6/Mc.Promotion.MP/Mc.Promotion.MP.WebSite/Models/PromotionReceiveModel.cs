namespace Mc.Promotion.MP.WebSite.Models
{
    public class PromotionReceiveModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 优惠ID
        /// </summary>
        public long PromotionID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string UserMobile { get; set; }
        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 领取状态【0、全部；1、领取中；2、领取成功；3、领取失败】
        /// </summary>
        public int ReceiveStatus { get; set; }
        /// <summary>
        /// 领取开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 领取结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        public string JsFunc { get; set; }
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; } = 10;
    }

    /// <summary>
    ///  活动报名消息实体
    /// </summary>
    public class FixedActivitySignMQModel : PromotionMQ.Client.Model.ActivitySignMQModel
    {
        /// <summary>
        ///  本次报名人数
        /// </summary>
        public int SignedCount { get; set; }
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 参数
        /// </summary>
        public string BusinessTaskID { get; set; }
        /// <summary>
        /// 分享人ID
        /// </summary>
        public long BusinessShareID { get; set; } = 0;
    }
}
