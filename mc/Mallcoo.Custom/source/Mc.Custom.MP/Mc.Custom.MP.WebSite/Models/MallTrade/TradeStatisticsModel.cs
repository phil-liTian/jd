using System;

namespace Mc.Custom.MP.WebSite.Models.MallTrade
{
    public class TradeStatisticsModel
    {
        public DateTime Day { get; set; }
        public long ShopId { get; set; }
        public string ShopName { get; set; }
        /// <summary>
        /// 运费金额 = (PostFee-BackPostFee)
        /// </summary>
        public double PostFee { get; set; }
        /// <summary>
        /// 商品金额
        /// </summary>
        public double ProductAmountTotal { get; set; }
        public long ProductID { get; set; }
        public string ProductName { get; set; }
        /// <summary>
        /// 交易人数
        /// </summary>
        public int BuyerCount { get; set; }
        /// <summary>
        /// 交易数量
        /// </summary>
        public int SaleCount { get; set; }
        /// <summary>
        /// 购买商品价格（金额）
        /// </summary>
        public double TotalSaleAmount { get; set; }
        /// <summary>
        /// 已退款金额
        /// </summary>
        public double TotalRefundAmount { get; set; }
        /// <summary>
        /// 实收金额
        /// </summary>
        public double TotalGetAmount { get; set; }
        /// <summary>
        /// 已退款笔数
        /// </summary>
        public double TotalRefundCount { get; set; }
        /// <summary>
        /// 实收金额
        /// </summary>
        public double Amount { get; set; }
        public int DayRowSpan { get; set; }
        public int ShopRowSpan { get; set; }
    }
}