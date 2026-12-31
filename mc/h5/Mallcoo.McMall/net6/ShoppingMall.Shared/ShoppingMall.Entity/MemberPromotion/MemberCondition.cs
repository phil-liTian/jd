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
        /// 勋章/卡级Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 勋章/卡级名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 是否是付费会员
        /// </summary>
        public bool IsPro { get; set; }

        /// <summary>
        /// 付费会员自定义名称
        /// </summary>
        public string Title { get; set; }
    }
}
