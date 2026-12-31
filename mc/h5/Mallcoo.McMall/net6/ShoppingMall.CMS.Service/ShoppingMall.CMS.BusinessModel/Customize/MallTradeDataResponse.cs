using Mall.Entity;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Service.ContractModel;

namespace ShoppingMall.CMS.BusinessModel
{
    public class MallTradeDataResponse
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 每日交易统计
        /// </summary>
        public List<DayTradeStatistic> DayTradeStatistics { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallTradeDataResponse()
        {
            this.DayTradeStatistics = new List<DayTradeStatistic>();
        }
    }

    /// <summary>
    /// 每日交易统计
    /// </summary>
    public class DayTradeStatistic
    {
        /// <summary>
        /// 日期
        /// </summary>
        public string Day { get; set; }

        /// <summary>
        /// 商户交易统计
        /// </summary>
        public List<ShopTradeStatistic> ShopTradeStatistics { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public DayTradeStatistic()
        {
            this.ShopTradeStatistics = new List<ShopTradeStatistic>();
        }
    }

    /// <summary>
    /// 商户交易统计
    /// </summary>
    public class ShopTradeStatistic
    {
        /// <summary>
        ///商户ID
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 用户总支付运费
        /// </summary>
        public decimal PostFee { get; set; }

        /// <summary>
        /// 用户总退还运费
        /// </summary>
        public decimal BackPostFee { get; set; }

        /// <summary>
        /// 商品交易统计
        /// </summary>
        public List<ProductTradeStatistic> ProductTradeStatistics { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ShopTradeStatistic()
        {
            ProductTradeStatistics = new List<ProductTradeStatistic>();
        }
    }

    /// <summary>
    /// 商品交易统计
    /// </summary>
    public class ProductTradeStatistic
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 交易人数
        /// </summary>
        public int BuyerCount { get; set; }

        /// <summary>
        /// 交易数量总和
        /// </summary>
        public int SaleCount { get; set; }

        /// <summary>
        /// 购买商品价格(金额)总和
        /// </summary>
        public decimal TotalSaleAmount { get; set; }

        /// <summary>
        /// 已退款金额
        /// </summary>
        public decimal TotalRefundAmount { get; set; }

        /// <summary>
        /// 实收金额
        /// </summary>
        public decimal TotalGetAmount { get; set; }

        /// <summary>
        /// 已退款笔数
        /// </summary>
        public int TotalRefundCount { get; set; }      
    }
}
