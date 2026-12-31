using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity.Relation
{
    /// <summary>
    /// 用户满足满赠活动条件的对应关系（按要求更新）（暂时废弃）
    /// </summary>
    [BsonIgnoreExtraElements]
    [Obsolete]
    public class UserMeetIBRRelation : IAutoIncr<string>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 满足条件的金额（没有为0）
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 满足条件的积分（没有为0）
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 满足条件的消费笔数（没有为0）
        /// </summary>
        public int ItemCount { get; set; }

        /// <summary>
        /// 满足条件的消费小票ID集合
        /// </summary>
        public List<long> SmallTicketIDList { get; set; }

        /// <summary>
        /// 当前对应关系是否过期（true：已过期，若过期则需要重新计算满足当前满赠条件的相关数据并修改进来）
        /// </summary>
        public bool IsOverDue { get; set; }

        /// <summary>
        /// 创建时间（默认为一个小时过期，若超过一小时则需要重新计算满足当前满赠条件的相关数据并修改进来）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
