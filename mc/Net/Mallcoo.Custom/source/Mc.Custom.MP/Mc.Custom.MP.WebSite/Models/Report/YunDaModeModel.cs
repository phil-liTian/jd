using System;
using System.Runtime.Serialization;
using System.Data;
using System.Linq;
using System.Web;
using System.Collections.Generic;

namespace Mc.Custom.MP.WebSite.Models.Report.YunDaMode
{
    public class ShopSalesTotalItemModel
    {
        /// <summary>
        /// 日期
        /// </summary>
        public string Date { get; set; }
        /// <summary>
        /// 店铺销售总金额
        /// </summary>
        public decimal AmountTotal { get; set; }

        /// <summary>
        /// 计算用销售总额 = (店铺销售总金额 - 自主收银金额)
        /// </summary>
        [IgnoreDataMember]
        public decimal CalculateAmountTotal { get { var _t = AmountTotal - AutonomousAmount; return _t == 0 ? 1 : _t; } }
        /// <summary>
        /// 会员销售占比 = 会员销售（实付+优惠）/ (店铺销售总金额 - 自主收银金额)
        /// </summary>
        public string MallCardSalesRate
        {
            get
            {
                if (CenterAmount == 0)
                {
                    if (MallCardSalesAmountTotal == 0)
                    {
                        return "-";
                    }
                    return "100%";
                }
                return (MallCardSalesAmountTotal / CenterAmount).ToString("P2");
            }
        }
        /// <summary>
        /// 会员消费人数
        /// </summary>
        public long MallCardSalesCount { get; set; }
        /// <summary>
        /// 会员消费金额
        /// </summary>
        public decimal MallCardSalesAmountTotal { get; set; }
        /// <summary>
        /// 各卡级的销售金额及占比
        /// </summary>
        public SortedList<string, ShopSalesTotalMallCardItemModel> MallCardSalesGroupByLevel { get; set; } = new SortedList<string, ShopSalesTotalMallCardItemModel>();
        /// <summary>
        /// 自主收银-不用pos机自收银
        /// </summary>
        public decimal AutonomousAmount { get; set; }
        /// <summary>
        /// 集中收银-公共收银
        /// </summary>
        public decimal CenterAmount { get; set; }
        /// <summary>
        /// 租用设备收银-租用收银机
        /// </summary>
        public decimal LeasePosAmount { get; set; }
    }

    public class ShopSalesTotalMallCardItemModel
    {
        /// <summary>
        /// 卡级名称
        /// </summary>
        public string MallCardTitle { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 消费人数
        /// </summary>
        public long Count { get; set; }
        /// <summary>
        /// 各卡级销售占比 = 卡级销售总和（实付+优惠） /(店铺销售总金额 - 自主收银金额)
        /// </summary>
        public string Rate { get; set; }
    }


    public class ShopSalesTotalGroupByShopItemModel
    {
        /// <summary>
        /// 日期
        /// </summary>
        public string Date { get; set; }
        /// <summary>
        /// 店铺编号
        /// </summary>
        public string ShopNo { get; set; }
        /// <summary>
        /// 店铺名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 店铺销售总金额
        /// </summary>
        public decimal AmountTotal { get; set; }
        /// <summary>
        /// 计算用销售总额 = (店铺销售总金额 - 自主收银金额)
        /// </summary>
        [IgnoreDataMember]
        public decimal CalculateAmountTotal { get { var _t = AmountTotal - AutonomousAmount; return _t == 0 ? 1 : _t; } }
        /// <summary>
        /// 会员销售占比 = 会员销售（实付+优惠）/ (店铺销售总金额 - 自主收银金额)
        /// </summary>
        public string MallCardSalesRate
        {
            get
            {
                if (CenterAmount == 0)
                {
                    if (MallCardSalesAmountTotal == 0)
                    {
                        return "-";
                    }
                    return "100%";
                }
                return (MallCardSalesAmountTotal / CenterAmount).ToString("P2");

            }
        }
        /// <summary>
        /// 店铺销售总金额-同比
        /// </summary>
        public decimal AmountTotalLoop { get; set; }
        /// <summary>
        /// 店铺销售总金额-同比值
        /// </summary>
        public decimal AmountTotalLoopValue { get; set; }
        /// <summary>
        /// 会员消费总金额
        /// </summary>
        public decimal MallCardSalesAmountTotal { get; set; }
        /// <summary>
        /// 会员消费总金额-同比
        /// </summary>
        public decimal MallCardSalesAmountTotalLoop { get; set; }
        /// <summary>
        /// 会员消费总金额-同比值
        /// </summary>
        public decimal MallCardSalesAmountTotalValue { get; set; }
        /// <summary>
        /// 会员消费总金额-环比
        /// </summary>
        public decimal MallCardSalesAmountTotalCircle { get; set; }
        /// <summary>
        /// 会员消费总金额-环比值
        /// </summary>
        public decimal MallCardSalesAmountTotalCircleValue { get; set; }
        /// <summary>
        /// 会员消费总人数
        /// </summary>
        public long MallCardSalesCount { get; set; }
        /// <summary>
        /// 会员销费客单价
        /// </summary>
        public decimal MallCardSalesPrice { get; set; }
        /// <summary>
        /// 会员消费的总单数
        /// </summary>
        public long MallCardSalesOrderCount { get; set; }
        /// <summary>
        /// 会员消费的总单数-环比值
        /// </summary>
        public long MallCardSalesOrderCountCircleValue { get; set; }
        /// <summary>
        /// 各卡级的销售金额及占比
        /// </summary>
        public SortedList<string, ShopSalesTotalGroupByShopMallCardItemModel> MallCardSalesGroupByLevel { get; set; } = new SortedList<string, ShopSalesTotalGroupByShopMallCardItemModel>();
        /// <summary>
        /// 自主收银
        /// </summary>
        public decimal AutonomousAmount { get; set; }
        /// <summary>
        /// 集中收银
        /// </summary>
        public decimal CenterAmount { get; set; }
        /// <summary>
        /// 租借收银
        /// </summary>
        public decimal LeasePosAmount { get; set; }
    }

    public class ShopSalesTotalGroupByShopMallCardItemModel
    {
        /// <summary>
        /// 卡级名称
        /// </summary>
        public string MallCardTitle { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 消费人数
        /// </summary>
        public long Count { get; set; }
        /// <summary>
        /// 各卡级销售占比 = 卡级销售总和（实付+优惠） /(店铺销售总金额 - 自主收银金额)
        /// </summary>
        public string Rate { get; set; }
        /// <summary>
        /// 客单价
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// 销售环比
        /// </summary>
        public decimal Circle { get; set; }
        /// <summary>
        /// 销售环比值
        /// </summary>
        public decimal CircleValue { get; set; }
    }
}