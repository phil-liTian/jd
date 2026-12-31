using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Entity
{
    /// <summary>
    ///图片
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class Photo : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///图片类型
        /// </summary>
        public PhotoType Type;

        /// <summary>
        ///关联ID
        /// </summary>
        public long RID;

        /// <summary>
        ///图片相对路径
        /// </summary>
        public string Url;
        /// <summary>
        /// 图片宽度
        /// </summary>
        public int Width;
        /// <summary>
        /// 图片高度
        /// </summary>
        public int Height;

        /// <summary>
        ///状态
        /// </summary>
        public Status Status;

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime;

        /// <summary>
        /// 
        /// </summary>
        public Photo()
        {
            CreateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
