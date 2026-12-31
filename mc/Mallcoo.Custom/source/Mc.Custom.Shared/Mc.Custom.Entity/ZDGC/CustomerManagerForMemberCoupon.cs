using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.ZDGC
{
    /// <summary>
    /// 客户经理券
    /// </summary>
    public class CustomerManagerForMemberCoupon : LIDEntity
    {
        /// <summary>
        /// 客户经理ID
        /// </summary>
        public string CustomerID { get; set; }

        /// <summary>
        /// 客户经理姓名
        /// </summary>
        public string CustomerName { get; set; }

        /// <summary>
        /// 会员姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 会员手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 卡券ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public int CouponType { get; set; }

        /// <summary>
        /// 模板编号
        /// </summary>
        public string CouponRuleNo { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        ///启用时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EnableTime { get; set; }

        /// <summary>
        ///过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OverdueTime { get; set; }

        /// <summary>
        ///创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
