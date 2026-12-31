using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.BI.Library.Entity
{
    /// <summary>
    /// 会员数
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CardMemberDailyCount : BaseEntity
    {
        /// <summary>
        /// 新增会员数
        /// </summary>
        public int Count { get; set; }
      
    }
}
