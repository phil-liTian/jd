using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
#if NETFRAMEWORK
using Mc.PayCenter.Enum;
#endif

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 活动订单实体
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PromotionOrder : IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 报名表ID
        /// </summary>
        public long SignID { get; set; }

        /// <summary>
        /// 支付中心订单ID
        /// </summary>
        public string PayCenterOrderID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string PromotionName { get; set; }

        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 订单积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 优惠积分
        /// </summary>
        public double BenefitBouns { get; set; }
        /// <summary>
        /// 订单金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 实际支付金额
        /// </summary>
        public decimal ActualPayAmount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal BenefitAmout { get; set; }
        /// <summary>
        /// 优惠核心抵扣字段
        /// </summary>
        public string OrderRecord { get; set; }
        /// <summary>
        /// 优惠核心【券码】
        /// </summary>
        public string OrderRightsID { get; set; }
        /// <summary>
        /// 支付类型
        /// </summary>
        public PromotionPayType PayType { get; set; }

#if NETFRAMEWORK
        /// <summary>
        /// 支付渠道
        /// </summary>
        public PayChannel PayChannel { get; set; }
#else
        /// <summary>
        /// 支付渠道
        /// </summary>
        public PayType PayChannel { get; set; }
#endif

        #region 状态 差券状态、报名状态

        //如果中途某一项失败回滚逻辑

        /// <summary>
        /// 订单状态
        /// </summary>
        public PromotionOrderStatus OrderStatus { get; set; }

        /// <summary>
        /// 支付状态
        /// </summary>
        public PromotionPayState PayStatus { get; set; }

        /// <summary> 
        /// 积分状态
        /// </summary>
        public PromotionBonusStatus BonusStatus { get; set; }

        /// <summary>
        /// 发券状态
        /// </summary>
        public PromotionCouponStatus CouponStatus { get; set; }

        /// <summary>
        /// 报名状态
        /// </summary>
        public PromotionSignStatus SignStatus { get; set; }
        /// <summary>
        /// 是否已经报名[报名成功记为成功，退款不更改状态]
        /// </summary>
        public bool? IsSign { get; set; }
        #endregion

        /// <summary>
        /// 数据来源[]
        /// </summary>
        public int DataSource { get; set; }

        /// <summary>
        /// 运行状态[0:初始；1:处理中；]
        /// </summary>
        public int RunStatus { get; set; }

        /// <summary>
        /// 未支付手动取消
        /// </summary>
        public bool IsNotPayToCancel { get; set; }

        /// <summary>
        /// 待审核手动取消
        /// </summary>
        public bool IsUnAuditedToCancel { get; set; }

        #region 时间相关

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PayTime { get; set; }

        /// <summary>
        /// 过期时间（支付时才有过期时间，15分钟+10秒）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 退款时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RefundTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        #endregion

        #region 
        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 是否付费会员订单
        /// </summary>
        public bool IsSvip { get; set; }

        #endregion

        #region 20210220新增 针对单用户报名多场次多人次

        /// <summary>
        /// 父类订单号
        /// </summary>
        public string ParentOrderNo { get; set; }

        /// <summary>
        /// 场次集合 
        /// </summary>
        public List<SignSession> SignSessions { get; set; }

        /// <summary>
        /// 是否父类订单【1、是】
        /// </summary>
        public int IsParentOrder { get; set; }

        /// <summary>
        /// 是否展示【2、不展示，父类订单被拆单后不展示】
        /// </summary>
        public int IsShow { get; set; }

        /// <summary>
        /// 报名记录ID集合
        /// </summary>
        public List<long> SignIDList { get; set; }

        #endregion

        #region 针对活动接优惠核心
        /// <summary>
        /// 唯一ID 用于退优惠核心资格
        /// </summary>
        public string SerialNo { get; set; }
        /// <summary>
        /// 核销ID 用于退
        /// </summary>
        public string RightsID { get; set; }
        #endregion

        #region 增加退款功能
        /// <summary>
        /// 退款状态
        /// </summary>
        public PromotionRefundStatus RefundStatus { get; set; } = PromotionRefundStatus.NotRefund;

        /// <summary>
        /// 是否退款驳回
        /// </summary>
        public bool IsRefundRejection { get; set; } = false;

        /// <summary>
        /// 退款驳回理由
        /// </summary>
        public string RefundReason { get; set; }
        /// <summary>
        /// 退款关联任务编号
        /// </summary>
        public string RefundTaskNo { get; set; }
        /// <summary>
        /// 是否自动审核
        /// </summary>
        public bool IsAutoPassAudit { get; set; } = false;
        /// <summary>
        /// 自动审核通过截止时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? AutoAuditEndTime { get; set; }
        /// <summary>
        /// 版本
        /// </summary>
        public int Version { get; set; } = 0;
        /// <summary>
        /// 申请退款的退款时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RefundEndTime { get; set; }
        #endregion

        #region 报名审核通过时间
        /// <summary>
        /// 报名审核通过时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? SignAuditPassTime { get; set; }
        #endregion
        /// <summary>
        /// 活动是否支持退款
        /// </summary>
        public bool IsSupportRefund { get; set; } = false;
        /// <summary>
        /// 报名是否需要费用
        /// </summary>
        public bool IsNeedFee { get; set; } = false;
        /// <summary>
        /// 是否需要审核
        /// </summary>
        public bool IsAudit { get; set; } = false;
        /// <summary>
        /// 自动不通过时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? NoPassTime { get; set; }

        /// <summary>
        /// 退款申请时间【支持退款】
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RefundApplyTime { get; set; }

        /// <summary>
        /// 退款完成时间【支持退款】
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RefundComplateTime { get; set; }

        /// <summary>
        /// 是否授权[默认未授权]
        /// </summary>
        public bool IsEmpower { get; set; } = false;
        /// <summary>
        /// 授权ID
        /// </summary>
        public string AuthApplyID { get; set; }
        /// <summary>
        /// 真实姓名
        /// </summary>
        public List<ActivityRealName> RealNameList { get; set; }
        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }
        /// <summary>
        /// 身份证号
        /// </summary>
        public string IDCard { get; set; }
        /// <summary>
        /// 取消次数[更改规则]
        /// </summary>
        public int CancelQuantity { get; set; } = 0;
        /// <summary>
        /// 是否使用优惠
        /// </summary>
        public bool IsUseDiscount { get; set; } = false;
        /// <summary>
        /// 参数
        /// </summary>
        public string BusinessTaskID { get; set; }
        /// <summary>
        /// 分享人ID
        /// </summary>
        public long BusinessShareID { get; set; } = 0;

        /// <summary>
        /// 交易完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? DealComplateTime { get; set; }

        /// <summary>
        /// 是否商户创建
        /// </summary>
        public bool IsMerchantCreation { get; set; } = false;
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; } = 0;
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 是否支持过期自动退
        /// </summary>
        public bool IsAutoExpiredRefund { get; set; } = false;
        /// <summary>
        /// 自动过期退款时间
        /// </summary>
        public DateTime? AutoExpiredTime { get; set; }
        /// <summary>
        /// 自动过期退款状态【0、未处理；1、处理中；2、已处理】
        /// </summary>
        public int AutoExpiredStatus { get; set; } = 0;
        /// <summary>
        ///报名入场券是否已核销
        /// </summary>
        public bool IsConsumed { get; set; } = false;
        /// <summary>
        /// 审核驳回原因【审核驳回时赋值】
        /// </summary>
        public string AuditRefundRemark { get; set; }
        /// <summary>
        /// 订单
        /// </summary>
        public PromotionOrder()
        {
            RunStatus = 0;
            IsShow = 1;
        }

    }
    /// <summary>
    /// 真实姓名
    /// </summary>
    public class ActivityRealName
    {
        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }
        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }
        /// <summary>
        /// 身份证号
        /// </summary>
        public string IDCard { get; set; }
    }

    /// <summary>
    /// 报名场次 针对单用户报名多场次多人次
    /// </summary>
    public class SignSession
    {
        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }

        /// <summary>
        /// 报名次数
        /// </summary>
        public int Count { get; set; }
    }
}
