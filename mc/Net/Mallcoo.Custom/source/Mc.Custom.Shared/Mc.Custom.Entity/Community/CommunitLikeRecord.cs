using Mc.Custom.Enum.Community;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Community
{
    /// <summary>
    /// 新天地-点赞记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CommunityLikeRecord : IAutoIncr<long>
    {

        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 对应业务的ID
        /// </summary>
        public string BusinessID { get; set; }
        /// <summary>
        ///对应业务的二级ID 
        /// </summary>
        public String SubBusinessID { get; set; }
        /// <summary>
        /// 业务类型
        /// </summary>
        public BusinessType BusinessType { get; set; }
        /// <summary>
        /// 点赞时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }

}
