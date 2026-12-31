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
    ///角色实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Role : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        
        /// <summary>
        ///角色名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///描述
        /// </summary>
        public string Desc { get; set; }
        
        /// <summary>
        /// 角色类型
        /// </summary>
        public RoleType RoleType { get; set; }

        /// <summary>
        /// 所在商场ID（为0表示：通用角色）
        /// </summary>
        public long? MallID { get; set; }

        /// <summary>
        /// 所在商场名称（老版本里面冗余字段）
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 所在集团ID
        /// </summary>
        public long? MallGroupID { get; set; }

        /// <summary>
        /// 所在集团名称
        /// </summary>
        public string MallGroupName { get; set; }

        /// <summary>
        /// 自定义角色的用户ID
        /// </summary>
        public long? CmsUserID { get; set; }

        /// <summary>
        /// 自定义角色的用户名称
        /// </summary>
        public string CmsUserName { get; set; }

        /// <summary>
        ///权限列表
        /// </summary>
        public List<long> PermissionIDList { get; set; }

        /// <summary>
        /// 是否为管理员
        /// </summary>
        //public bool IsAdmin { get; set; }
        
        /// <summary>
        /// 创建日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新日期(数据同步依赖字段)
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 选择站点List
        /// </summary>
        public List<long> SiteIDList { get; set; }

        /// <summary>
        /// 角色构造函数
        /// </summary>
        public Role()
        {
            UpdateTime = DateTime.Now;
            CreateTime = DateTime.Now;
            PermissionIDList = new List<long>();
            SiteIDList = new List<long>();
        }
    }
}
