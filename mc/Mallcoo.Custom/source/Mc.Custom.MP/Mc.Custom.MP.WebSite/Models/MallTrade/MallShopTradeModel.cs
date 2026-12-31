using Mc.Custom.MP.WebSite.Common;
using System;
using System.Collections.Generic;

namespace Mc.Custom.MP.WebSite.Models.MallTrade
{
    public class MallShopTradeModel
    {
        public string Code { get; set; }
        public ShopTradeDataScource Data { get; set; }
        public string Message { get; set; }
    }

    public class ShopTradeDataScource
    {
        public long MallID { get; set; }
        public string MallName { get; set; }
        public List<DayTradeModel> DayTradeStatistics { get; set; }
        public ShopTradeDataScource()
        {
            DayTradeStatistics = new List<DayTradeModel>();
        }
    }

    public class DayTradeModel
    {
        public string Day { get; set; }
        public List<ShopTradesModel> ShopTradeStatistics { get; set; }
        public DayTradeModel()
        {
            ShopTradeStatistics = new List<ShopTradesModel>();
        }
        public DateTime DayTime { get { return Day.StrToDateTime(); } }

    }

    public class ShopTradesModel
    {
        public long ShopId { get; set; }
        public string ShopName { get; set; }
        /// <summary>
        /// 支付运费
        /// </summary>
        public double PostFee { get; set; }
        /// <summary>
        /// 退还运费
        /// </summary>
        public double BackPostFee { get; set; }
        public List<ProductTradeModel> ProductTradeStatistics { get; set; }
        public ShopTradesModel()
        {
            ProductTradeStatistics = new List<ProductTradeModel>();
        }
    }

    public class ProductTradeModel
    {
        public long ProductID { get; set; }
        public string ProductName { get; set; }
        public int BuyerCount { get; set; }
        public int SaleCount { get; set; }
        public double TotalSaleAmount { get; set; }
        public double TotalRefundAmount { get; set; }
        public double TotalGetAmount { get; set; }
        public double TotalRefundCount { get; set; }
    }
}