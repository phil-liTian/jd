using Mc.Gift.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Entity
{
    /// <summary>
    /// 礼品退款订单
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class GiftRefundOrder : IAutoIncr<long>
    {
        #region 退款单基本信息
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundNo { get; set; }
        /// <summary>
        /// 订单id
        /// </summary>
        public long OrderId { get; set; }
        /// <summary>
        /// 交易订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 退款状态
        /// </summary>
        public RefundOrderStatus Status { get; set; }
        /// <summary>
        /// 退款原因
        /// </summary>
        public string RefundReason { get; set; }
        /// <summary>
        /// 退款类型
        /// </summary>
        public RefundOrderType RefundOrderType { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public GiftPayType GiftPayType { get; set; }
        #endregion
        #region 礼品信息
        /// <summary>
        /// 礼品ID
        /// </summary>
        public long GiftID { get; set; }

        /// <summary>
        /// 礼品编号
        /// </summary>
        public string GiftNo { get; set; }

        /// <summary>
        /// 礼品名称
        /// </summary>
        public string GiftName { get; set; }
        /// <summary>
        /// 礼品分类名称
        /// </summary>
        public string GiftCategoryName { get; set; }

        /// <summary>
        /// 物流方式
        /// </summary>
        public ExpressType ExpressType { get; set; } = ExpressType.SelfPickUp;
        #endregion
        #region 用户信息
        /// <summary>
        /// 买家Id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 买家姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 买家卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 买家手机
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 退款数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 来源
        /// </summary>
        public int DataSource { get; set; }
        #endregion
        #region  券
        /// <summary>
        /// 发券状态
        /// </summary>
        public ReturnStatus ReturnCouponStatus { get; set; }
        #endregion
        #region 积分
        /// <summary>
        /// 退还积分
        /// </summary>
        public double RefundBonus { get; set; }
        /// <summary>
        /// 退还积分状态
        /// </summary>
        public ReturnStatus ReturnBonusStatus { get; set; } = ReturnStatus.None;
        #endregion
        #region 支付
        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType? PayType { get; set; }

        /// <summary>
        /// 退还金额
        /// </summary>
        public double RefundAmount { get; set; }
        /// <summary>
        /// 退还积分状态
        /// </summary>
        public ReturnStatus ReturnAmountStatus { get; set; } = ReturnStatus.None;
        /// <summary>
        /// 退款目标
        /// </summary>
        public OrderRefundTarget RefundTarget { get; set; }
        #endregion
        #region 资格优惠
        /// <summary>
        /// 优惠核心相关参数
        /// </summary>
        public DiscountCoreDeduct DiscountCoreDeduct { get; set; }
        /// <summary>
        /// 资格优惠核心核销
        /// </summary>
        public ReturnStatus ReturnDiscountCoreStatus { get; set; } = ReturnStatus.None;
        #endregion
        #region 金额优惠
        /// <summary>
        /// 优惠核心选择的权益
        /// </summary>
        public List<RightsModel> RightsList { get; set; }
        /// <summary>
        /// 资格优惠核心核销
        /// </summary>
        public ReturnStatus ReturnDiscountStatus { get; set; } = ReturnStatus.None;

        /// <summary>
        /// 退还金额
        /// </summary>
        public double RefundDiscountMoney { get; set; }
        #endregion
        #region 时间
        /// <summary>
        ///申请时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///订单更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 退款时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RefundTime { get; set; }
        #endregion
        #region 审核
        /// <summary>
        /// 审核信息
        /// </summary>
        public OperateInfo AuditInfo { get; set; }
        /// <summary>
        /// 标记信息
        /// </summary>
        public OperateInfo OperateInfo { get; set; }

        #endregion
        /// <summary>
        /// 执行退款时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteRefundTime { get; set; }
    }
    /// <summary>
    /// 审核信息
    /// </summary>
    public class OperateInfo
    {
        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorId { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }
        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperateTime { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
    }
}
