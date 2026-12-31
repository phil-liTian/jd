using Mc.CouponCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons
{
    public class BasicCouponInfo
    {
        public long MallID { get; set; }
        public long CardVoucherRuleID { get; set; }
        public string CardVoucherRuleNo { get; set; }
        public long UID { get; set; }
        public string Mobile { get; set; }
        public string CardNo { get; set; }
        public long CouponId { get; set; }
        public string CouponName { get; set; }
        public string VCode { get; set; }
        public string CouponType { get; set; }
        public string UseStatus { get; set; }
        public string SendTime { get; set; }
        public double Cost { get; set; }
        public string TraceID { get; set; }

        /// <summary>
        ///创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        ///创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

    }
}
