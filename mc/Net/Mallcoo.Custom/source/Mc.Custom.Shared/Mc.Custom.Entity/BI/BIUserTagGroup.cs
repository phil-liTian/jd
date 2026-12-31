using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.BI
{
    /// <summary>
    /// BI用户标签组
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class BIUserTagGroup : LIDEntity
    {
        /// <summary>
        /// 父级ID
        /// </summary>
        public long PId { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 名称-英文
        /// </summary>
        public string Name_En { get; set; }
        /// <summary>
        /// 是否为标签组
        /// </summary>
        public bool IsTagGroup { get; set; }
        /// <summary>
        /// 是否为标签值
        /// </summary>
        public bool IsValue { get; set; }
        /// <summary>
        /// 标签值
        /// </summary>
        public string Value { get; set; }
        /// <summary>
        /// 项目别名
        /// </summary>
        public string Source { get; set; }
    }
}
