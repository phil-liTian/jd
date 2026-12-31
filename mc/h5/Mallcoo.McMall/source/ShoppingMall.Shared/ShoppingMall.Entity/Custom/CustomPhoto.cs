using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 定制相关3D效果图片
    /// </summary>

    [BsonIgnoreExtraElements]
    public class CustomPhoto : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///关联ID
        /// </summary>
        public long RID { get; set; }


        /// <summary>
        ///图片类型
        /// </summary>
        public CustomPhotoType Type { get; set; }

        /// <summary>
        ///图片相对路径
        /// </summary>
        public string Url { get; set; }


        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public CustomPhoto() {
            CreateTime = DateTime.Now;
            Status = Mallcoo.Lib.Enum.Status.Normal;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="rid"></param>
        /// <param name="type"></param>
        /// <param name="url"></param>
        public CustomPhoto(long mallID,long rid, CustomPhotoType type,string url) {
            MallID = mallID;
            Type = type;
            RID = rid;
            Url = url;
            CreateTime = DateTime.Now;
            Status = Mallcoo.Lib.Enum.Status.Normal;
        }
    }
}
