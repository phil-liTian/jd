using Mc.Mall.Enum;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Raven.Data.Entity;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 订单表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Order : BaseMallEntity
    {
        //订单ID为基类中的long ID

        /// <summary>
        /// 订单编号（创建订单时按照一定规则生成）
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 支付单编号（创建支付单成功后，由支付中心返回）
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 第三方支付单号（支付成功后可能会有）
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 市场价 / 原价
        /// </summary>
        public double MarketPrice { get; set; }

        /// <summary>
        /// 折扣单价(通过某些优化活动，打折掉的金额，包含券优惠)
        /// </summary>
        public double DiscountPrice { get; set; }

        /// <summary>
        /// 券优惠
        /// </summary>
        public double CouponDiscountPrice { get; set; }

        /// <summary>
        /// 订单原始总价格 活动期间取cashPrice, 非活动期间取OriginalPrice
        /// </summary>
        public double TotalPriceOriginal { get; set; }

        /// <summary>
        /// 订单总价格（用户实际支付的价格） -  1. 会减去切换卡级的补偿金额  2. 减去券优惠的部分 3...
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 订单总积分（用户实际扣除的积分）
        /// </summary>
        public double TotalPoint { get; set; }

        /// <summary>
        /// 支付平台返回的实际支付金额
        /// </summary>
        public double PayPrice { get; set; }

        /// <summary>
        /// 购买方式
        /// </summary>
        public BuyTheWayType BuyTheWayType { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public PaymentType PaymentType { get; set; }

        /// <summary>
        /// 金额 支付方式（仅付钱时，此列有值）
        /// </summary>
        public PayType? CashType { get; set; }

        /// <summary>
        /// 订单支付时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PaymentTime { get; set; }

        /// <summary>
        /// 生效时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 到期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 购买时的卡级ID
        /// </summary>
        public long CardLevelID { get; set; }

        /// <summary>
        /// 购买的付费会员规格ID
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// 有效期类别
        /// </summary>
        public IndateType IndateType { get; set; }

        #region 相对有效期【IndateType.RelativeCycle】
        /// <summary>
        /// 有效期（周期）
        /// </summary>
        public ValidDate ValidDate { get; set; }
        #endregion

        #region 固定日期【IndateType.Fixed】
        /// <summary>
        /// 固定日期[开始]
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FixedDateBegin { get; set; }

        /// <summary>
        /// 固定日期[结束]
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FixedDateEnd { get; set; }
        #endregion

        #region 用户会员基本信息
        /// <summary>
        /// 用户ID / 下单人ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户姓名 / 下单人姓名
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 身份证号
        /// </summary>
        public string IDNumber { get; set; }

        /// <summary>
        /// 真实姓名（与“身份证号”对应）
        /// </summary>
        public string RealName { get; set; }
        #endregion

        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStatus OrderStatus { get; set; }

        /// <summary>
        /// 订单处理状态
        /// </summary>
        public OrderProcessStatus OrderProcessStatus { get; set; }

        /// <summary>
        /// 兑换码明细ID
        /// </summary>
        public long RedeemCodeDetailID { get; set; }

        /// <summary>
        /// 业务来源ID
        /// 【非必填】
        /// </summary>
        public int BusinessSourceID { get; set; }

        /// <summary>
        /// 业务来源自定义数据
        /// 【非必填】
        /// </summary>
        public string BusinessSourceData { get; set; }

        /// <summary>
        /// 回调地址
        /// </summary>
        public string RedirectURL { get; set; }

        /// <summary>
        /// 付费会员操作类型
        /// </summary>
        public MemberPlusOperateType OperateType { get; set; }

        #region 退款相关字段
        /// <summary>
        /// 退款状态
        /// </summary>
        public RefundState RefundState { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        public AuditState AuditState { get; set; }
        #endregion

        public Order()
        {
            var nowTime = DateTime.Now;
            CreateTime = nowTime;
            UpdateTime = nowTime;
            Status = 1;
        }
    }
}
