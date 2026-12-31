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
    /// 待处理事项
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Todo : BaseClass,IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 所属类型
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 事项名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 事项描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 跳转链接
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }


        public Todo()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Enum.Status.Normal;
        }
    }
}
