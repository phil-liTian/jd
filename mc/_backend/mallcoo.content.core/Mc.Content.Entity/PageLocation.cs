using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Entity
{
    /// <summary>
    /// 页面位置关系配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PageLocation : IAutoIncr<long>
    {
        /// <summary>
        /// id
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 页面名称
        /// </summary>
        public string PageName { get; set; }
        /// <summary>
        /// 跳转地址
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        public PageLocation()
        {
            Status = Status.Normal;
        }

    }
}
