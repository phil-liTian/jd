using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ShoppingService.Order
{
    public class OrderRequest: BaseRequest
    {
        public long MallID { get; set; }
        
        public long ShopID { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        public long ChannelID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 最低价格
        /// </summary>
        public decimal ProductLPrice { get; set; }

        /// <summary>
        /// 最高价格
        /// </summary>
        public decimal ProductHPrice { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 订单状态 1|未支付 2|已支付 3|已受理 4|已发货 8|成功交易订单 10|交易关闭 96|待发货订单查询 97|待处理订单查询
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 订单支付状态
        /// </summary>
        public OrderPayStatus? OrderPayStatus { get; set; }

        /// <summary>
        /// 内部支付方式
        /// </summary>
        public int OwnPayType { get; set; }

        /// <summary>
        /// 退款状态（1：退款中、2：已退款（部分/全部），3：非退款，4：不处于退款中且未全部退款的订单）
        /// </summary>
        public int? ReturnStatus { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单ID集合
        /// </summary>
        public List<long> OrderIds { get; set; }

        /// <summary>
        /// 关键字
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }
        

        #region 收货时间
        /// <summary>
        /// 确认收货时间[开始]
        /// </summary>
        public DateTime? ReceiptTimeStart { get; set; }

        /// <summary>
        /// 确认收货时间[结束]
        /// </summary>
        public DateTime? ReceiptTimeEnd { get; set; }
        #endregion
        
        /// <summary>
        /// 订单层级类别（0：全部，1：公共库商品订单，2：商场自建商品订单）
        /// </summary>
        public int OrderLevel { get; set; }

        public OrderRequest()
        {
            this.PageSize = 10;
        }

    }

    public class OrderResponse
    {
        public List<OrderSModel> OrderSModels { get; set; }

        public int OrderCount { get; set; }

        public OrderResponse()
        {
            this.OrderSModels = new List<OrderSModel>();
        }
    }

    /// <summary>
    /// 单个订单明细
    /// </summary>
    public class OrderSModel
    {
        public OrderItem OrderItem { get; set; }

        public List<OrderDetailItem> OrderDetailItems { get; set; }

        public List<OrderPromotionDetailItem> OrderPromotionDetailItems { get; set; }

        public List<ReturnOrderItem> ReturnOrderItems { get; set; }
        
        public OrderSModel()
        {
            this.OrderDetailItems = new List<OrderDetailItem>();
            this.OrderPromotionDetailItems = new List<OrderPromotionDetailItem>();
            this.ReturnOrderItems = new List<ReturnOrderItem>();
        }
    }

    public class OrderItem
    {
        #region 继承于Order表的字段信息

        #region 基础信息

        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 订单流水号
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
        /// 渠道ID，因为订单按渠道拆单了，所有每个订单都仅存在唯一渠道
        /// </summary>
        public long ChannelID { get; set; }

        #endregion

        #region 下单用户基本信息
        /// <summary>
        ///下单人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 下单人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 下单人会员卡卡号
        /// </summary>
        public string CardNo { get; set; }
        #endregion

        #region 收货信息

        /// <summary>
        /// 配送方式
        /// </summary>
        public TransportFormType TransportFormType { get; set; }

        /// <summary>
        /// 发货方式
        /// </summary>
        public DeliverType DeliverType { get; set; }

        /// <summary>
        /// 发货人地址
        /// </summary>
        public string SendAddress { get; set; }

        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string ReceiverPhone { get; set; }

        /// <summary>
        /// 所属省id
        /// </summary>
        public int ProvinceID { get; set; }

        /// <summary>
        /// 所属省份名称
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所属城市ID
        /// </summary>
        public int CityID { get; set; }

        /// <summary>
        /// 所属城市名称
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所属街区ID
        /// </summary>
        public int DistrictID { get; set; }

        /// <summary>
        /// 所属街区名称
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// 乡镇、街道ID
        /// </summary>
        public int TownID { get; set; }

        /// <summary>
        /// 乡镇、街道名称
        /// </summary>
        public string Town { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        public string ReceiveAddress { get; set; }

        #endregion

        #region 支付类型
        /// <summary>
        /// 支付方式id（支付宝、微信、平安付、……）
        /// 当只使用积分抵扣时，此列为 0(NoSelect)
        /// </summary>
        public int PayType { get; set; }

        #endregion

        #region 金额、积分、运费

        /// <summary>
        /// 整单积分抵扣金额
        /// </summary>
        public decimal OrderPointsDeductionPrice { get; set; }

        /// <summary>
        /// 商品总销售金额(由orderDetail.SubTotalPrice汇总),未包含运费PostFee
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 总抵扣积分(由orderDetail.SubTotalPoints汇总),未包含运费PostFeeToBonus
        /// </summary>
        public decimal TotalPoints { get; set; }

        /// <summary>
        /// 总优惠金额（由orderDetail.DiscountPrice * orderDetail.Quantity汇总）
        /// </summary>
        public decimal TotalDiscountPrice { get; set; }

        /// <summary>
        /// 总优惠积分（由orderDetail.DiscountPoints * orderDetail.Quantity汇总）
        /// </summary>
        public decimal TotalDiscountPoints { get; set; }

        /// <summary>
        /// 运费
        /// </summary>
        public decimal PostFee { get; set; }

        /// <summary>
        /// 京东速配运费/第三方运费 取值与第三方运费查询接口
        /// </summary>
        public decimal JDSendPostFee { get; set; }

        /// <summary>
        /// 运费转换成积分
        /// </summary>
        public decimal? PostFeeToBonus { get; set; }

        /// <summary>
        /// 商品总销售金额((商品总销售金额(TotalPrice) - 退款金额(BackTotalPrice))
        /// </summary>
        public decimal TotalPrice2 { get; set; }

        /// <summary>
        /// 退单金额(由orderDetail.BackPrice汇总)
        /// </summary>
        public decimal BackTotalPrice { get; set; }

        /// <summary>
        /// 商品总销售金额3(商品总销售金额2(TotalPrice2) + 运费(PostFee))
        /// </summary>
        public decimal TotalPrice3 { get; set; }

        /// <summary>
        /// 商品退还积分(由orderDetail.BackPoints汇总)
        /// </summary>
        public decimal BackTotalPoints { get; set; }

        /// <summary>
        /// 总抵扣积分2(总抵扣积分(TotalPoints) - 总退还积分(BackTotalPoints))
        /// </summary>
        public decimal TotalPoints2 { get; set; }

        /// <summary>
        /// 总抵扣积分3(总抵扣积分(TotalPoints2) + 运费转换积分(PostFeeToBonus))
        /// </summary>
        public decimal? TotalPoints3 { get; set; }

        #endregion

        #region 状态

        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStatus OrderStatus { get; set; }
        
        
        /// <summary>
        /// 订单支付状态
        /// </summary>
        public OrderPayStatus OrderPayStatus { get; set; }

        /// <summary>
        /// 物流状态
        /// </summary>
        public LogisticsStatus LogisticsStatus { get; set; }
        
        /// <summary>
        /// 订单处理状态
        /// </summary>
        public OrderProcessState OrderProcessState { get; set; }
        
        #endregion

        #region 时间

        /// <summary>
        /// 收货时间
        /// </summary>
        public DateTime? ReceiptTime { get; set; }

        /// <summary>
        /// 付款时间
        /// </summary>
        public DateTime? PayTime { get; set; }

        /// <summary>
        /// 发货时间
        /// </summary>
        public DateTime? ShipTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        #endregion

        #endregion

        #region 冗余信息
        
        /// <summary>
        /// 支付订单编号
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        /// 第三方单号
        /// </summary>
        public string TransactionID { get; set; }
        
        #endregion
    }

    /// <summary>
    /// 退单信息
    /// </summary>
    public class ReturnOrderItem
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单明细ID
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 退单订单明细ID
        /// </summary>
        public long ReturnOrderDetailID { get; set; }

        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundNo { get; set; }

        /// <summary>
        /// 第三方退款单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        ///  退款金额
        /// </summary>
        public decimal ReturnAmount { get; set; }

        /// <summary>
        /// 退还积分
        /// </summary>
        public decimal ReturnBonus { get; set; }

        /// <summary>
        /// 申请退款时间
        /// </summary>
        public DateTime ApplyReturnTime { get; set; }

        /// <summary>
        /// 审核退款时间
        /// </summary>
        public DateTime? CheckReturnTime { get; set; }

        /// <summary>
        /// 用户退货时间
        /// </summary>
        public DateTime? UserDeliveryTime { get; set; }

        /// <summary>
        /// 退款完成时间
        /// </summary>
        public DateTime? ReturnedTime { get; set; }

        /// <summary>
        /// 用户取消退款时间
        /// </summary>
        public DateTime? UserCancelTime { get; set; }
        
        /// <summary>
        /// 退单状态
        /// </summary>
        public ReturnOrderStatus ReturnOrderStatus { get; set; }


        /// <summary>
        /// 支付方式id（支付宝、微信、平安付、……）
        /// 当只使用积分抵扣时，此列为 0(NoSelect)
        /// </summary>
        public int PayType { get; set; }

        /// <summary>
        /// 订单支付时间
        /// </summary>
        public DateTime PayTime { get; set; }


        /// <summary>
        /// 退款说明
        /// </summary>
        public string ReturnNote { get; set; }

        /// <summary>
        /// 退款原因
        /// </summary>
        public string ReturnReason { get; set; }
    }

    /// <summary>
    /// 订单明细
    /// </summary>
    public class OrderDetailItem
    {
        #region 继承于OrderDetail的字段信息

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
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 售价（sku的总金额）
        /// </summary>
        public decimal Price { get; set; }

        // <summary>
        /// 成本价
        /// </summary>
        public decimal? CostPrice { get; set; }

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

        /// <summary>
        /// 购买数量
        /// </summary>
        public int Quantity { get; set; }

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
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        #endregion

        #region 部分冗余信息

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 渠道名称
        /// </summary>
        public string ChannelName { get; set; }

        #endregion

        /// <summary>
        /// 商品备用字段1
        /// </summary>
        public string Remark1 { get; set; }
        /// <summary>
        /// 商品备用字段2
        /// </summary>
        public string Remark2 { get; set; }


        /// <summary>
        /// 积分抵扣金额
        /// </summary>
        public decimal PointsDeductionPrice { get; set; }
    }

    /// <summary>
    /// 优惠明细
    /// </summary>
    public class OrderPromotionDetailItem
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///原订单ID
        /// </summary>
        public long OrderID { get; set; }
        
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单详情Id
        /// </summary>
        public long OrderDetailId { get; set; }
        
        /// <summary>
        ///  优惠项信息
        /// </summary>
        public List<PromotionDetailItem> PromotionItems { get; set; }
    }

    /// <summary>
    /// 优惠项信息
    /// </summary>
    public class PromotionDetailItem
    {
        /// <summary>
        /// 券中心 券Id
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public PromotionType Type { get; set; }

        /// <summary>
        /// 原始优惠金额
        /// </summary>
        public decimal PromotionPrice { get; set; }

        /// <summary>
        /// 原始优惠积分
        /// </summary>
        public decimal PromotionPoints { get; set; }
        /// <summary>
        /// 退款过后的优惠金额 PromotionPrice-BackPromotionPrice
        /// </summary>
        public decimal SubPromotionPrice { get; set; }
        /// <summary>
        /// 退款过后的优惠积分 PromotionPoints-BackPromotionPoints
        /// </summary>
        public decimal SubPromotionPoints { get; set; }

        /// <summary>
        /// 退还优惠金额;
        /// </summary>
        public decimal BackPromotionPrice { get; set; }

        /// <summary>
        /// 退还兑换积分
        /// </summary>
        public decimal BackPromotionPoints { get; set; }

        /// <summary>
        /// 券模板编号
        /// </summary>
        public string CouponCode { get; set; }
        
        /// <summary>
        /// 活动Id 券优惠的时为券活动Id,秒杀时为秒杀活动Id
        /// </summary>
        public long RefId { get; set; }

        /// <summary>
        /// 商户集合
        /// </summary>
        public List<long> ShopIds { get; set; }

        /// <summary>
        /// 券中心VCode
        /// </summary>
        public string VCode { get; set; }
    }

    /// <summary>
    /// 退单优惠明细
    /// </summary>
    public class ReturnOrderPromotionDetailItem
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///原订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 退款表ID
        /// </summary>
        public long ReturnOrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单详情Id
        /// </summary>
        public long OrderDetailId { get; set; }

        /// <summary>
        ///  优惠项信息
        /// </summary>
        public List<PromotionDetailItem> PromotionItems { get; set; }
    }
}
