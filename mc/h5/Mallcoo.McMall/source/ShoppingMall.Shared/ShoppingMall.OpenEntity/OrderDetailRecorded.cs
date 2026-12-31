using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using ShoppingMall.Enum;

namespace ShoppingMall.OpenEntity
{
    /// <summary>
    /// 电子商城 订单明细
    /// <remarks>add by liangyi on 2015/05/29 </remarks>
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderDetailRecorded
    {
        /// <summary>
        /// 订单详情ID
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单交易流水号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 下单人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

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
        /// 销售价；Price(售价) - DiscountPrice(折扣单价)
        /// </summary>
        public decimal SalePrice { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 小计1；SalePrice(销售价) x Quantity(购买数量)
        /// </summary>
        public decimal SubTotalPrice { get; set; }

        /// <summary>
        /// 退款数量
        /// </summary>
        public int BackQuantity { get; set; }

        /// <summary>
        /// 退款金额；SalePrice(销售价) × BackQuantity(退款数量)
        /// </summary>
        public double BackPrice { get; set; }

        /// <summary>
        /// 客户备注
        /// </summary>
        public string ClientRemark { get; set; }

        /// <summary>
        /// 计费方式
        /// 1.现金
        /// </summary>
        public ExpensesType ExpensesType { get; set; }

        /// <summary>
        /// 订单类别
        /// 1.下单
        /// 2.退单
        /// </summary>
        public OrderMode OrderMode { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        ///  商品类别
        /// </summary>
        public ProductPrepaidType ProductPrepaidType { get; set; }

        /// <summary>
        /// 商品备注字段1
        /// </summary>
        public string ProductRemark1 { get; set; }

        /// <summary>
        /// 商品备注字段2
        /// </summary>
        public string ProductRemark2 { get; set; }

        #region other
        
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public OrderDetailRecorded()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;

            ExpensesType = ExpensesType.Cash;
            OrderMode = OrderMode.Order;
        }

    }
}
