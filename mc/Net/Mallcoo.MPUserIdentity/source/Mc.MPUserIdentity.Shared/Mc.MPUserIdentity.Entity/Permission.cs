using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using Mc.MPUserIdentity.Enum;

namespace Mc.MPUserIdentity.Entity
{
    /// <summary>
    ///权限实体类
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Permission : IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 站点ID
        /// </summary>
        public int SiteID { get; set; }

        /// <summary>
        /// 父权限ID
        /// </summary>
        public long? ParentID { get; set; }

        /// <summary>
        /// 权限名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
        
        /// <summary>
        /// 构造函数
        /// </summary>
        public Permission()
        {
            SiteID = 1;//设置默认
        }
    }
}
