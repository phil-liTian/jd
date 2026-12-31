using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 收藏
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Favorite : IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        ///类型
        /// </summary>
        public FavoriteType Type { get; set; }

        /// <summary>
        /// 关联id
        /// </summary>
        public long RID { get; set; }

        /// <summary>
        ///创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public Favorite()
        {
            CreateTime = DateTime.Now;
        }
    }
}
