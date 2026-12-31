using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.ShoppingMall
{
    /// <summary>
    /// 云泰积分商城销售记录
    /// </summary>
    public class YTShoppingMallSaleDataResponse : ResponseModel<List<YTShoppingMallOrderModel>>
    {
    }
    /// <summary>
    /// 订单信息
    /// </summary>
    public class YTShoppingMallOrderModel
    {
        /// <summary>
        /// 订单号（主键）对应订单编号，如果是退款则取退款表的主键（refundNO字段）
        /// </summary>
        public string orderNo { get; set; }
        /// <summary>
        /// 日期 YYYY-MM-DD
        /// </summary>
        public string saleDate { get; set; }
        /// <summary>
        /// 时间 HH24:mm:ss
        /// </summary>
        public string saleTime { get; set; }
        /// <summary>
        /// 项目编号（项目编号和名称使用云泰的）
        /// </summary>
        public string storeNo { get; set; }
        /// <summary>
        /// 项目名称
        /// </summary>
        public string storeName { get; set; }
        /// <summary>
        /// 销售类型（销售、退货）
        /// </summary>
        public string saleType { get; set; }
        /// <summary>
        /// 销售金额，与商品销售金额之和、支付方式金额之和一致。
        /// </summary>
        public decimal amount { get; set; }
        /// <summary>
        /// 会员账号
        /// </summary>
        public decimal vipId { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string vipCard { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public List<YTShoppingMallPaymentModel> pay_info { get; set; }
        /// <summary>
        /// 销售商品
        /// </summary>
        public List<YTShoppingMallGoodsModel> goods_info { get; set; }
        /// <summary>
        /// 原订单号（销售状态退货时使用）
        /// </summary>
        public string originalOrderNo { get; set; }
        /// <summary>
        /// 订单运费
        /// </summary>
        public decimal freight { get; set; }
        /// <summary>
        /// 顾客支付运费
        /// </summary>
        public decimal freightPaid { get; set; }
        /// <summary>
        /// 云泰垫付运费-对应字段暂为（京东运费）
        /// </summary>
        public decimal freightYt { get; set; }

    }
    /// <summary>
    /// 支付信息
    /// </summary>
    public class YTShoppingMallPaymentModel
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string orderNo { get; set; }
        /// <summary>
        /// 大支付方式ID  
        /// 积分支付：E0
        /// 微信支付：C0
        /// </summary>
        public string payCode { get; set; }
        /// <summary>
        /// 小支付方式ID
        /// 积分支付：13
        /// 微信支付：27
        /// </summary>
        public string payCodeB { get; set; }
        /// <summary>
        /// 支付方式名称
        /// </summary>
        public string payName { get; set; }
        /// <summary>
        /// 金额（如果是积分支付，则为积分抵扣的等额金额）
        /// </summary>
        public decimal payAmount { get; set; }
        /// <summary>
        /// 积分（积分支付，实际使用的积分）
        /// </summary>
        public decimal payIntegral { get; set; }
        /// <summary>
        /// 支付日期 yyyy-mm-dd
        /// </summary>
        public string payDate { get; set; }
        /// <summary>
        /// 支付时间 hh24:mi:ss
        /// </summary>
        public string payTime { get; set; }
        /// <summary>
        /// 支付方式流水，如京东支付流水、券号、支付宝流水（第三方单号）
        /// </summary>
        public string payOrderNo { get; set; }
        /// <summary>
        /// 支付行号，从1开始（多个支付方式的时候，表示多个支付方式的顺序，如微信支付为1，积分支付为2）
        /// </summary>
        public int rowNum { get; set; }
    }
    /// <summary>
    /// 商品信息
    /// </summary>
    public class YTShoppingMallGoodsModel
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string orderNo { get; set; }
        /// <summary>
        /// 合同号
        /// </summary>
        public string contractId { get; set; }
        /// <summary>
        /// 品牌ID（没有，默认填0）
        /// </summary>
        public decimal brandId { get; set; }
        /// <summary>
        /// 品牌名称（店铺名称）
        /// </summary>
        public string brandName { get; set; }
        /// <summary>
        /// 销售编码（商品编码）
        /// </summary>
        public string saleCode { get; set; }
        /// <summary>
        /// 原销售价(单个商品）
        /// </summary>
        public decimal salePrice { get; set; }
        /// <summary>
        /// 销售数量
        /// </summary>
        public int saleQuantity { get; set; }
        /// <summary>
        /// 折扣金额
        /// </summary>
        public decimal saleDiscount { get; set; }
        /// <summary>
        /// 收券金额 按商品价格占比计算
        /// </summary>
        public decimal reciveCoupon { get; set; }
        /// <summary>
        /// 实付金额=salePrice* saleQuantity-saleDiscount-reciveCoupon
        /// </summary>
        public decimal saleAmount
        {
            get
            {
                return salePrice * saleQuantity - saleDiscount - reciveCoupon;
            }
        }
        /// <summary>
        /// 送券金额 按商品价格占比计算
        /// </summary>
        public decimal sendCoupon { get; set; }
    }
}
