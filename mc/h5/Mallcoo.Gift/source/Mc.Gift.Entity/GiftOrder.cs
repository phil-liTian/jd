using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using Mc.Gift.Enum;
using Mc.Mall.Enum;

namespace Mc.Gift.Entity
{
    /// <summary>
    /// 礼品兑换订单
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class GiftOrder : IAutoIncr<long>
    {
        #region 订单基础信息
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 交易订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 实际成功购买礼品数量
        /// </summary>
        public int RealCount { get; set; }

        /// <summary>
        /// 成功购买购买礼品所支付费用(积分等)
        /// </summary>
        public double RealFee { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStatus Status { get; set; } = OrderStatus.Success;


        /// <summary>
        /// 发券状态
        /// </summary>
        public SendCouponStatus SendCouponStatus { get; set; } = SendCouponStatus.UnSendCoupon;

        /// <summary>
        /// 扣费状态(当前只有积分)
        /// </summary>
        public ReduceFeeStatus ReduceFeeStatus { get; set; } = ReduceFeeStatus.UnKnow;

        /// <summary>
        /// 兑换渠道
        /// </summary>
        public ExchangeSource ExchangeSource { get; set; } = ExchangeSource.UserClient;

        /// <summary>
        ///订单创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///订单更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 超时重试次数(默认0次，未重试)
        /// </summary>
        public int ReTryTimes { get; set; }

        /// <summary>
        /// 限购统计ID
        /// </summary>
        public string StaticsID { get; set; }
        #endregion

        #region 礼品信息
        /// <summary>
        /// 礼品ID
        /// </summary>
        public long GiftID { get; set; }

        /// <summary>
        /// 礼品名称
        /// </summary>
        public string GiftName { get; set; }

        /// <summary>
        /// 礼品编号
        /// </summary>
        public string GiftNo { get; set; }

        /// <summary>
        /// 兑换货币分类(当前只有积分)
        /// </summary>
        public CurrencyType CurrencyType { get; set; } = CurrencyType.Bonus;

        /// <summary>
        /// 售价(积分等)
        /// </summary>
        public double Price { get; set; }

        /// <summary>
        /// 礼品分类
        /// </summary>
        public GiftType GiftType { get; set; }

        /// <summary>
        /// 礼品图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 礼品缩略图
        /// </summary>
        public string Thumbnail { get; set; }
        #region 2021 1月11日
        /// <summary>
        /// 是否客服台礼品
        /// </summary>
        public bool? IsMPGift { get; set; }
        #endregion
        #endregion

        #region 买家信息
        /// <summary>
        /// 买家Id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 买家姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 用户卡id
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 买家卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 买家手机(会员卡)
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡登记(等级名称)
        /// </summary>
        public string CardGrade { get; set; }
        #endregion

        #region 券信息
        /// <summary>
        /// crm券信息
        /// </summary>
        public string ThirdVCode { get; set; }

        public List<CouponItem> CouponList { get; set; }

        /// <summary>
        /// 发券统计
        /// </summary>
        public List<CouponSend> CouponSendList { get; set; }
        #endregion

        #region 2018-03-23新增
        /// <summary>
        /// 支付交易单号
        /// </summary>
        public string OrderTradeNo { get; set; }
        /// <summary>
        /// 支付状态
        /// </summary>
        public OrderPayStatus PayStatus { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public GiftPayType GiftPayType { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayMoney { get; set; }

        /// <summary>
        /// 支付中心订单ID
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 退款订单号
        /// </summary>
        public string RefundOrderTradeNo { get; set; }

        /// <summary>
        /// 支付流水号
        /// </summary>
        public string PaymentPlatformTradeNo { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PayTime { get; set; }

        /// <summary>
        /// 来源
        /// </summary>
        public int DataSource { get; set; }

        /// <summary>
        /// 单价(金额)
        /// </summary>
        public double UnitPrice { get; set; }
        #endregion


        #region 2018-04-19 新增
        /// <summary>
        /// 券类型
        /// </summary>
        public CouponType CouponType { get; set; } = CouponType.MallCooCoupon;
        #endregion


        #region 静安大悦城定制

        /// <summary>
        /// 礼品分类id
        /// </summary>
        public long GiftCategoryID { get; set; }

        /// <summary>
        /// 礼品分类名称
        /// </summary>
        public string GiftCategoryName { get; set; }
        #endregion

        #region 2018年7月12日 新增
        /// <summary>
        /// 是否显示领取地点
        /// </summary>
        public bool IsShowTakePlace { get; set; }

        /// <summary>
        /// 领取地点
        /// </summary>
        public string TakePlace { get; set; }
        #endregion

        #region 2018年8月20日新增
        /// <summary>
        /// 物流方式
        /// </summary>
        public ExpressType ExpressType { get; set; } = ExpressType.SelfPickUp;

        /// <summary>
        /// 发货状态
        /// </summary>
        public ShipStatus ShipStatus { get; set; } = ShipStatus.Unknow;

        /// <summary>
        /// 收件人
        /// </summary>
        public string ShippingName { get; set; }

        /// <summary>
        /// 收件人手机号
        /// </summary>
        public string ShippingMobile { get; set; }

        /// <summary>
        /// 省市区
        /// </summary>
        public string ProvincialAreas { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        public string ShippingAddress { get; set; }

        /// <summary>
        /// 快递公司编号
        /// </summary>
        public string ExpressCode { get; set; }

        /// <summary>
        /// 快递公司
        /// </summary>
        public string ExpressCompany { get; set; }

        /// <summary>
        /// 快递单号
        /// </summary>
        public string TrackingNumber { get; set; }

        /// <summary>
        ///发货时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpressTime { get; set; }
        #endregion


        #region 会员等级折扣价
        /// <summary>
        /// 是否付费会员
        /// </summary>
        public bool IsVipCard { get; set; } = false;

        /// <summary>
        /// 折扣价
        /// </summary>
        public DiscountPrice Discount { get; set; }
        #endregion

        #region 退款
        /// <summary>
        /// 退还数量
        /// </summary>
        public int RefundCount { get; set; }

        /// <summary>
        /// 退还金额
        /// </summary>
        public double RefundAmount { get; set; }

        /// <summary>
        /// 退还积分
        /// </summary>
        public double RefundBonus { get; set; }
        #endregion
        #region 优惠核心（机会）
        /// <summary>
        /// 资格优惠核心核销
        /// </summary>
        public DiscountCoreDeductStatus DiscountCoreDeductStatus { get; set; } = DiscountCoreDeductStatus.Un;
        /// <summary>
        /// 优惠核心相关参数
        /// </summary>
        public DiscountCoreDeduct DiscountCoreDeduct { get; set; }
        #endregion

        #region  小程序订阅消息
        /// <summary>
        /// 订阅授权的Id
        /// </summary>
        public string AuthApplyId { get; set; }
        #endregion

        #region 客服台兑礼记录
        /// <summary>
        /// 操作人ID
        /// </summary>
        public long? OperatorId { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }
        #endregion
        #region 优惠核心（价格）
        
        /// <summary>
        /// 金额优惠
        /// </summary>
        public DiscountDeductStatus DiscountDeductStatus;
        /// <summary>
        /// 优惠核心选择的权益
        /// </summary>
        public List<RightsModel> RightsList { get; set; }
        private double _allMoney;
        /// <summary>
        /// 总金额
        /// </summary>
        public double AllMoney
        {
            get
            {
                return _allMoney <= 0 ? PayMoney + DiscountMoney : _allMoney
;
            }
            set
            {
                _allMoney = value;
            }
        }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double DiscountMoney { get; set; } = 0;
        /// <summary>
        /// 退还优惠金额
        /// </summary>
        public double RefundDiscountMoney { get; set; } = 0;
        #endregion

        #region 客服台兑礼记录
        /// <summary>
        /// 是否核销
        /// </summary>
        public bool? IsUse { get; set; }
        /// <summary>
        ///核销券结果
        /// </summary>
        public string UseMessage { get; set; }
        /// <summary>
        ///核销时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UseTime { get; set; }
        #endregion


        #region 2023年6月5日 过期退和自动退
        /// <summary>
        /// 是否支付退款
        /// </summary>
        public bool IsRefund { get; set; } = false;
        /// <summary>
        /// 退款相关配置
        /// </summary>
        public RefundInfo RefundInfo { get; set; }
        /// <summary>
        /// 是否有退款
        /// </summary>
        public bool IsHasRefund { get; set; } = false;
        /// <summary>
        /// 券过期时间
        /// </summary>
        public DateTime? CouponExpiredMaxTime { get; set; }
        /// <summary>
        /// 不执行过期自动退
        /// </summary>
        public bool NoExpireAutoRefund { get; set; } = false;
        #endregion
        #region 2024年07月22日 备注
        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
        #endregion
    }
    /// <summary>
    /// 优惠项
    /// </summary>
    public class RightsModel
    {
        /// <summary>
        /// 订单记录字段
        /// </summary>
        public string OrderRecord { get; set; }
        /// <summary>
        /// 优惠项编号 非必填 该规则下具体优惠项唯一id，核销时使用
        /// </summary>
        public string RightsID { get; set; }
        /// <summary>
        ///   优惠项名称 必填 优惠项名称如（300积分抵扣xx元）； 缴费、快照页、详情页 优惠名称（如：商场补贴）；
        /// </summary>
        public string RightsName { get; set; }
        /// <summary>
        ///     优惠金额 必填 金额时长至少二选一 金额单位分
        /// </summary>
        public int Amount { get; set; }
    }
    /// <summary>
    /// 券信息
    /// </summary>
    public class CouponItem
    {
        /// <summary>
        /// 猫酷券码
        /// </summary>
        public string MallCooVCode { get; set; }

        /// <summary>
        /// 猫酷券ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券过期时间
        /// </summary>
        public DateTime ExpiredTime { get; set; }
        /// <summary>
        /// 卡券投放ID
        /// </summary>
        public string CardVoucherRealID { get; set; }
        #region 后端展示不计入数据库
        /// <summary>
        /// 券种类
        /// </summary>
        [BsonIgnore]
        public string TypeStr { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>    
        [BsonIgnore]
        public string Name { get; set; }
        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        [BsonIgnore]
        public string UseStateStr { get; set; }
        #endregion
    }

    public class CouponSend
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 卡券投放ID
        /// </summary>
        public string CardVoucherRealID { get; set; }

        /// <summary>
        /// 券种类
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 券编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>                              
        public string Name { get; set; }

        /// <summary>
        /// 发券数量
        /// </summary>
        public int Count { get; set; }
    }
    /// <summary>
    /// 优惠
    /// </summary>
    public class DiscountCoreDeduct
    {
        /// <summary>
        /// 核销编号 非必填 规则提供核销编号，用以回滚
        /// </summary>
        public string RightsID { get; set; }
        /// <summary>
        /// 核销的唯一标识
        /// </summary>
        public string SerialNo { get; set; }
        /// <summary>
        /// 回滚编号
        /// </summary>
        public string OrderRecord { get; set; }
    }
}
