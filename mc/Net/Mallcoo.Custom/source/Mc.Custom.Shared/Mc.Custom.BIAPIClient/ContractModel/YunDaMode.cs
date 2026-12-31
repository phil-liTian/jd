using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BIAPIClient.ContractModel.YunDaMode
{
    public class YunDaModeBIRequest : BIRequest
    {
        public string DateType
        {
            get { return SelectedGroups[0].Value; }
            set { SelectedGroups[0].Value = value; }
        }
        public YunDaModeBIRequest()
        {
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Category = 3,
                Code = "eventTime",
                Type = "date",
                Value = "day"
            });
        }
    }
    /// <summary>
    /// 运达汇-店铺销售总表
    /// </summary>
    public class ShopSalesTotalRequest : YunDaModeBIRequest
    {
        public ShopSalesTotalRequest()
        {
            APIKey = "ShopSalesTotal";
        }
    }
    /// <summary>
    /// 运达汇-店铺销售总表
    /// </summary>
    public class ShopSalesTotalResponse : BIResponse<ShopSalesTotalModel> { }
    /// <summary>
    /// 运达汇-店铺销售总表
    /// </summary>
    public class ShopSalesTotalModel : BITableItemModel
    {
        /// <summary>
        /// 店铺销售的总金额的总和
        /// </summary>
        public decimal total_amount_sum_1001 { get; set; }
        /// <summary>
        /// 店铺销售的会员销售金额占比
        /// </summary>
        public decimal custommeasure256_1001 { get; set; }
    }


    /// <summary>
    /// 运达汇-会员销售总金额总人数
    /// </summary>
    public class MallCardSalesTotalRequest : YunDaModeBIRequest
    {
        public MallCardSalesTotalRequest()
        {
            APIKey = "MallCardSalesTotal";
        }
    }
    /// <summary>
    /// 运达汇-会员销售总金额总人数
    /// </summary>
    public class MallCardSalesTotalResponse : BIResponse<MallCardSalesTotalModel> { }
    /// <summary>
    /// 运达汇-会员销售总金额总人数
    /// </summary>
    public class MallCardSalesTotalModel : BITableItemModel
    {
        ///// <summary>
        ///// CRM会员消费的实付金额的总和
        ///// </summary>
        //public decimal payment_amount_sum_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的订单总金额的总和
        /// </summary>
        public decimal order_total_price_sum_25001{ get; set; }
        /// <summary>
        /// CRM会员消费的总人数
        /// </summary>
        public long distinct_totalcount_25001 { get; set; }
    }


    /// <summary>
    /// 运达汇-会员销售各卡级销售
    /// </summary>
    public class MallCardSalesGroupByLevelRequest : YunDaModeBIRequest
    {
        public MallCardSalesGroupByLevelRequest()
        {
            APIKey = "MallCardSalesGroupByLevel";
        }
    }
    /// <summary>
    /// 运达汇-会员销售各卡级销售
    /// </summary>
    public class MallCardSalesGroupByLevelResponse : BIResponse<MallCardSalesGroupByLevelModel> { }
    /// <summary>
    /// 运达汇-会员销售各卡级销售
    /// </summary>
    public class MallCardSalesGroupByLevelModel : BITableItemModel
    {
        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string _membercard_dim { get; set; }
        ///// <summary>
        ///// CRM会员消费的实付金额的总和
        ///// </summary>
        //public decimal payment_amount_sum_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的订单总金额的总和
        /// </summary>
        public decimal order_total_price_sum_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的总人数
        /// </summary>
        public long distinct_totalcount_25001 { get; set; }
    }

    /// <summary>
    /// 运达汇-集中收银
    /// </summary>
    public class CenterAmountRequest : YunDaModeBIRequest
    {
        public CenterAmountRequest()
        {
            APIKey = "CenterAmount";
        }
    }
    /// <summary>
    /// 运达汇-自主收银
    /// </summary>
    public class AutonomousAmountRequest : YunDaModeBIRequest
    {
        public AutonomousAmountRequest()
        {
            APIKey = "AutonomousAmount";
        }
    }
    /// <summary>
    /// 运达汇-租用收银机
    /// </summary>
    public class LeasePosAmountRequest : YunDaModeBIRequest
    {
        public LeasePosAmountRequest()
        {
            APIKey = "LeasePosAmount";
        }
    }
    /// <summary>
    /// 运达汇-自主、集中收银
    /// </summary>
    public class CenterOrAutonomousAmountModel : BITableItemModel
    {
        /// <summary>
        /// 店铺销售的总金额的总和
        /// </summary>
        public decimal total_amount_sum_1001 { get; set; }
    }


    /// <summary>
    /// 运达汇-店铺销售分店铺-同环比总表
    /// </summary>
    public class ShopSalesTotalGroupByShopRequest : YunDaModeBIRequest
    {
        public ShopSalesTotalGroupByShopRequest()
        {
            APIKey = "ShopSalesTotalGroupByShop";
            HasBIWebData = true;
        }
    }
    /// <summary>
    /// 运达汇-店铺销售分店铺-同环比总表
    /// </summary>
    public class ShopSalesTotalGroupByShopItemModel : BITableItemModel
    {
        /// <summary>
        /// 店铺编号(事件)
        /// </summary>
        public string shop_no_dim { get; set; }
        /// <summary>
        /// 店铺名(店铺)
        /// </summary>
        public string shopname_dim { get; set; }
        /// <summary>
        /// 店铺ID
        /// </summary>
        public string _shop_id_dim { get; set; }
        /// <summary>
        /// 店铺销售的总金额的总和
        /// </summary>
        public decimal total_amount_sum_1001 { get; set; }
        /// <summary>
        /// 店铺销售的总金额的总和-环比
        /// </summary>
        public decimal? total_amount_sum_1001_circle_loop { get; set; }
        /// <summary>
        /// 店铺销售的总金额的总和-环比值
        /// </summary>
        public decimal? total_amount_sum_1001_circle_value { get; set; }
        /// <summary>
        /// 店铺销售的总金额的总和-同比
        /// </summary>
        public decimal? total_amount_sum_1001_loop { get; set; }
        /// <summary>
        /// 店铺销售的总金额的总和-同比值
        /// </summary>
        public decimal? total_amount_sum_1001_value { get; set; }

        /// <summary>
        /// 店铺会员消费的实付金额的总和
        /// </summary>
        public decimal payment_amount_sum_1004 { get; set; }
        ///// <summary>
        ///// 店铺会员消费的实付金额的总和-环比
        ///// </summary>
        //public decimal? payment_amount_sum_1004_circle_loop { get; set; }
        ///// <summary>
        ///// 店铺会员消费的实付金额的总和-环比值
        ///// </summary>
        //public decimal? payment_amount_sum_1004_circle_value { get; set; }
        ///// <summary>
        ///// 店铺会员消费的实付金额的总和-同比
        ///// </summary>
        //public decimal? payment_amount_sum_1004_1001_loop { get; set; }
        ///// <summary>
        ///// 店铺会员消费的实付金额的总和-同比值
        ///// </summary>
        //public decimal? payment_amount_sum_1004_value { get; set; }

        ///// <summary>
        ///// 店铺会员消费的会员销售金额占比
        ///// </summary>
        //public decimal custommeasure256_1004 { get; set; }
        ///// <summary>
        ///// 店铺会员消费的会员销售金额占比-环比
        ///// </summary>
        //public decimal? custommeasure256_1004_circle_loop { get; set; }
        ///// <summary>
        ///// 店铺会员消费的会员销售金额占比-环比值
        ///// </summary>
        //public decimal? custommeasure256_1004_circle_value { get; set; }
        ///// <summary>
        ///// 店铺会员消费的会员销售金额占比-同比
        ///// </summary>
        //public decimal? custommeasure256_1004_loop { get; set; }
        ///// <summary>
        ///// 店铺会员消费的会员销售金额占比-同比值
        ///// </summary>
        //public decimal? custommeasure256_1004_value { get; set; }
    }

    /// <summary>
    /// 运达汇-会员消费总表-按店铺
    /// </summary>
    public class MallCardSalesGroupByShopRequest : YunDaModeBIRequest
    {
        public MallCardSalesGroupByShopRequest()
        {
            APIKey = "MallCardSalesGroupByShop";
            HasBIWebData = true;
        }
    }
    /// <summary>
    /// 运达汇-会员消费总表-按店铺
    /// </summary>
    public class MallCardSalesGroupByShopItemModel : BITableItemModel
    {
        /// <summary>
        /// 店铺编号(事件)
        /// </summary>
        public string shop_no_dim { get; set; }
        /// <summary>
        /// 店铺名(扩展)
        /// </summary>
        public string shop_shopname_dim { get; set; }
        /// <summary>
        /// 导入来源
        /// </summary>
        public string import_source_dim { get; set; }
        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string _membercard_dim { get; set; }
        ///// <summary>
        ///// CRM会员消费的实付金额的总和
        ///// </summary>
        //public decimal payment_amount_sum_25001 { get; set; }
        ///// <summary>
        ///// CRM会员消费的实付金额的总和-环比
        ///// </summary>
        //public decimal? payment_amount_sum_25001_circle_loop { get; set; }
        ///// <summary>
        ///// CRM会员消费的实付金额的总和-环比值
        ///// </summary>
        //public decimal? payment_amount_sum_25001_circle_value { get; set; }
        /// <summary>
        /// CRM会员消费的订单总金额的总和
        /// </summary>
        public decimal order_total_price_sum_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的订单总金额的总和-同比
        /// </summary>
        public decimal? order_total_price_sum_25001_loop { get; set; }
        /// <summary>
        /// CRM会员消费的订单总金额的总和-同比值
        /// </summary>
        public decimal? order_total_price_sum_25001_value { get; set; }
        /// <summary>
        /// CRM会员消费的订单总金额的总和-环比
        /// </summary>
        public decimal? order_total_price_sum_25001_circle_loop { get; set; }
        /// <summary>
        /// CRM会员消费的订单总金额的总和-环比值
        /// </summary>
        public decimal? order_total_price_sum_25001_circle_value { get; set; }
        /// <summary>
        /// CRM会员消费的总人数
        /// </summary>
        public long distinct_totalcount_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的总人数-同比
        /// </summary>
        public decimal? distinct_totalcount_25001_loop { get; set; }
        /// <summary>
        /// CRM会员消费的总人数-同比值
        /// </summary>
        public decimal? distinct_totalcount_25001_value { get; set; }
        /// <summary>
        /// CRM会员消费的总人数-环比
        /// </summary>
        public decimal? distinct_totalcount_25001_circle_loop { get; set; }
        /// <summary>
        /// CRM会员消费的总人数-环比值
        /// </summary>
        public decimal? distinct_totalcount_25001_circle_value { get; set; }

        /// <summary>
        /// CRM会员消费的会员客单价
        /// </summary>
        public decimal custommeasure51_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的会员客单价-同比
        /// </summary>
        public decimal? custommeasure51_25001_loop { get; set; }
        /// <summary>
        /// CRM会员消费的会员客单价-同比值
        /// </summary>
        public decimal? custommeasure51_25001_value { get; set; }
        /// <summary>
        /// CRM会员消费的会员客单价-环比
        /// </summary>
        public decimal? custommeasure51_25001_circle_loop { get; set; }
        /// <summary>
        /// CRM会员消费的会员客单价-环比值
        /// </summary>
        public decimal? custommeasure51_25001_circle_value { get; set; }
        /// <summary>
        /// CRM会员消费的总次数排除退货的总和
        /// </summary>
        public long order_product_amount_sum_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的总次数排除退货的总和-同比
        /// </summary>
        public decimal? order_product_amount_sum_25001_loop { get; set; }
        /// <summary>
        /// CRM会员消费的总次数排除退货的总和-同比值
        /// </summary>
        public long order_product_amount_sum_25001_value { get; set; }
        /// <summary>
        /// CRM会员消费的总次数排除退货的总和-环比
        /// </summary>
        public decimal? order_product_amount_sum_25001_circle_loop { get; set; }
        /// <summary>
        /// CRM会员消费的总次数排除退货的总和-环比值
        /// </summary>
        public long order_product_amount_sum_25001_circle_value { get; set; }
    }
    /// <summary>
    /// 运达汇-会员消费总表-按店铺及会员卡
    /// </summary>
    public class MallCardSalesGroupByShopAndLevelRequest : YunDaModeBIRequest
    {
        public MallCardSalesGroupByShopAndLevelRequest()
        {
            APIKey = "MallCardSalesGroupByShopAndLevel";
            HasBIWebData = true;
        }
    }
    /// <summary>
    /// 运达汇-会员消费总表-按店铺及会员卡
    /// </summary>
    public class MallCardSalesGroupByShopAndLevelItemModel : BITableItemModel
    {
        /// <summary>
        /// 店铺编号(事件)
        /// </summary>
        public string shop_no_dim { get; set; }
        /// <summary>
        /// 店铺名(扩展)
        /// </summary>
        public string shop_shopname_dim { get; set; }
        /// <summary>
        /// 导入来源
        /// </summary>
        public string import_source_dim { get; set; }
        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string _membercard_dim { get; set; }
        ///// <summary>
        ///// CRM会员消费的实付金额的总和
        ///// </summary>
        //public decimal payment_amount_sum_25001 { get; set; }
        ///// <summary>
        ///// CRM会员消费的实付金额的总和-环比
        ///// </summary>
        //public decimal? payment_amount_sum_25001_loop { get; set; }
        ///// <summary>
        ///// CRM会员消费的实付金额的总和-环比值
        ///// </summary>
        //public decimal? payment_amount_sum_25001_value { get; set; }
        /// <summary>
        /// CRM会员消费的订单总金额的总和
        /// </summary>
        public decimal order_total_price_sum_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的订单总金额的总和-环比
        /// </summary>
        public decimal? order_total_price_sum_25001_loop { get; set; }
        /// <summary>
        /// CRM会员消费的订单总金额的总和-环比值
        /// </summary>
        public decimal? order_total_price_sum_25001_value { get; set; }
        /// <summary>
        /// CRM会员消费的总人数
        /// </summary>
        public long distinct_totalcount_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的总人数-环比值
        /// </summary>
        public decimal? distinct_totalcount_25001_value { get; set; }
        /// <summary>
        /// CRM会员消费的总人数-环比
        /// </summary>
        public decimal? distinct_totalcount_25001_loop { get; set; }

        /// <summary>
        /// CRM会员消费的会员客单价
        /// </summary>
        public decimal custommeasure51_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的会员客单价-环比值
        /// </summary>
        public decimal? custommeasure51_25001_value { get; set; }
        /// <summary>
        /// CRM会员消费的会员客单价-环比
        /// </summary>
        public decimal? custommeasure51_25001_loop { get; set; }
    }
    /// <summary>
    /// 运达汇-会员消费总表-集中收银
    /// </summary>
    public class CenterAmountGroupByShopRequest : YunDaModeBIRequest
    {
        public CenterAmountGroupByShopRequest()
        {
            APIKey = "CenterAmount";
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "_shop_id",
                Type = "string",
            });
        }
    }
    /// <summary>
    /// 运达汇-会员消费总表-自主收银
    /// </summary>
    public class AutonomousAmountGroupByShopRequest : YunDaModeBIRequest
    {
        public AutonomousAmountGroupByShopRequest()
        {
            APIKey = "AutonomousAmount";
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "_shop_id",
                Type = "string",
            });
        }
    }
    /// <summary>
    /// 运达汇-租用设备收银-租用收银机
    /// </summary>
    public class LeasePosAmountGroupByShopRequest : YunDaModeBIRequest
    {
        public LeasePosAmountGroupByShopRequest()
        {
            APIKey = "LeasePosAmount";
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "_shop_id",
                Type = "string",
            });
        }
    }
    /// <summary>
    /// 运达汇-自主、集中收银
    /// </summary>
    public class CenterOrAutonomousAmountGroupByShopModel : BITableItemModel
    {
        /// <summary>
        /// 店铺ID
        /// </summary>
        public string _shop_id_dim { get; set; }
        /// <summary>
        /// 店铺销售的总金额的总和
        /// </summary>
        public decimal total_amount_sum_1001 { get; set; }
    }
}
