using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.Entity
{
    /// <summary>
    /// MQ队列缓存数据
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class MQTask<TEntity> : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// 0:待处理,1:已处理,2:处理失败
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 待处理数据
        /// </summary>
        public TEntity Data { get; set; }
    }
}
