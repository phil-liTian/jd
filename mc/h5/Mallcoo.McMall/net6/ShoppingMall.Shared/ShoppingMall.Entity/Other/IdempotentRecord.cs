using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Other
{
    /// <summary>
    /// 幂等数据记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class IdempotentRecord : Repository.IEntity.IEntity<string>
    {
        /// <summary>
        ///主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 数据幂等类型
        /// </summary>
        public IdempotentType Type { get; set; }

        /// <summary>
        /// 幂等数据类型
        /// </summary>
        public string TargetID { get; set; }

        /// <summary>
        /// 幂等数据维度
        /// </summary>
        public string Dimension { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreatorTime { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public IdempotentRecord()
        {
            CreatorTime=DateTime.Now;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="targetID"></param>
        /// <param name="dimension"></param>
        public IdempotentRecord(IdempotentType type, string targetID, string dimension)
            :this()
        {
            Type = type;
            TargetID = targetID;
            Dimension = dimension;
        }
    }
}
