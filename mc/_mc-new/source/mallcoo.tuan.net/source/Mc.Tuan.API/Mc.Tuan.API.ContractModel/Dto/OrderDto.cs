using Mc.Mall.Enum;
using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Dto
{
    /// <summary>
    /// 订单传输对象
    /// </summary>
    public class OrderDto
    {
        /// <summary>
        /// 订单号（支付单号）
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 团购ID
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 团购版本
        /// </summary>
        public int TuanVersion { get; set; }
        /// <summary>
        /// 团购大图
        /// </summary>
        public string TuanBigImage { get; set; }
        /// <summary>
        /// 团购小图
        /// </summary>
        public string TuanSmallImage { get; set; }
        /// <summary>
        /// 团购名称
        /// </summary>
        public string TuanName { get; set; }
        /// <summary>
        /// 团购类型
        /// </summary>
        public TuanType TuanType { get; set; }
        /// <summary>
        /// 团购限购数量
        /// </summary>
        public int TuanBuyLimit { get; set; }
        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }
        /// <summary>
        /// 团购价
        /// </summary>
        public decimal TuanPrice { get; set; }
        /// <summary>
        /// 购买数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 总价
        /// </summary>
        public decimal TotalPrice { get; set; }
        /// <summary>
        /// 支付现金
        /// </summary>
        public decimal PayCash { get; set; }
        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStatus OrderStatus { get; set; }
        /// <summary>
        /// 系统退款单号
        /// </summary>
        public string SystemRefundOrderId { get; set; }
        /// <summary>
        /// 现金支付状态
        /// </summary>
        public MoneyPayStatus CashPayStatus { get; set; }
        /// <summary>
        /// 创建时间戳
        /// </summary>
        public long CreateTimestamp { get; set; }
        /// <summary>
        /// 过期时间戳
        /// </summary>
        public long ExpireTimestamp { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 支付单已创建
        /// </summary>
        public bool PayOrderCreated { get; set; }
        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 买家留言标题
        /// </summary>
        public string BuyerMsgTitle { get; set; }
        /// <summary>
        /// 买家留言
        /// </summary>
        public string BuyerMsg { get; set; }

        public bool IsCanRefund { get; set; }

        public bool IsAllRefunded { get; set; }
        /// <summary>
        /// 系统时间戳
        /// </summary>
        public long ServiceTimestamp { get; set; }
        /// <summary>
        /// 拼单Id
        /// </summary>
        public long GroupId { get; set; }

        /// <summary>
        ///拼单状态
        /// </summary>
        public GroupStatus GroupStatus { get; set; }
        /// <summary>
        /// 积分抵扣金额
        /// </summary>
        public decimal ScorePrice { get; set; }

        /// <summary>
        /// 使用的积分
        /// </summary>
        public decimal UsedScore { get; set; }
        /// <summary>
        /// 拼团价
        /// </summary>
        public decimal GroupPrice { get; set; }

        /// <summary>
        /// 积分状态
        /// </summary>
        public OrderResourceStatus ScoreStatus { get; set; }

        /// <summary>
        /// 拼主价
        /// </summary>
        public decimal GroupMasterPrice { get; set; }

        /// <summary>
        /// 会员优惠价格
        /// </summary>
        public decimal MemberDiscountPrice { get; set; }
        /// <summary>
        /// 付费会员优惠价格
        /// </summary>
        public decimal PaidMemberDiscountPrice { get; set; }
        /// <summary>
        /// 是否拼主
        /// </summary>
        public bool IsGroupMaster { get; set; }


        /// <summary>
        /// 是否支持动态抵扣积分
        /// </summary>
        public bool IsAllowDynamicDeduct { get; set; }
        /// <summary>
        /// 是否兼容全积分支付，用于兼容老版本积分支付
        /// </summary>
        public bool IsCompatFullScore { get; set; }
        /// <summary>
        /// 发券状态
        /// </summary>
        public SendCouponStatus SendCouponStatus { get; set; }
    }
}
