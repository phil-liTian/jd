using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{

    /// <summary>
    /// 会员相关条件
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberCondition
    {
        /// <summary>
        /// 勋章Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 勋章名称
        /// </summary>
        public string Name { get; set; }
    }
}
