using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Deposit
{

    [Serializable]
    [BsonIgnoreExtraElements]
    public class DepositCouponOrder : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal DiscountAmount { get; set; }

        public long ShopID { get; set; }
        public string ShopLogo { get; set; }
        public string ShopName { get; set; }

        public DepositCouponOrderStatus OrderStatus { get; set; }
        public string CouponRuleNo { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }
        public string CouponName { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 操作日志
        /// </summary>
        public List<OrderRecordLog> Logs { get; set; }
        public CouponUse CouponUse { get; set; }
        public decimal PayAmount { get; set; }
    }
    public class CouponUse
    {
        public int APICode { get; set; }
        public string Msg { get; set; }
    }
    public enum DepositCouponOrderStatus
    {
        [Description("支付成功")]
        Success = 0,
        [Description("支付失败")]
        Fail = 1,
        /// <summary>
        /// 核销成功
        /// </summary>
        [Description("核销成功")]
        VerificationSuccess = 2,
        /// <summary>
        /// 核销失败
        /// </summary>
        [Description("核销失败")]
        VerificationFail = 3
    }

    public class OrderRecordLog
    {
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 操作内容
        /// </summary>
        public string Operation { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
