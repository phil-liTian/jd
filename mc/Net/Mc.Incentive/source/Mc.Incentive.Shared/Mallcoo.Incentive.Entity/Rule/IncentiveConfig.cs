using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity
{
    /// <summary>
    /// 满赠配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class IncentiveConfig : BaseEntity_Long
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 消费叠加使用限制（true：不能叠加，false：可以叠加）
        /// 注：指的是同一小票只能在一个活动中使用，使用后不能再到其它活动使用
        /// </summary>
        public bool CantStackConsume { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public IncentiveConfig()
        {
            CantStackConsume = false;
        }
    }
}
