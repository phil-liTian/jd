using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.ShoppingMall
{
    public class OrderDetail
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单交易ID（支付用）
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 订单交易流水号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 源订单明细(OrderDetail)ID（退单用到）
        /// </summary>
        public long SourceOrderDetailID { get; set; }

        /// <summary>
        /// 下单人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品Sku编码
        /// </summary>
        public string ProductSpecCode { get; set; }

        /// <summary>
        /// 属性Ids | 2,3
        /// </summary>
        public string PropertyIds { get; set; }

        /// <summary>
        /// 属性名称 | 颜色,尺码
        /// </summary>
        public string PropertyNames { get; set; }

        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 会员号
        /// </summary>
        public string VipCode { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 售价（sku的总金额）
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 单售卖折扣率
        /// </summary>
        public double DiscountRate { get; set; }

        /// <summary>
        /// 单售卖折扣价(通过某些优惠活动，打折掉的金额)
        /// </summary>
        public decimal DiscountPrice { get; set; }

        /// <summary>
        /// 单售卖折扣积分(通过某些优惠活动，打折掉的积分)
        /// </summary>
        public decimal DiscountPoints { get; set; }

        /// <summary>
        /// 销售价；最终售卖的单价
        /// </summary>
        public decimal SalePrice { get; set; }

        /// <summary>
        /// 销售积分：最终售卖的积分
        /// </summary>
        public decimal Points { get; set; }

        ///// <summary>
        ///// 单品积分抵扣金额
        ///// </summary>
        //public decimal PointsDeductionPrice { get; set; }

        ///// <summary>
        ///// 销售价2；SalePrice(销售价) - PointsDeductionPrice(单品积分抵扣金额)
        ///// </summary>
        //public decimal SalePrice2 { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int Quantity { get; set; }

        ///// <summary>
        ///// 卖家折扣金额(在买家未支付前由卖家修改订单价格时产生)
        ///// </summary>
        //public decimal SellerDiscountPrice { get; set; }

        /// <summary>
        /// 小计1；SalePrice(销售价) x Quantity(购买数量)
        /// </summary>
        public decimal SubTotalPrice { get; set; }

        /// <summary>
        /// 小计总抵扣积分；Points(抵扣积分) x Quantity(购买数量)
        /// </summary>
        public decimal SubTotalPoints { get; set; }

        /// <summary>
        /// 小计2；SubTotalPrice(小计) - BackPrice(退款金额)
        /// </summary>
        public double SubTotalPrice2 { get; set; }

        /// <summary>
        /// 小计总折扣积分2；小计总抵扣积分1(SubTotalPoints) - BackPoints(退还抵扣积分)
        /// </summary>
        public double SubTotalPoints2 { get; set; }

        ///// <summary>
        ///// 小计总积分抵扣金额；PointsDeductionPrice(积分抵扣金额）x Quantity（购买数量)
        ///// </summary>
        //public decimal SubTotalPointsDeductionPrice { get; set; }

        ///// <summary>
        ///// 小计2；SubTotalPrice(小计1) - SellerDiscountPrice(卖家折扣金额) - SubTotalPointsDeductionPrice(小计总积分抵扣金额)
        ///// </summary>
        //public decimal SubTotalPrice2 { get; set; }

        /// <summary>
        /// 退款数量
        /// </summary>
        public int BackQuantity { get; set; }

        /// <summary>
        /// 退款金额；SalePrice(销售价) × BackQuantity(退款数量)
        /// </summary>
        public double BackPrice { get; set; }

        /// <summary>
        /// 退还兑换积分；Points(单品抵扣积分) × BackQuantity(退款数量)
        /// </summary>
        public double BackPoints { get; set; }

        /// <summary>
        /// 客户备注
        /// </summary>
        public string ClientRemark { get; set; }

        /// <summary>
        /// 计费方式
        /// </summary>
        public int ExpensesType { get; set; }

        /// <summary>
        /// 订单类别
        /// </summary>
        public int OrderMode { get; set; }

        /// <summary>
        /// 明细订单状态
        /// </summary>
        public int OrderDetailStatus { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户第三方编码
        /// </summary>
        public string ShopCode { get; set; }

        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人姓名
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        #endregion

        /// <summary>
        /// 第三方接口类型（废弃）
        /// </summary>
        public int InventoryThirdType { get; set; }

        /// <summary>
        ///  商品类别
        /// </summary>
        public int ProductPrepaidType { get; set; }

        /// <summary>
        /// 订单处理状态
        /// </summary>
        public int OrderProcessState { get; set; }

        /// <summary>
        /// 商品备用字段1
        /// </summary>
        public string ProductRemark1 { get; set; }

        /// <summary>
        /// 商品备用字段2
        /// </summary>
        public string ProductRemark2 { get; set; }

        /// <summary>
        /// 是否已退款
        /// </summary>
        public bool IsRefund { get; set; }

        /// <summary>
        /// 是否退款中    
        /// true： 不可以退款
        /// false: 可以退款
        /// </summary>
        public bool IsRefunding { get; set; }

        /// <summary>
        /// 是否全额退款
        /// </summary>
        public bool IsAllRefund { get; set; }
    }
}
