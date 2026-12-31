using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.ShoppingMall
{
    public class Order
    {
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
        /// 源订单(Order)ID（退单用到）
        /// </summary>
        public long SourceOrderID { get; set; }

        ///// <summary>
        ///// 关联订单号（今后优惠策略中需要）
        ///// </summary>
        //public long RelatedOrderID { get; set; }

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
        public int TransportFormType { get; set; }

        /// <summary>
        /// 发货方式
        /// </summary>
        public int DeliverType { get; set; }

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

        ///// <summary>
        ///// 所属国家ID
        ///// </summary>
        //public int CountryID { get; set; }

        ///// <summary>
        ///// 所属国家名称
        ///// </summary>
        //public string Country { get; set; }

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
        public int InvoiceIssuedType { get; set; }

        /// <summary>
        /// 发票类别
        /// </summary>
        public int InvoiceTitleType { get; set; }

        /// <summary>
        /// 发票抬头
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
        /// 整单抵扣积分(落在整单的积分兑换规则)【废弃】
        /// </summary>
        public decimal OrderPoints { get; set; }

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
        /// 京东速配运费-取值于预估运费接口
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

        /// <summary>
        /// 订单类别
        /// </summary>
        //public OrderMode OrderMode { get; set; }

        /// <summary>
        /// 支付方式id（支付宝、微信、平安付、……）
        /// 当只使用积分抵扣时，此列为 0(NoSelect)
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 积分抵扣（true：使用了积分抵扣，false：没使用）
        /// </summary>
        public bool MemberPay { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public int OrderStatus { get; set; }

        /// <summary>
        /// 京东速配订单状态
        /// </summary>
        public int JDSendStatus { get; set; }

        /// <summary>
        /// 京东速配描述
        /// </summary>
        public string JDSendMark { get; set; }

        /// <summary>
        /// 应对无人抢单时的重试机制
        /// </summary>
        public int JDSendRetryCount { get; set; }

        /// <summary>
        /// 订单支付状态(未支付|1,已支付|2)
        /// </summary>
        public int OrderPayStatus { get; set; }

        /// <summary>
        /// 物流状态
        /// </summary>
        public int LogisticsStatus { get; set; }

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

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户第三方编码
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 客户备注
        /// </summary>
        public string ClientRemark { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 订单中是否有预付卡商品（true：有预付卡商品）
        /// </summary>
        public bool IsPrepaidCard { get; set; }

        /// <summary>
        /// 身份证名字
        /// </summary>
        public string IdentityName { get; set; }

        /// <summary>
        /// 身份证号
        /// </summary>
        public string IdentityNo { get; set; }

        /// <summary>
        /// 订单处理状态
        /// </summary>
        public int OrderProcessState { get; set; }

        /// <summary>
        /// 订单调用第三方接口的流程状态
        /// </summary>
        public int? OrderThirdPartyProcess { get; set; }

        /// <summary>
        /// 第三方接口类型
        /// </summary>
        public int? InventoryThirdType { get; set; }

        #region 订单附加信息        

        /// <summary>
        /// 订单来源
        /// </summary>
        public DataSource DataSource { get; set; }

        /// <summary>
        /// 订单备注，用于公共商品库订单列表页
        /// </summary>
        public string Note { get; set; }

        #endregion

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

        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新者ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新者姓名
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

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

        /// <summary>
        /// 是否消费积分过（True表示消费积分过，False 表示没有过消费积分，默认false）
        /// </summary>
        public bool IsConsumed { get; set; }

        #endregion
    }
}
