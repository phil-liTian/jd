using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.Bonus
{
    /// <summary>
    /// 消费关联积分测试表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ConsumeJoinBonusTest:IAutoIncr<long>
    {
        /// <summary>
        ///编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 消费积分表ID
        /// </summary>
        public long ConsumeBonusID { get; set; }
        /// <summary>
        /// 消费积分创建时间
        /// </summary>
        public DateTime ConsumeDateTime { get; set; }
    }
}
