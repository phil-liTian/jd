using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 活动商场限制记录
    /// </summary>
    public class MallActivityLimitRecord : IEntity<string>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 商场ID集合
        /// </summary>
        public List<long> MallIDList { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string Creater { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 构造
        /// </summary>
        public MallActivityLimitRecord()
        {
            CreateTime = DateTime.Now;
        }
    }
}
