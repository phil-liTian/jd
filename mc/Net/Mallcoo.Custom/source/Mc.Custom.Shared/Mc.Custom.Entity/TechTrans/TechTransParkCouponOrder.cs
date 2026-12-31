using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.TechTrans
{
    /// <summary>
    /// 科传停车券核销
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TechTransParkCouponOrder : LIDEntity
    {
        public long UID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 科传订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 科传流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 总抵扣金额
        /// </summary>
        public decimal InsteadMoney { get; set; }
        /// <summary>
        /// 券列表
        /// </summary>
        public List<Coupon> Coupons { get; set; }
        public class Coupon
        {
            public long CouponID { get; set; }
            public string VCode { get; set; }
            /// <summary>
            /// 抵扣金额
            /// </summary>
            public decimal InsteadMoney { get; set; }
        }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
