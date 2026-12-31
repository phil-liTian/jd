using Mc.Mall.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 我的订单列表的DTO
    /// </summary>
    public class OrderListResponse
    {
        public OrderListSModel OrderListSModel { get; set; }
    }

    /// <summary>
    /// 订单
    /// </summary>
    public class OrderListSModel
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

        #region 收货信息

        /// <summary>
        /// 配送方式
        /// </summary>
        public TransportFormType TransportFormType { get; set; }

        /// <summary>
        /// 配送方式名称
        /// </summary>
        public string TransportFormTypeName { get; set; }

        /// <summary>
        /// 发货方式
        /// </summary>
        public DeliverType DeliverType { get; set; }


        /// <summary>
        /// 发货方式名称
        /// </summary>
        public string DeliverTypeName { get; set; }

        /// <summary>
        /// 用户备注
        /// </summary>
        public string UserRemark { get; set; }

        #endregion

        /// <summary>
        /// 商品总销售金额(该订单总金额)
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 商品总销售金额((商品总销售金额(TotalPrice) - 退款金额(BackTotalPrice))
        /// </summary>
        public decimal TotalPrice2 { get; set; }

        /// <summary>
        /// 商品总销售金额3(商品总销售金额2(TotalPrice2) + 运费(PostFee))
        /// </summary>
        public decimal TotalPrice3 { get; set; }

        /// <summary>
        /// 商品总数量
        /// </summary>
        public int ProductSum;

        /// <summary>
        /// 总抵扣积分(该订单总积分)
        /// </summary>
        public decimal TotalPoints { get; set; }

        /// <summary>
        /// 总抵扣积分2(总抵扣积分(TotalPoints) - 总退还积分(BackTotalPoints))
        /// </summary>
        public decimal TotalPoints2 { get; set; }

        /// <summary>
        /// 总抵扣积分3(总抵扣积分(TotalPoints2) + 运费转换积分(PostFeeToBonus))
        /// </summary>
        public decimal? TotalPoints3 { get; set; }


        /// <summary>
        /// 运费
        /// </summary>
        public decimal PostFee { get; set; }

        /// <summary>
        /// 运费转换成积分
        /// </summary>
        public decimal? PostFeeToBonus { get; set; }

        /// <summary>
        /// 订单类别
        /// </summary>
        public OrderMode OrderMode { get; set; }

        /// <summary>
        /// 支付方式id
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 支付方式名称
        /// </summary>
        public string PayTypeName { get; set; }

        /// <summary>
        /// 积分抵扣
        /// </summary>
        public bool MemberPay { get; set; }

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

        #endregion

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
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 付款时间
        /// </summary>
        public DateTime? PayTime { get; set; }

        /// <summary>
        /// 支付剩余时间
        /// </summary>
        public DateTime PayRemainTime { get; set; }
        
        /// <summary>
        /// 发货时间
        /// </summary>
        public DateTime? ShipTime { get; set; }

        /// <summary>
        /// 确认收货时间
        /// </summary>
        public DateTime? ReceiptTime { get; set; }

        /// <summary>
        /// 确认收货剩余时间
        /// </summary>
        public DateTime ReceiptRemainTime { get; set; }

        /// <summary>
        /// 服务器时间
        /// </summary>
        public DateTime ServerTime { get; set; }

        /// <summary>
        /// 商品Id集合
        /// </summary>
        public HashSet<long> ShopIDList { get; set; }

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
        /// 商户集合（ShopID对应List<OrderDetailListSModel>）按照商户来对该订单的商品进行分类
        /// </summary>
        public Dictionary<long, List<OrderDetailListSModel>> ShopOrderDetailDic { get; set; }
        
        /// <summary>
        /// 允许线上退货 （Ture：支持提货后退款，False：不支持，默认不支持）
        /// </summary>
        public bool? IsAllowOfflineReturn { get; set; }

        /// <summary>
        /// 是否可提货
        /// </summary>
        public bool CanPickUp { get; set; }

        /// <summary>
        /// 是否展示兑换券按钮（目前仅针对享库存订单）
        /// </summary>
        public bool ShowCouponCode { get; set; }

        /// <summary>
        /// 是否展示 再来一单 提交订单时加入购物车 按钮逻辑 享库存不能加入购物车
        /// </summary>
        public bool HideShoppingCart { get; set; }

        #region 拼团订单相关

        /// <summary>
        /// 订单类型
        /// </summary>
        public OrderType OrderType { get; set; }

        /// <summary>
        /// 拼团订单类型
        /// </summary>
        public GroupOrderStatus GroupOrderStatus { get; set; }

        /// <summary>
        /// 拼团订单编号
        /// </summary>
        public string GroupOrderNo { get; set; }

        /// <summary>
        /// 拼团订单ID
        /// </summary>
        public long GroupOrderID { get; set; }

        /// <summary>
        /// 拼团参与者数量
        /// </summary>
        public long JoinTotalCount { get; set; }

        /// <summary>
        /// 拼团参与用户头像列表
        /// </summary>
        public List<string> JoinAvatars { get; set; }

        #endregion

        #region 电子券订单标记

        /// <summary>
        /// 是否为电子券订单
        /// </summary>
        public bool IsCouponOrder { get; set; }

        #endregion

        /// <summary>
        /// 第三方订单状态
        /// </summary>
        public ThirdPartyOrderStatus ThirdPartyOrderStatus { get; set; }

        /// <summary>
        ///  用于标记商品是猫酷商品，还是第三方商品
        /// </summary>
        public ProductSource3TP ProductSource3TP { get; set; }

        /// <summary>
        /// 是否展示卡密
        /// </summary>
        public bool ShowCardKey { get; set; }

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

    }

    /// <summary>
    /// 订单详情
    /// </summary>
    public class OrderDetailListSModel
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
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 属性值ID
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 售价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public decimal Bonus { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 退款数量
        /// </summary>
        public int BackQuantity { get; set; }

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
        /// 计费方式
        /// </summary>
        public ExpensesType ExpensesType { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 该商品对应的默认封面图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 是否支持申请退款或者申请售后
        /// </summary>
        public bool IsAllowReturn { get; set; }

        /// <summary>
        /// 是否退款中或者已经退款
        /// </summary>
        public bool IsReturned { get; set; }

        #region 自提订单显示自提内容
        public PickUpInfo PickUp { get; set; }
        #endregion

        #region 电子券订单返回BusinessID

        /// <summary>
        /// 券BusinessID集合
        /// </summary>
        public List<string> BusinessIDList { get; set; }

        #endregion
    }
}