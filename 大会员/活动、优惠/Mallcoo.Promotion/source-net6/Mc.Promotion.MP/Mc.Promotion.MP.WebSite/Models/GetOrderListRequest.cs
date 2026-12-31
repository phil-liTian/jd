using Mc.Mall.Enum;
using Mc.PromotionMPl.ViewModel;

namespace Mc.Promotion.MP.WebSite.Models
{
    /// <summary>
    /// 活动订单列表入参
    /// </summary>
    public class GetOrderListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long? MallID { get; set; }
        /// <summary>
        /// 下单开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 下单结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public PayType? PromotionPayChanel { get; set; }
        /// <summary>
        /// 交易状态
        /// </summary>
        public PromotionOrderStatus? PromotionOrderStatus { get; set; }
        /// <summary>
        /// 报名状态
        /// </summary>
        public PromotionSignStatus? PromotionSignStatus { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long? PromotionID { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string PromotionName { get; set; }
        /// <summary>
        /// 发券状态
        /// </summary>
        public PromotionCouponStatus? PromotionCouponStatus { get; set; }
        /// <summary>
        /// 退单状态
        /// </summary>
        public PromotionRefundStatus? PromotionRefundStatus { get; set; }
        /// <summary>
        /// 活动主办方
        /// </summary>
        public int Organizer { get; set; } = 0;
        /// <summary>
        /// 主办方名称
        /// </summary>
        public string OrganizerName { get; set; }
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; } = 5;
    }
}
