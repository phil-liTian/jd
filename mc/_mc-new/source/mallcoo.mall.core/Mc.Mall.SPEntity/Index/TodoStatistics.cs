using Mc.Mall.Enum;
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
    /// 待处理事项统计
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TodoStatistics:IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 代办事项ID
        /// </summary>
        public long TodoID { get; set; }

        /// <summary>
        /// 代办事项名称
        /// </summary>
        public string TodoName { get; set; }
        
        /// <summary>
        /// 跳转链接
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 代办事项数量
        /// </summary>
        public long Count { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
    }
}
