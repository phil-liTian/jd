using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 用户ID与OneID的关联关系
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserOneIDMap : IAutoIncr<long>
    {
        ///
        public UserOneIDMap()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }

        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// UID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// OneID
        /// </summary>
        public string OneID { get; set; }

        /// <summary>
        /// 是否已注销
        /// </summary>
        public bool HasLogoff { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
    }
}
