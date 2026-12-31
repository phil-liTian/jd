using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 电子商城 订单明细
    /// <remarks>add by liangyi on 2015/05/29 </remarks>
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderDetail : Repository.IEntity.IAutoIncr<long>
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
        /// 售价（sku的销售价，请勿轻易改变字段定义）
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
        /// 原销售价；没有打折之前的价格
        /// </summary>
        public decimal? OrlSalePrice { get; set; }
        /// <summary>
        /// 原商品的积分：没有折扣之前的积分
        /// </summary>
        public decimal? OrlSalePoint { get; set; }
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
        public ExpensesType ExpensesType { get; set; }

        /// <summary>
        /// 订单类别
        /// </summary>
        public OrderMode OrderMode { get; set; }

        /// <summary>
        /// 明细订单状态
        /// </summary>
        public OrderDetailStatus OrderDetailStatus { get; set; }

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


        /// <summary>
        /// 订单商品所属商场ID
        /// </summary>
        public long SourceMallID { get; set; }

        /// <summary>
        /// 订单商品所属商铺ID
        /// </summary>
        public long SourceShopID { get; set; }

        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; }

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
        public InventoryThirdType InventoryThirdType { get; set; }

        /// <summary>
        ///  商品类别
        /// </summary>
        public ProductPrepaidType ProductPrepaidType { get; set; }

        /// <summary>
        /// 商品所属平台
        /// </summary>
        public ProductPlatformEnum ProductPlatform { get; set; }

        /// <summary>
        /// 订单处理状态
        /// </summary>
        public OrderProcessState OrderProcessState { get; set; }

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

        #region 分销信息
        /// <summary>
        /// 分销人标识 - 用于老版猫管家分销，一般会存入mp后台用户ID
        /// </summary>
        public string DistributionID { get; set; }

        /// <summary>
        /// 分销人编码 - 用于新版分销，会存入分销人信息表中生成的唯一码
        /// 每个mp用户只有一个唯一码，用于不直接将mp用户ID暴露在接口中
        /// </summary>
        public string DistributionNo { get; set; }

        /// <summary>
        /// 分销活动ID
        /// </summary>
        public long DAID { get; set; }

        /// <summary>
        /// 成本价
        /// </summary>
        public decimal? CostPrice { get; set; }

        /// <summary>
        /// 分销直播间号
        /// </summary>
        public string DistributionRoomID { get; set; }
        #endregion



        /// <summary>
        /// 总服务费 目前酒鬼酒寄存服务费
        /// </summary>
        public decimal ServiceFee { get; set; }

        /// <summary>
        /// 服务费 目前酒鬼酒寄存服务费-积分
        /// </summary>
        public decimal ServiceBonus { get; set; }

        /// <summary>
        /// 退服务费 目前酒鬼酒寄存服务费
        /// </summary>
        public decimal BackServiceFee { get; set; }


        /// <summary>
        /// 退服务费 目前酒鬼酒寄存服务费-积分
        /// </summary>
        public decimal BackServiceBonus { get; set; }



        /// <summary>
        /// 原服务费-寄存总费用
        /// </summary>
        public decimal OrlServiceFee { get; set; }


        /// <summary>
        /// 订单明细标识
        /// </summary>
        public string OrderDetailNbr { get; set; } = string.Empty;

        /// <summary>
        /// 订单明细税费金额（单位：元）
        /// </summary>
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public decimal TaxAmount { get; set; } = 0;


        /// <summary>
        /// 打包费
        /// </summary>
        public decimal ParkingFee { get; set; }

        /// <summary>
        /// 退打包费
        /// </summary>
        public decimal BackParkingFee { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public OrderDetail()
        {
            BackQuantity = 0;
            BackPrice = 0;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Mc.Mall.Enum.Status.Normal;

            ExpensesType = ExpensesType.Cash;
            OrderMode = OrderMode.Order;
            OrderDetailStatus = OrderDetailStatus.Normal;

            InventoryThirdType = InventoryThirdType.Mall;
        }

    }
}
