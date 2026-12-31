using Mc.Custom.Enum.Coupon;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class HXDCouponRecord : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// UID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreatTime { get; set; }

        /// <summary>
        /// 券规则类型 2:单日 ；1:单笔 ； 3:活动期间
        /// </summary>
        public HXCCouponRuleType RuleType { get; set; }

        /// <summary>
        /// 券类型 为空默认 代金券
        /// </summary>
        public HXCCouponType? CouponType { get; set; } = HXCCouponType.Vouchers;

        /// <summary>
        /// 券核销结果 0/1 核销成功
        /// </summary>
        public HXCCouponRecordStatus? RecordStatus { get; set; }

        ///// <summary>
        ///// 是否是撤销退款记录 0|非  ； 1|是
        ///// </summary>
        //public bool? isRefund { get; set; }

        /// <summary>
        /// 退单类型 异常退单，正常退单
        /// </summary>
        public HXCRefundCouponType? RefundType { get; set; }


        /// <summary>
        /// 已抵扣金额
        /// </summary>
        public double AmountDeducted { get; set; }

        /// <summary>
        /// POS机编号【选填】【第三方核销的时候传入的】
        /// </summary>
        public string POSID { get; set; }

        /// <summary>
        /// 流水号【选填】【第三方核销的时候传入的】
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 订单编号【选填】【第三方核销的时候传入的】
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 退单号
        /// </summary>
        public string RefundOrderNo { get; set; }

        /// <summary>
        /// 退单流水号
        /// </summary>
        public string RefundTradeSerialNo { get; set; }

        /// <summary>
        /// 更新单号记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateOrderNoTime { get; set; }

        /// <summary>
        /// 退单记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RefundTime { get; set; }

        /// <summary>
        /// 更新退单号记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateRefundOrderNoTime { get; set; }

        /// <summary>
        /// 券码信息集合
        /// </summary>
        public List<HXDBatchUseByVCodes_In> UseInfoList { get; set; }

        /// <summary>
        /// 券码 撤销核销 信息集合
        /// </summary>
        public List<HXDCancelUseByVCodes> CancelUseList { get; set; }

    }

    /// <summary>
    /// 批量核销卡券 入参
    /// </summary>
    public class HXDBatchUseByVCodes_In
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }
    }

    public class HXDCancelUseByVCodes
    {
        //
        // 摘要:
        //     用户ID
        public long UserID { get; set; }
        //
        // 摘要:
        //     券码
        public string VCode { get; set; }
        //
        // 摘要:
        //     券ID
        public long CVIID { get; set; }
        //
        // 摘要:
        //     券模板ID
        public long CVRID { get; set; }
        //
        // 摘要:
        //     操作是否成功
        public bool IsSuccess { get; set; }

        //
        // 摘要:
        //     类型
        public int Code { get; set; }
        //
        // 摘要:
        //     操作描述
        public string Msg { get; set; }

    }
}
