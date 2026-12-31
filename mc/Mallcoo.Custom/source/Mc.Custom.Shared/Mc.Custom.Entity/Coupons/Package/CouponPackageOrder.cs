using Mc.Custom.Enum.Coupons;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons.Package
{
    /// <summary>
    /// 券包订单
    /// </summary>
    public class CouponPackageOrder : LAPIMallCardAndUserEntity
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 礼包ID
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 礼包名称
        /// </summary>
        public string RuleName { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PayTime { get; set; }

        /// <summary>
        /// 支付过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpiredTime { get; set; }

        /// <summary>
        /// 礼包金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 券发放状态
        /// </summary>
        public SendCouponStatus SendCouponStatus { get; set; } = SendCouponStatus.Not;

        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 状态(撤销|-1,待支付|1,已支付|2, 超时|-2)
        /// </summary>
        public PayOrderStatus PayOrderStatus { get; set; }

        /// <summary>
        /// 订单交易编号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 支付平台交易编号
        /// </summary>
        public string PaymentPlatformTradeNo { get; set; }

        /// <summary>
        /// 支付中心订单ID
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        /// 支付中心退款订单ID
        /// </summary>
        public string RefundOrderID { get; set; }

        /// <summary>
        /// 发放券包详情
        /// </summary>
        public List<SendCoupon> SendCoupons { get; set; }
    }

    /// <summary>
    /// 可选券
    /// </summary>
    public class SendCoupon
    {
        /// <summary>
        /// 礼包ID
        /// </summary>
        public string PackageID { get; set; }
        /// <summary>
        /// 礼包名称
        /// </summary>
        public string PackageName { get; set; }

        /// <summary>
        /// 个数(从指定可选券中选择的券的个数)
        /// </summary>
        public int Num { get; set; }

        /// <summary>
        /// 可选券
        /// </summary>
        public List<SendCouponDetail> SendCouponDetails { get; set; }

        /// <summary>
        /// 券选择种类（默认全部选择）
        /// </summary>
        public NumType NumType { get; set; } = NumType.All;
    }

    /// <summary>
    /// 券包投放的券
    /// </summary>
    public class SendCouponDetail
    {
        /// <summary>
        /// 券规则ID
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// 发券辅助
        /// </summary>
        public string TraceID { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public string VoucherTypeName { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public int VoucherType { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutInID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string VorcherName { get; set; }

        /// <summary>
        /// 生效时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EffectTime { get; set; }



        /// <summary>
        /// 有效期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpiredTime { get; set; }

        /// <summary>
        /// 每次发放数量
        /// </summary>
        public int Count { get; set; } = 1;

        /// <summary>
        /// 券码集合
        /// </summary>
        public List<string> VCodes { get; set; }

        /// <summary>
        /// 券发放状态
        /// </summary>
        public SendCouponStatus Status { get; set; }

        /// <summary>
        /// 券发放失败log
        /// </summary>
        public string Log { get; set; }
    }
}
