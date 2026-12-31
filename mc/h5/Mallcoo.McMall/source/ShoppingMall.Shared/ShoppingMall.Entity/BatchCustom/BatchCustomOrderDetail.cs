using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.BatchCustom
{
    /// <summary>
    /// 批量定制单明细
    /// </summary>
    [Table("batch_custom_order_detail")]
    public class BatchCustomOrderDetail : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        [Column("mall_id")]
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        [Column("shop_id")]
        public long ShopID { get; set; }

        /// <summary>
        /// 订单明细标识
        /// </summary>
        [Column("od_nbr")]
        public string OrderDetailNbr { get; set; } = string.Empty;

        /// <summary>
        ///批量定制单ID
        /// </summary>
        [Column("bc_oid")]
        public long BCOrderID { get; set; }

        /// <summary>
        ///批量定制单编号
        /// </summary>
        [Column("bc_nbr")]
        public string BCOrderNo { get; set; }

        /// <summary>
        /// 总下单数量
        /// </summary>
        [Column("quantity")]
        public int Quantity { get; set; }

        /// <summary>
        /// 剩余待数量(每次批量地址时扣减，不得小于0)
        /// </summary>
        [Column("remain_quantity")]
        public int RemainQuantity { get; set; }


        #region 商品信息
        /// <summary>
        /// 商品ID
        /// </summary>
        [Column("product_id")]
        public long ProductID { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        [Column("product_code")]
        public string ProductCode { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        [Column("product_name")]
        public string ProductName { get; set; }

        /// <summary>
        /// 商品Sku编码
        /// </summary>
        [Column("product_spec_code")]
        public string ProductSpecCode { get; set; }

        /// <summary>
        /// 属性Ids | 2,3
        /// </summary>
        [Column("property_ids")]
        public string PropertyIds { get; set; }

        /// <summary>
        /// 属性名称 | 颜色,尺码
        /// </summary>
        [Column("property_names")]
        public string PropertyNames { get; set; }

        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        [Column("property_value_ids")]
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        [Column("property_value_names")]
        public string PropertyValueNames { get; set; }

        #endregion

        #region sku价格信息

        /// <summary>
        /// 市场价 = sku.MarketPrice
        /// </summary>
        [Column("market_price")]
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 销售价 = sku.SumPrice
        /// </summary>
        [Column("sum_price")]
        public decimal SumPrice { get; set; }

        /// <summary>
        ///  应支付金额  = sku.Price, 对应到OrderDetail表上的OrlSalePrice
        /// </summary>
        [Column("price")]
        public decimal Price { get; set; }

        /// <summary>
        /// 应支付积分=sku.Point, 对应到OrderDetail表上的OrlSalePoint
        /// </summary>
        [Column("point")]
        public decimal Point { get; set; }

        /// <summary>
        /// 成本价 =sku.CostPrice
        /// </summary>
        [Column("cost_price")]
        public decimal? CostPrice { get; set; }

        #endregion

        #region 销售金额信息

        /// <summary>
        /// 销售价；最终售卖的单价
        /// </summary>
        [Column("sale_price")]
        public decimal SalePrice { get; set; }

        /// <summary>
        /// 销售积分：最终售卖的积分
        /// </summary>
        [Column("sale_points")]
        public decimal SalePoint { get; set; }

        /// <summary>
        /// 小计1；SalePrice(销售价) x Quantity(购买数量)
        /// </summary>
        [Column("sub_total_price")]
        public decimal  SubTotalPrice { get; set; }

        /// <summary>
        /// 小计总抵扣积分；SalePoint(抵扣积分) x Quantity(购买数量)
        /// </summary>
        [Column("sub_total_points")]
        public decimal SubTotalPoints { get; set; }

        /// <summary>
        /// 小计2；SubTotalPrice(小计) - BackPrice(退款金额)
        /// </summary>
        [Column("sub_total_price2")]
        public decimal SubTotalPrice2 { get; set; }

        /// <summary>
        /// 已定制金额
        /// </summary>
        [Column("custom_total_price")]
        public decimal CustomTotalPrice { get; set; }

        /// <summary>
        /// 小计总折扣积分2；小计总抵扣积分1(SubTotalPoints) - BackPoints(退还抵扣积分)
        /// </summary>
        [Column("sub_total_points2")]
        public decimal SubTotalPoints2 { get; set; }

        /// <summary>
        /// 已定制积分
        /// </summary>
        [Column("custom_total_points")]
        public decimal CustomTotalPoints { get; set; }

        /// <summary>
        /// 退款数量
        /// </summary>
        [Column("back_quantity")]
        public int BackQuantity { get; set; }

        /// <summary>
        /// 退款金额；SalePrice(销售价) × BackQuantity(退款数量)
        /// </summary>
        [Column("back_price")]
        public decimal BackPrice { get; set; }

        /// <summary>
        /// 退还兑换积分；SalePoint(单品抵扣积分) × BackQuantity(退款数量)
        /// </summary>
        [Column("back_points")]
        public decimal BackPoints { get; set; }

        #endregion

        /// <summary>
        /// 状态
        /// </summary>
        [Column("status")]
        public Mallcoo.Lib.Enum.Status Status { get; set; }


        /// <summary>
        /// 创建时间
        /// </summary>
        [Column("create_time")]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Column("update_time")]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        [Column("creator_id")]
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Column("creator")]
        public string Creator { get; set; }
        /// <summary>
        /// 更新者ID
        /// </summary>
        [Column("updator_id")]
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新者姓名
        /// </summary>
        [Column("updator")]
        public string Updator { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public BatchCustomOrderDetail()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Mallcoo.Lib.Enum.Status.Normal;
        }

    }
}
