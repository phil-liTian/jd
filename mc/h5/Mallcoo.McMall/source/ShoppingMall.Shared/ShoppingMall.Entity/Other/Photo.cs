using System;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;

namespace ShoppingMall.Entity
{
    /// <summary>
    ///图片
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Photo : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///图片类型
        /// </summary>
        public PhotoType Type { get; set; }

        /// <summary>
        ///关联ID
        /// </summary>
        public long RID { get; set; }

        /// <summary>
        ///关联排序
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 是否默认图片(封面...)
        /// </summary>
        public bool IsDefault { get; set; }

        /// <summary>
        ///图片相对路径
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 图片宽度
        /// </summary>
        public int Width { get; set; }

        /// <summary>
        /// 图片高度
        /// </summary>
        public int Height { get; set; }

        /// <summary>
        ///状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public Photo()
        {
            CreateTime = DateTime.Now;
            Status = Mallcoo.Lib.Enum.Status.Normal;
        }
    }

}
