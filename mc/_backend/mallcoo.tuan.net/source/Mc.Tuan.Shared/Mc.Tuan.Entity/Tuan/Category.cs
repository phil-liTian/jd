using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 团购分类
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class Category : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 父分类Id
        /// </summary>
        public int ParentId { get; set; }

        public long MallId { get; set; }

        public string Name { get; set; }
        /// <summary>
        /// 团购数量
        /// </summary>
        public int TuanCount { get; set; }
        /// <summary>
        /// 是否列表内显示
        /// </summary>
        public bool InList { get; set; }
        /// <summary>
        /// 排序权重
        /// </summary>
        public int Weight { get; set; }
        /// <summary>
        /// 推荐图片地址
        /// </summary>
        [Obsolete]
        public string Image { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Des { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        public Category()
        {
            ParentId = 0;
            InList = true;
            Status = Status.Normal;
        }
    }
}
