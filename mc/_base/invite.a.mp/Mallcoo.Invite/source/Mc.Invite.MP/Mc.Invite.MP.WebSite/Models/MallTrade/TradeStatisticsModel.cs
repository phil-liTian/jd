using System;

namespace Mc.Invite.MP.WebSite.Models.MallTrade
{
    public class TradeStatisticsModel
    {
        public DateTime Day { get; set; }
        public long ShopId { get; set; }
        public string ShopName { get; set; }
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
        /// 
        /// </summary>
        public double TotalSaleAmount { get; set; }
        public double TotalRefundAmount { get; set; }
        public double TotalGetAmount { get; set; }
        public double TotalRefundCount { get; set; }
        /// <summary>
        /// 实收金额
        /// </summary>
        public double Amount { get; set; }
        public int DayRowSpan { get; set; }
        public int ShopRowSpan { get; set; }
    }
}