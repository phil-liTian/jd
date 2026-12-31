using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.BI.Library.Entity
{
    /// <summary>
    /// 积分兑换
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberBonusUseDaily : BaseEntity
    {
        /// <summary>
        /// 积分兑换使用积分数
        /// </summary>
        [BsonRepresentation(BsonType.Double, AllowTruncation = true)]
        public long? GiftBonus { get; set; }

        /// <summary>
        /// 线上礼品兑换笔数
        /// </summary>
        public long? GiftNumber { get; set; }

    }
}
