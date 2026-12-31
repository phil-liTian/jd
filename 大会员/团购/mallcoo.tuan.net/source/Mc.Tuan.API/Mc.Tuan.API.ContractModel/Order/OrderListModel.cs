using Mc.Tuan.Enum;
using System.Collections.Generic;

namespace Mc.Tuan.API.ContractModel.Order
{
    /// <summary>
    /// 订单列表查询返回参数
    /// </summary>
    public class OrderListModel
    {
        /// <summary>
        ///  订单列表
        /// </summary>
        public List<OrderListEntity> Orders { get; set; }
    }

    public class OrderListEntity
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
        /// 支付时间戳
        /// </summary>
        public long PayTimestamp { get; set; }
        /// <summary>
        /// 支付单已创建
        /// </summary>
        public bool PayOrderCreated { get; set; }
        /// <summary>
        /// 买家留言标题
        /// </summary>
        public string BuyerMsgTitle { get; set; }
        /// <summary>
        /// 买家留言
        /// </summary>
        public string BuyerMsg { get; set; }
        /// <summary>
        /// 积分抵扣金额
        /// </summary>
        public decimal ScorePrice { get; set; }
        /// <summary>
        /// 使用的积分
        /// </summary>
        public decimal UsedScore { get; set; }

    }
}
