using Mc.MemberPro.Enum.Member;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    ///券权益
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponRightsSet : BaseMallEntity
    {
        /// <summary>
        /// 券类型 1|代金券
        /// </summary>
        public int CouponType { get; set; }

        /// <summary>
        /// 券使用限制  1:每天x张|2:每次(单)x张|0:不限
        /// </summary>
        public int CouponLimitType { get; set; } = 0;

        /// <summary>
        /// 券使用限制 设定每天使用张数
        /// </summary>
        public int CouponUseNumber { get; set; }

        /// <summary>
        /// 券使用限制 设定每次使用张数
        /// </summary>
        public int CouponUseNumberEverytime { get; set; }

        /// <summary>
        /// 是否智选
        /// </summary>
        public bool IsIntellegent { get; set; }

        /// <summary>
        /// 无参构造
        /// </summary>
        public CouponRightsSet()
        {
            CouponType = 1;
        }
    }

}
