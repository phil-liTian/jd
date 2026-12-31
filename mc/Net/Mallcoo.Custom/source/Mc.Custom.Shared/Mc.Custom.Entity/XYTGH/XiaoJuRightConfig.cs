using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XYTGH
{
    /// <summary>
    /// 小桔权益的配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XiaoJuRightConfig:LBaseMPEntity
    {
        /// <summary>
        /// 减免金额
        /// </summary>
        public double Price { get; set; }
        /// <summary>
        /// 上限次数归零
        /// </summary>
        public TimeSpan ClearTime { get; set; } = new TimeSpan(5,0,0);
        /// <summary>
        /// 更改哪个字段
        /// </summary>
        [BsonIgnore]
        public int Type { get; set; }
    }
}
