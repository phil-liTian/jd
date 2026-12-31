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
    /// 会员积分
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberBonusChangeDaily : BaseEntity
    {
        /// <summary>
        /// 会员增加积分数
        /// </summary>
        [BsonRepresentation(BsonType.Double, AllowTruncation = true)]
        public long? AddBonus { get; set; }

        /// <summary>
        /// 会员使用积分数
        /// </summary>
        [BsonRepresentation(BsonType.Double, AllowTruncation = true)]
        public long? UseBonus { get; set; }

    }
}
