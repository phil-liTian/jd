using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Other
{
    /// <summary>
    /// 视频
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Video : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///视频类型
        /// </summary>
        public VideoType Type { get; set; }

        /// <summary>
        ///关联ID
        /// </summary>
        public long RID { get; set; }
        /// <summary>
        ///视频相对路径
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        ///状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public Video() {
            CreateTime = DateTime.Now;
            Status = Mallcoo.Lib.Enum.Status.Normal;
        }
    }
}
