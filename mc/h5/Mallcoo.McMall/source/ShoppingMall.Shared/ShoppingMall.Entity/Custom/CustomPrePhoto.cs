using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 定制商品酒瓶、酒标与酒标背景合成缩略图
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomPrePhoto:BaseEntity,Repository.IEntity.IAutoIncr<long>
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
        /// 定制活动ID
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 酒标ID
        /// </summary>
        public long WineLabelID { get; set; }

        /// <summary>
        /// 酒标背景ID
        /// </summary>
        public long WineLabelBackID { get; set; }

        /// <summary>
        ///图片相对路径
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 特殊瓶型 图片相对路径
        /// </summary>
        public string SpecUrl { get; set; }


        /// <summary>
        ///状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        public CustomPrePhoto() {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Mallcoo.Lib.Enum.Status.Normal;
        }
    }
}
