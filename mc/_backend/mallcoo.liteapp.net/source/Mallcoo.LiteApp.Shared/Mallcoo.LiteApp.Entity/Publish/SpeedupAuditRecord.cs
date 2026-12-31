using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    /// <summary>
    /// 加急审核记录
    /// </summary>
    public class SpeedupAuditRecord : BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// 历史ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 小程序ID
        /// </summary>
        public long MiniAppID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UserName { get; set; }
    }
}
