using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.Statistics
{
    /// <summary>
    /// 用户最后消费及积分增加时间,索引字段 LastBonusTime，LastConsumeTime
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserUpDeStatic:IEntity<string>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 最后积分时间
        /// </summary>
        public DateTime LastBonusTime { get; set; }
        /// <summary>
        /// 最后消费时间
        /// </summary>
        public DateTime LastConsumeTime { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime UpdateTime { get; set; }

        public UserUpDeStatic()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
