using Mc.Mall.Enum;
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
    /// 电子商城 订单信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Order : Repository.IEntity.IAutoIncr<long>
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
        /// 交易分账表ID（支付、分账用） - 废弃
        /// </summary>
        //public long TradeRebateID { get; set; }

        /// <summary>
        /// 交易分账表No
        /// </summary>
        public string TradeRebateNo { get; set; }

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
        public TransportFormType TransportFormType { get; set; }

        /// <summary>
        /// 物流订单发货类型 默认0 
        /// </summary>
        public DeliveryMethodEnum DeliveryMethod { get; set; } = DeliveryMethodEnum.Normal;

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
        public InvoiceIssuedType InvoiceIssuedType { get; set; }

        /// <summary>
        /// 发票类别
        /// </summary>
        public InvoiceTitleType InvoiceTitleType { get; set; }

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
        /// 商品总销售金额(由orderDetail.SubTotalPrice汇总),未包含运费PostFee,包含打包费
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
        /// 运费优惠之前金额
        /// </summary>
        public decimal OrlPostFee { get; set; }

        /// <summary>
        /// 退运费
        /// </summary>
        public decimal BackPostFee { get; set; }
        /// <summary>
        /// 京东速配运费/第三方运费 取值与第三方运费查询接口
        /// </summary>
        public decimal JDSendPostFee { get; set; }

        /// <summary>
        /// 运费转换成积分
        /// </summary>
        public decimal? PostFeeToBonus { get; set; }

        /// <summary>
        /// 商品总销售金额((商品总销售金额(TotalPrice) - 退款金额(BackTotalPrice)) 包含打包费
        /// </summary>
        public decimal TotalPrice2 { get; set; }

        /// <summary>
        /// 退单金额(由orderDetail.BackPrice汇总)
        /// </summary>
        public decimal BackTotalPrice { get; set; }

        /// <summary>
        /// 商品总销售金额3(商品总销售金额2(TotalPrice2) + 运费(PostFee)) + 税费（TaxAmount（目前只有京东全球购才有）） 包含打包费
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
        public OrderStatus OrderStatus { get; set; }

        /// <summary>
        /// 京东速配订单状态
        /// </summary>
        public JDSendStatus JDSendStatus { get; set; }

        /// <summary>
        /// 京东速配描述
        /// </summary>
        public string JDSendMark { get; set; }

        /// <summary>
        /// 应对无人抢单时的重试机制
        /// </summary>
        public int JDSendRetryCount { get; set; }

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
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 订单商品所属商场ID
        /// </summary>
        public long SourceMallID { get; set; }

        /// <summary>
        /// 订单商品所属商铺ID
        /// </summary>
        public long SourceShopID { get; set; }

        /// <summary>
        /// 商户第三方编码
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 渠道ID，因为订单按渠道拆单了，所有每个订单都仅存在唯一渠道
        /// </summary>
        public long ChannelID { get; set; }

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
        public OrderProcessState OrderProcessState { get; set; }

        /// <summary>
        /// 订单调用第三方接口的流程状态
        /// </summary>
        public OrderThirdPartyProcess? OrderThirdPartyProcess { get; set; }

        /// <summary>
        /// 第三方接口类型-用于第三方库存【老逻辑，暂时不动】
        /// </summary>
        public InventoryThirdType? InventoryThirdType { get; set; }

        /// <summary>
        ///  用于标记商品是猫酷商品，还是第三方商品
        /// </summary>
        public ProductSource3TP ProductSource3TP { get; set; }

        /// <summary>
        /// 第三方订单状态
        /// </summary>
        public ThirdPartyOrderStatus ThirdPartyOrderStatus { get; set; }

        /// <summary>
        /// 第三方订单状态描述
        /// </summary>
        public string ThirdPartyOrderStatusMsg { get; set; } = "";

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

        #region 营销活动相关

        /// <summary>
        /// 订单类型
        /// </summary>
        public OrderType OrderType { get; set; }

        #endregion

        #region 自提相关
        /// <summary>
        /// 是否开启自提备货功能
        /// </summary>
        public bool IsOpenStockUp { get; set; }

        /// <summary>
        /// 是否支持自提备货后支持退款
        /// </summary>
        public bool IsOpenRefund { get; set; }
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

        /// <summary>
        /// 是否未支付提醒(True|已提醒 False 未提醒，默认False)
        /// </summary>
        public bool IsUnPayRemind { get; set; }

        #endregion

        /// <summary>
        /// 服务费 目前酒鬼酒寄存服务费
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
        /// 总税费（从 OrderDetail.TaxAcmount 聚合而来）
        /// </summary>
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public decimal TotalTax { get; set; }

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
        public Order()
        {
            IsComment = false;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Mc.Mall.Enum.Status.Normal;

            OrderStatus = OrderStatus.Unpay;
            OrderPayStatus = OrderPayStatus.Unpay;
            LogisticsStatus = LogisticsStatus.UnSend;
            //OrderMode = OrderMode.Order;

            PostFeeToBonus = 0;
            InventoryThirdType = Enum.InventoryThirdType.Mall;
            OrderThirdPartyProcess = Enum.OrderThirdPartyProcess.NoCall;

            ProductSource3TP = ProductSource3TP.MallCoo;

            Town = "";//Town不能为Null,需要设置默认值""
        }


        /// <summary>
        /// 是否有快递信息
        /// </summary>
        /// <returns></returns>
        public bool HasExpress()
        {
            if (this.DeliverType != DeliverType.StorePickup)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 地址信息 
        /// </summary>
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string HomeAddress { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        /// <returns></returns>
        public string Address()
        {
            if (!string.IsNullOrWhiteSpace(HomeAddress))
            {
                return HomeAddress;
            }
            if (this.DeliverType == Enum.DeliverType.Logistics)
            {
                var arr = new List<string>();
                if (!string.IsNullOrWhiteSpace(this.Province))
                {
                    arr.Add(this.Province);
                }
                if (!string.IsNullOrWhiteSpace(this.City))
                {
                    arr.Add(this.City);
                }
                if (!string.IsNullOrWhiteSpace(this.District))
                {
                    arr.Add(this.District);
                }
                if (!string.IsNullOrWhiteSpace(this.Town))
                {
                    arr.Add(this.Town);
                }
                if (!string.IsNullOrWhiteSpace(this.ReceiveAddress))
                {
                    arr.Add(this.ReceiveAddress);
                }
                return string.Join(",", arr);
            }
            else
            {
                return "";
            }
        }

    }
}
