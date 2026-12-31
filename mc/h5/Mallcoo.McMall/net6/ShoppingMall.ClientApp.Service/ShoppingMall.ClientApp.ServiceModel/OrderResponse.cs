using Mc.Mall.Enum;
using Mc.Mall.Enum;
using ShoppingMall.ClientApp.ServiceModel.Group;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 订单
    /// </summary>
    public class OrderResponse
    {
        public OrderSModel GetOrder { get; set; }

        public List<OrderSModel> GetOrderList { get; set; }

        public OrderTradeSModel OrderTrade { get; set; }
    }

    #region 订单 OrderSModel
    /// <summary>
    /// 订单
    /// </summary>
    public class OrderSModel
    {
        /// <summary>
        ///自增主键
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
        /// 支付单ID
        /// </summary>
        public string PayOrderID { get; set; }
        
        /// <summary>
        /// 源订单(Order)ID（退单用到）
        /// </summary>
        public long SourceOrderID { get; set; }

        ///// <summary>
        ///// 关联订单号（今后优惠策略中需要）
        ///// </summary>
        //public long RelatedOrderID { get; set; }

        /// <summary>
        ///下单人ID
        /// </summary>
        public long UID { get; set; }

        #region 收货信息 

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
        public long ProvinceID { get; set; }

        /// <summary>
        /// 所属省份名称
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所属城市ID
        /// </summary>
        public long CityID { get; set; }

        /// <summary>
        /// 所属城市名称
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所属街区ID
        /// </summary>
        public long DistrictID { get; set; }

        /// <summary>
        /// 所属街区名称
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        public string ReceiveAddress { get; set; }

        /// <summary>
        /// 邮编
        /// </summary>
        public string ZipCode { get; set; }

        /// <summary>
        /// 用户备注
        /// </summary>
        public string UserRemark { get; set; }

        #endregion

        #region 发票

        /// <summary>
        /// 发票类别Id
        /// </summary>
        public InvoiceIssuedType InvoiceIssuedType { get; set; }

        /// <summary>
        /// 发票类别
        /// </summary>
        public InvoiceTitleType InvoiceTitleType { get; set; }

        /// <summary>
        /// 发票类别名称
        /// </summary>
        public string InvoiceTitleTypeName { get; set; }

        /// <summary>
        /// 发票台头
        /// </summary>
        public string InvoiceTitle { get; set; }
        /// <summary>
        /// 发票内容
        /// </summary>
        public string InvoiceContent { get; set; }
        /// <summary>
        /// 发票单号
        /// </summary>
        public string InvoiceNO { get; set; }

        #endregion

        #region 物流信息

        /// <summary>
        /// 物流公司编号
        /// </summary>
        public string ExpressComCode { get; set; }
        /// <summary>
        /// 物流公司名
        /// </summary>
        public string ExpressComName { get; set; }
        /// <summary>
        /// 快递单号
        /// </summary>
        public string ExpressNumber { get; set; }

        #endregion

        /// <summary>
        /// 整单抵扣积分(落在整单的积分兑换规则)
        /// </summary>
        public decimal OrderPoints { get; set; }

        /// <summary>
        /// 整单积分抵扣金额
        /// </summary>
        public decimal OrderPointsDeductionPrice { get; set; }

        /// <summary>
        /// 商品总销售金额(由orderDetail.SubTotalPrice汇总)
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 总抵扣积分(由orderDetail.SubTotalPoints汇总)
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
        /// 单售卖折扣率
        /// </summary>
        public double DiscountRate { get; set; }

        /// <summary>
        /// 运费
        /// </summary>
        public decimal PostFee { get; set; }

        /// <summary>
        /// 运费转换成积分
        /// </summary>
        public decimal? PostFeeToBonus { get; set; }

        /// <summary>
        /// 商品总销售金额((商品总销售金额(TotalPrice) - 总积分抵扣金额(OrderPointsDeductionPrice))
        /// </summary>
        public decimal TotalPrice2 { get; set; }

        /// <summary>
        /// 退单金额(由orderDetail.BackPrice汇总)
        /// </summary>
        public decimal BackTotalPrice { get; set; }

        /// <summary>
        /// 商品总销售金额3(商品总销售金额2(TotalPrice2) - 退款金额(BackTotalPrice) + 运费(PostFee))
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
        /// 总抵扣积分3(总抵扣积分(TotalPoints2) - 总退还积分(BackTotalPoints) + 运费转换积分(PostFeeToBonus))
        /// </summary>
        public decimal? TotalPoints3 { get; set; }

        /// <summary>
        /// 订单类别
        /// </summary>
        //public OrderMode OrderMode { get; set; }

        /// <summary>
        /// 支付方式id
        /// </summary>
        public Mc.Mall.Enum.PayType PayType { get; set; }

        /// <summary>
        /// 支付方式名称
        /// </summary>
        public string PayTypeName { get; set; }

        /// <summary>
        /// 积分支付
        /// </summary>
        public bool MemberPay { get; set; }

        /// <summary>
        /// 支付平台支付交易号
        /// </summary>
        public string PaymentTradeNo { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStatus OrderStatus { get; set; }

        /// <summary>
        /// 订单状态名称
        /// </summary>
        public string OrderStatusName { get; set; }

        /// <summary>
        /// 订单支付状态
        /// </summary>
        public OrderPayStatus OrderPayStatus { get; set; }

        /// <summary>
        /// 物流状态
        /// </summary>
        public LogisticsStatus LogisticsStatus { get; set; }

        /// <summary>
        /// 是否评价
        /// </summary>
        public bool IsComment { get; set; }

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
        /// 收货延长期限(秒)
        /// </summary>
        public long? ReceivingExtension { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        #region 商户信息相关

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商户联系方式
        /// </summary>
        public string ShopPhone { get; set; }

        /// <summary>
        /// 商户所在街区名称
        /// </summary>
        public string BlockName { get; set; }

        /// <summary>
        /// 商户所在楼层
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 商户所在楼层
        /// </summary>
        public long FloorID { get; set; }

        /// <summary>
        /// 商户所在铺位号
        /// </summary>
        public string DoorNo { get; set; }

        #endregion

        /// <summary>
        /// 发货方式
        /// </summary>
        public DeliverType DeliverType { get; set; }

        /// <summary>
        /// 发货方式名称
        /// </summary>
        public string DeliverTypeName { get; set; }

        /// <summary>
        /// 配送方式
        /// </summary>
        public TransportFormType TransportFormType { get; set; }

        /// <summary>
        /// 配送方式名称
        /// </summary>
        public string TransportFormTypeName { get; set; }

        /// <summary>
        /// 客户备注
        /// </summary>
        public string ClientRemark { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 支付剩余时间
        /// </summary>
        public DateTime PayRemainTime { get; set; }

        /// <summary>
        /// 确认收货剩余时间
        /// </summary>
        public DateTime ReceiptRemainTime { get; set; }

        /// <summary>
        /// 服务器
        /// </summary>
        public DateTime ServerTime { get; set; }

        /// <summary>
        /// 当前的退款申请是否完成（true：完成）
        /// </summary>
        public bool IsRefund { get; set; }

        /// <summary>
        /// 当前是否可以提交退款申请（true：不可以提交）
        /// </summary>
        public bool IsRefunding { get; set; }

        /// <summary>
        /// 是否全部退款成功（ture：全部退款成功）
        /// </summary>
        public bool IsAllRefund { get; set; }

        /// <summary>
        /// 订单中是否有预付卡商品（true：有预付卡商品）
        /// </summary>
        public bool IsPrepaidCard { get; set; }

        /// <summary>
        /// 退款申请状态
        /// </summary>
        public ReturnOrderStatus? ReturnOrderStatus { get; set; }

        /// <summary>
        /// 产品总数
        /// </summary>
        public int ProductSum;

        /// <summary>
        /// 支付签名验证
        /// </summary>
        public string MD5Str { get; set; }

        public List<OrderDetailSModel> OrderDetailSModelList;

        /// <summary>
        /// 自提货物，当前是否可提货
        /// </summary>
        public bool CanPickUp { get; set; }

        /// <summary>
        /// 允许线上退货 （Ture：支持提货后退款，False：不支持，默认不支持）
        /// </summary>
        public bool? IsAllowOfflineReturn { get; set; }

        #region 用户预定配送时间
        /// <summary>
        /// 用户预定配送开始时间
        /// SBD:Support Booking Delivery
        /// </summary>
        public DateTime? SBDTimeStart { get; set; }

        /// <summary>
        /// 用户预定配送结束时间
        /// SBD:Support Booking Delivery
        /// </summary>
        public DateTime? SBDTimeEnd { get; set; }
        #endregion

        /// <summary>
        /// 商品折扣之前总价（由orderDetail.OrlSalsePrice * orderDetail.Quantity汇总）
        /// </summary>
        public decimal TotalPrice4 { get; set; }

        /// <summary>
        /// 优惠列表
        /// </summary>
        public List<PromotionItemModel> PromotionList { get; set; }

        #region 拼团订单相关

        /// <summary>
        /// 订单类型
        /// </summary>
        public OrderType OrderType { get; set; }
        
        /// <summary>
        ///拼团订单信息
        /// </summary>
        public GroupOrderSModel GroupOrderDetail { get; set; }

        /// <summary>
        /// 邀请划线价
        /// </summary>
        public decimal InviteMarketPrice { get; set; }

        /// <summary>
        /// 邀请金额
        /// </summary>
        public decimal InvitePrice { get; set; }

        /// <summary>
        /// 邀请积分
        /// </summary>
        public decimal InvitePoint { get; set; }

        #endregion

        #region 电子券订单标记

        /// <summary>
        /// 是否为电子券订单
        /// </summary>
        public bool IsCouponOrder { get; set; }

        #endregion

        #region 发票信息
        /// <summary>
        /// 发票信息
        /// </summary>
        public InvoiceDto Invoice { get; set; }
        #endregion

        /// <summary>
        /// 是否展示兑换券按钮（目前仅针对享库存订单）
        /// </summary>
        public bool ShowCouponCode { get; set; }


        /// <summary>
        /// 是否展示 再来一单 提交订单时加入购物车 按钮逻辑 享库存不能加入购物车
        /// </summary>
        public bool HideShoppingCart { get; set; }

        /// <summary>
        /// 是否支持线上开票
        /// </summary>
        public bool SupportInvoice { get; set; }
        /// <summary>
        /// 是否支持增值税开票
        /// </summary>
        public bool SupportVATInvoice { get; set; }

        /// <summary>
        /// 不支持开增值税发票提示
        /// </summary>
        public string VATInvoiceTips { get; set; }

        /// <summary>
        /// 开票状态 1 未开票成功   2 开票成功
        /// </summary>
        public int  InvoiceStatus { get; set; }

        /// <summary>
        /// 开票单号
        /// </summary>
        public string InvoiceOrderNo { get; set; }

        /// <summary>
        /// 开票商场
        /// </summary>
        public long InvoiceMallId { get; set; }

        /// <summary>
        /// 第三方订单状态
        /// </summary>
        public ThirdPartyOrderStatus ThirdPartyOrderStatus { get; set; }

        /// <summary>
        ///  用于标记商品是猫酷商品，还是第三方商品
        /// </summary>
        public ProductSource3TP ProductSource3TP { get; set; }

        /// <summary>
        /// 是否展示打包费
        /// </summary>
        public bool ShowParkingFee { get; set; }

        /// <summary>
        /// 打包费
        /// </summary>
        public decimal ParkingFee { get; set; }

        /// <summary>
        /// 充值手机号
        /// </summary>
        public string RechargeMobile { get; set; }

        /// <summary>
        /// 充值金额
        /// </summary>
        public decimal RechargeAmount { get; set; }

        #region 福禄商品

        /// <summary>
        /// 是否展示卡密
        /// </summary>
        public bool ShowCardKey { get; set; }


        /// <summary>
        /// 充值信息
        /// </summary>
        public List<RechargeItem> RechargeList { get; set; }

        #endregion


        /// <summary>
        /// 抖音侧订单号
        /// </summary>
        public string TiktokOrderID { get; set; }


        /// <summary>
        /// 订单来源
        /// </summary>
        public DataSource DataSource { get; set; }

        #region 抖音码
        /// <summary>
        /// 是否展示抖音码核销
        /// </summary>
        public bool ShowTiktokComponent { get; set; }

        /// <summary>
        /// 抖音 outOrderNo
        /// </summary>
        public string TiktokOutOrderNo { get; set; }
        #endregion

        /// <summary>
        /// 最后物流信息节点
        /// </summary>
        public string LastFollowNode { get; set; }

        /// <summary>
        /// 最后物流信息
        /// </summary>
        public string LastFollow { get; set; }

        /// <summary>
        /// 最后物流时间
        /// </summary>
        public DateTime LastFollowTime { get; set; }
    }
    #endregion

    #region 订单详情 OrderDetailSModel
    public class OrderDetailSModel : ICurSeckill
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
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品图片
        /// </summary>
        public string ProductPhoto { get; set; }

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
        /// 售价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 折扣单价(通过某些优化活动，打折掉的金额)
        /// </summary>
        public decimal DiscountPrice { get; set; }

        /// <summary>
        /// 销售价；Price(售价) - DiscountPrice(折扣单价)
        /// </summary>
        public decimal SalePrice { get; set; }
        /// <summary>
        /// 原销售价；没有打折之前的价格
        /// </summary>
        public decimal? OrlSalePrice { get; set; }
        /// <summary>
        /// 原销售价；没有打折之前的积分
        /// </summary>
        public decimal? OrlSalePoint { get; set; }

        /// <summary>
        /// 单品抵扣积分
        /// </summary>
        public decimal Points { get; set; }

        /// <summary>
        /// 运费
        /// </summary>
        public decimal PostFee { get; set; }

        /// <summary>
        /// 是否展示运费
        /// </summary>
        public bool ShowPostFee { get; set; }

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
        /// 退款数量
        /// </summary>
        public int BackQuantity { get; set; }

        /// <summary>
        /// 最大可退款数量
        /// </summary>
        public int MaxRefundQuantity { get; set; }

        /// <summary>
        /// 退款金额；SalePrice(销售价) × BackQuantity(退款数量)
        /// </summary>
        public double BackPrice { get; set; }

        /// <summary>
        /// 退还兑换积分；Points(单品抵扣积分) × BackQuantity(退款数量)
        /// </summary>
        public double BackPoints { get; set; }

        /// <summary>
        /// 小计2；SubTotalPrice(小计) - BackPrice(退款金额)
        /// </summary>
        public double SubTotalPrice2 { get; set; }

        /// <summary>
        /// 小计总折扣积分2；小计总抵扣积分1(SubTotalPoints) - BackPoints(退还抵扣积分)
        /// </summary>
        public double SubTotalPoints2 { get; set; }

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
        /// 退款单ID
        /// </summary>
        public long ReturnOrderID { get; set; }

        /// <summary>
        /// 退单申请状态
        /// </summary>
        public ReturnOrderStatus? ReturnOrderStatus { get; set; }

        /// <summary>
        /// 退单状态名称
        /// </summary>
        public string ReturnOrderStatusName { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 第三方接口类型名称
        /// </summary>
        public string InventoryThirdTypeName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        #region 秒杀
        /// <summary>
        /// 正在秒杀id
        /// </summary>
        public long SeckillID { get; set; }
        /// <summary>
        /// 是否正在秒杀
        /// </summary>
        public bool IsInSeckill { get; set; }
        /// <summary>
        /// 当前秒杀开始时间（IsInSeckill=true有效）
        /// </summary>
        public DateTime SeckillBeginTime { get; set; }
        /// <summary>
        /// 当前秒杀结束时间（IsInSeckill=true有效）
        /// </summary>
        public DateTime SeckillEndTime { get; set; }

        /// <summary>
        /// 此明细是否以秒杀方式购买
        /// </summary>
        public bool IsSeckillBuy { get; set; }
        #endregion

        #region 前端使用增加
        /// <summary>
        /// 该商品对应的默认封面图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 是否支持申请售后或者退款
        /// </summary>
        public bool IsAllowReturn { get; set; }

        /// <summary>
        /// 是否退款中或者已经退款
        /// </summary>
        public bool IsReturned { get; set; }

        /// <summary>
        /// 是否支持按数量退款
        /// </summary>
        public bool CanRefundSingle { get; set; }

        #endregion

        #region 第三方订单专用

        public ProductSource3TP ProductSource3TP { get; set; }

        #endregion

        #region 自提订单显示自提内容
        public PickUpInfo PickUp { get; set; }
        #endregion

        #region 电子券订单返回BusinessID

        /// <summary>
        /// 券BusinessID集合
        /// </summary>
        public List<string> BusinessIDList { get; set; }

        #endregion


        /// <summary>
        /// 抖音申请退款相关 1 申请退款  2 退款中  3 退款成功 4 退款失败
        /// </summary>
        public int TiktokRefundStatus { get; set; }

        /// <summary>
        /// 抖音退单Id 
        /// </summary>
        public string TiktokRefundId { get; set; }


        /// <summary>
        /// 积分抵现提示文案
        /// </summary>
        public string PointsCashTips { get; set; }
    }
    #endregion

    /// <summary>
    /// 订单交易
    /// </summary>
    public class OrderTradeSModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///下单人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 订单流水号（支付用）
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 支付平台支付交易号
        /// </summary>
        public string PaymentTradeNo { get; set; }

        /// <summary>
        /// 订单支付状态(会出现Unpay | Payed | RefundAudited | RefundSuccess)
        /// </summary>
        public OrderPayStatus OrderPayStatus { get; set; }

        /// <summary>
        /// 订单类别
        /// </summary>
        public OrderMode OrderMode { get; set; }

        /// <summary>
        /// 销售金额
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// 抵扣积分
        /// </summary>
        public decimal TotalPoints { get; set; }

        /// <summary>
        /// 支付平台返回的支付金额
        /// </summary>
        public decimal PayPrice { get; set; }

        /// <summary>
        /// 支付方式id 
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 付款时间
        /// </summary>
        public DateTime? PayDateTime { get; set; }

        /// <summary>
        /// 订单处理状态
        /// </summary>
        public OrderProcessState OrderProcessState { get; set; }

    }

    /// <summary>
    /// 优惠信息
    /// </summary>
    public class PromotionItemModel {
        /// <summary>
        /// 优惠类型
        /// </summary>
        public PromotionCatetory PromotionType { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal PromotionPrice { get; set; }

        /// <summary>
        /// 优惠的积分
        /// </summary>
        public decimal PromotionPoints { get; set; }
        /// <summary>
        /// 优惠名称
        /// </summary>
        public string PromotionName { get; set; }

        /// <summary>
        /// 是否展示优惠提示，目前仅满减预算
        /// </summary>
        public bool ShowTips { get; set; }
    }

    public class PickUpInfo {
        public string Address { get; set; }

        public string ExpirTime { get; set; }

        public PickUpStatusEnum PickUpStatus { get; set; }

        /// <summary>
        /// 已提货数量
        /// </summary>
        public int PickUpQuantity { get; set; }
        /// <summary>
        /// 自提开始时间
        /// </summary>
        public string PickUpStatDate { get; set; }

        /// <summary>
        /// 1 显示开始提货倒计时（距提货开始时间） 2 显示结束提货结束倒计时（距提货结束时间） 3、不需要展示
        /// </summary>
        public int TimeShowType { get; set; }

        /// <summary>
        /// 是否展示预约提货
        /// </summary>
        public bool ShowPrePickUp { get; set; }

        /// <summary>
        /// 预约提货时间
        /// </summary>
        public string PrePickUpTime { get; set; }

        /// <summary>
        /// 配送类型 --餐饮专属
        /// </summary>
        public TransportFormType TransportForm { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        public double Longitude { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        public double Latitude { get; set; }

    }

    public class InvoiceDto
    {
        /// <summary>
        /// 是否有发票信息
        /// </summary>
        public bool HaveInvoice { get; set; }
        /// <summary>
        /// 发票抬头
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 开具方式
        /// </summary>
        public InvoiceIssuedType InvoiceType { get; set; }

        /// <summary>
        /// 抬头类型
        /// </summary>
        public InvoiceTitleType TitleType { get; set; }

        /// <summary>
        /// 发票内容
        /// </summary>
        public string InvoiceContent { get; set; }

        /// <summary>
        /// 税号
        /// </summary>
        public string TaxNO { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 邮寄地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 收货人
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 企业地址
        /// </summary>
        public string CompanyAddress { get; set; }

        /// <summary>
        /// 企业电话
        /// </summary>
        public string CompanyMobile { get; set; }

        /// <summary>
        /// 开户银行
        /// </summary>
        public string CompanyBank { get; set; }

        /// <summary>
        /// 银行账户
        /// </summary>
        public string BackAccount { get; set; }

    }
}
