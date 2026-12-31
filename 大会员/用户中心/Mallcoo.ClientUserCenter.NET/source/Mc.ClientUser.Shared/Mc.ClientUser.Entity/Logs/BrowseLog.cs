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
    /// 浏览日志
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BrowseLog : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        ///cms用户ID
        /// </summary>
        public long CMSUserID { get; set; }

        /// <summary>
        ///cms用户姓名
        /// </summary>
        public string CMSUserName { get; set; }
        /// <summary>
        ///项目ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///查看内容
        /// </summary>
        public object Content { get; set; }

    }
}
