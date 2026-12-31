using Mc.Tuan.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.Tuan.Entity.Tuan
{

    [Serializable]
    [BsonIgnoreExtraElements]
    public class TuanShareDetail :IEntity<String>
    {
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 团购Id
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 团购订单编号
        /// </summary>
        public string TuanOrderId { get; set; }

        /// <summary>
        /// 团购订单明细单号
        /// </summary>
        public string TuanOrderItemId { get; set; }

        /// <summary>
        /// 团购分账单号
        /// </summary>
        public string TuanShareOrderId { get; set; }
        /// <summary>
        /// 支付中心分账单号
        /// </summary>
        public string PayShareOrderId { get; set; }

        /// <summary>
        /// 第三方交易单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 渠道分账单号
        /// </summary>
        public string ChannelShareOrderId { get; set; }


        #region 分账相关信息

        /// <summary>
        /// 核销商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商户分账金额(分)
        /// </summary>
        public long ShareAmount { get; set; }
        /// <summary>
        /// 分账收款方名称
        /// </summary>
        public string SharePayeeName { get; set; }


        /// <summary>
        /// 商场抽佣比例（百分比）,计算的抽佣金额，向下取整
        /// </summary>
        public double MallCommissionRate { get; set; }

        /// <summary>
        /// 支付中心商场抽佣账号Id
        /// </summary>
        public long MallCommissionMchId { get; set; }

        /// <summary>
        /// 商场抽佣金额(分)
        /// </summary>
        public long MallCommissionAmount { get; set; }

        #endregion


        #region 券信息

        /// <summary>
        /// 券单价（分）
        /// </summary>
        public long CouponAmount { get; set; }

        /// <summary>
        /// 投放Id
        /// </summary>
        public long CouponPutId { get; set; }
        /// <summary>
        /// 卡券Id
        /// </summary>
        public long CouponId { get; set; }

        /// <summary>
        ///券名称
        /// </summary>
        public string CouponName { get; set; }
        /// <summary>
        ///券模板编号
        /// </summary>
        public string CouponRuleNo { get; set; }

        /// <summary>
        /// 卡券规则Id
        /// </summary>
        public long CVRID { get; set; }


        #endregion


        #region 买家信息
        /// <summary>
        /// 买家Id
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 买家手机
        /// </summary>
        public string UserMobile { get; set; }
        #endregion



        #region    状态相关

        /// <summary>
        /// 分账状态:0:无需分账  1：待分账 2：分账中  3部分分账  4：已分账
        /// </summary>
        public TuanShareStatus ShareStatus { get; set; }
        /// <summary>
        /// 提现状态： 1：不可提现，2：可提现
        /// </summary>
        public TuanWithdrawStatus WithdrawStatus { get; set; }

        /// <summary>
        /// 券状态
        /// </summary>
        public TuanCouponUseStatus CouponStatus { get; set; }
        #endregion


        #region 时间

        /// <summary>
        ///创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///下单时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OrderTime { get; set; }

        /// <summary>
        ///支付时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PayTime { get; set; }

        /// <summary>
        ///分账完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ShareSuccessTime { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UseTime { get; set; }
        /// <summary>
        ///修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        #endregion


        //冗余字段

        /// <summary>
        /// 订单名称
        /// </summary>
        public string OrderName { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 订单商品Id
        /// </summary>
        public long OrderGoodInfoId { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long GoodInfoId { get; set; }

        /// <summary>
        /// 核销类型
        /// </summary>
        public CouponVerificationType VerificationType { get; set; }

        /// <summary>
        /// 错误日志
        /// </summary>
        public string ErrMsg { get; set; }

    }
}
