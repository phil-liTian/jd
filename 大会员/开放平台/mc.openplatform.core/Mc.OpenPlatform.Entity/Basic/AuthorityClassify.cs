using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Entity
{
    /// <summary>
    /// 权限分类
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AuthorityClassify : IAutoIncr<long>
    {
        #region 常量

        /// <summary>
        /// 权限分类ID
        /// </summary>
        public const string ACID = "ACID";

        #endregion

        /// <summary>
        /// 权限分类ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 等级ID(一级这里存0，如果是二级这里就存放一级的ID)
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// 权限分类名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 创建人名称
        /// </summary>
        public string CreateName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改人ID
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        /// 最后修改人名称
        /// </summary>
        public string UpdateName { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
