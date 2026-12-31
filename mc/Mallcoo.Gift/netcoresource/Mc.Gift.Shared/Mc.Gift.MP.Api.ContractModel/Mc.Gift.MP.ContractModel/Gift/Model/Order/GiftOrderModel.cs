using Mc.Gift.Enum;
using Mc.Gift.MP.ContractModel.Gift.Model.Info;
using Mc.Gift.MP.ContractModel.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Order
{
    public class GiftOrderModel
    {
        #region 订单基础信息
        /// <summary>
        /// ID
        /// </summary>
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

        public string StatusName { get { return Status.GetDesc(); } }


        /// <summary>
        /// 发券状态
        /// </summary>
        public SendCouponStatus SendCouponStatus { get; set; } = SendCouponStatus.UnSendCoupon;
        /// <summary>
        /// 发券状态
        /// </summary>
        public string SendCouponStatusName { get { return SendCouponStatus.GetDesc(); } }

        /// <summary>
        /// 扣费状态(当前只有积分)
        /// </summary>
        public ReduceFeeStatus ReduceFeeStatus { get; set; } = ReduceFeeStatus.UnKnow;

        /// <summary>
        /// 扣费状态(当前只有积分)
        /// </summary>
        public string ReduceFeeStatusName { get { return ReduceFeeStatus.GetDesc(); } }

        /// <summary>
        /// 兑换渠道
        /// </summary>
        public ExchangeSource ExchangeSource { get; set; } = ExchangeSource.UserClient;

        /// <summary>
        /// 扣费状态(当前只有积分)
        /// </summary>
        public string ExchangeSourceName { get { return ExchangeSource.GetDesc(); } }

        /// <summary>
        ///订单创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///订单更新时间
        /// </summary>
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
        /// 扣费状态(当前只有积分)
        /// </summary>
        public string CurrencyTypeName { get { return CurrencyType.GetDesc(); } }

        /// <summary>
        /// 售价(积分等)
        /// </summary>
        public double Price { get; set; }

        /// <summary>
        /// 礼品分类
        /// </summary>
        public GiftType GiftType { get; set; }

        /// <summary>
        /// 礼品分类
        /// </summary>
        public string GiftTypeName { get { return DataDict.GiftTypeDict[GiftType]; } }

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

        public List<CouponItemModel> CouponList { get; set; }

        /// <summary>
        /// 发券统计
        /// </summary>
        public List<CouponSendModel> CouponSendList { get; set; }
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
        /// 扣费状态(当前只有积分)
        /// </summary>
        public string PayStatusName { get { return PayStatus.GetDesc(); } }

        /// <summary>
        /// 支付方式
        /// </summary>
        public GiftPayType GiftPayType { get; set; }

        /// <summary>
        /// 扣费状态(当前只有积分)
        /// </summary>
        public string GiftPayTypeName { get { return GiftPayType.GetDesc(); } }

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
        /// 扣费状态(当前只有积分)
        /// </summary>
        //public string PayTypeName { get { return PayType.GetDesc(); } }
        /// <summary>
        /// 支付时间
        /// </summary>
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
        /// <summary>
        ///券类型
        /// </summary>
        public string CouponTypeName { get { return CouponType.GetDesc(); } }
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
        ///物流方式
        /// </summary>
        public string ExpressTypeName { get { return ExpressType.GetDesc(); } }

        /// <summary>
        /// 发货状态
        /// </summary>
        public ShipStatus ShipStatus { get; set; } = ShipStatus.Unknow;
        /// <summary>
        ///物流方式
        /// </summary>
        public string ShipStatusName { get { return ShipStatus.GetDesc(); } }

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
        public DiscountPriceModel Discount { get; set; }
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
        ///物流方式
        /// </summary>
        public string DiscountCoreDeductStatusName { get { return DiscountCoreDeductStatus.GetDesc(); } }
        /// <summary>
        /// 优惠核心相关参数
        /// </summary>
        public DiscountCoreDeductModel DiscountCoreDeduct { get; set; }
        #endregion

        #region  小程序订阅消息
        /// <summary>
        /// 订阅授权的Id
        /// </summary>
        public string AuthApplyId { get; set; }
        #endregion
        #region 优惠核心（价格）

        /// <summary>
        /// 金额优惠
        /// </summary>
        public DiscountDeductStatus DiscountDeductStatus;

        /// <summary>
        /// 金额优惠状态
        /// </summary>
        public string DiscountDeductStatusName { get { return DiscountDeductStatus.GetDesc(); } }
        /// <summary>
        /// 优惠核心选择的权益
        /// </summary>
        public List<RightsDtoModel> RightsList { get; set; }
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
        /// 操作人ID
        /// </summary>
        public long? OperatorId { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }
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
        public RefundInfoModel RefundInfo { get; set; }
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
        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
    }
}
