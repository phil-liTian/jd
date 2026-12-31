using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Point
{
    /// <summary>
    /// 恒隆 定制 自助积分配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class HLPointSetting : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 首页按钮名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 首页按钮图片
        /// </summary>
        public string HomeIcon { get; set; }

        /// <summary>
        /// 是否拍照积分
        /// </summary>
        public bool IsPhotoPoint { get; set; }

        /// <summary>
        /// 是否扫码积分
        /// </summary>
        public bool IsScanPoint { get; set; }

        /// <summary>
        /// v拍照积分描述
        /// </summary>
        public string PhotoContent { get; set; }

        /// <summary>
        /// 拍照积分图片
        /// </summary>
        public string PhotoIcon { get; set; }

        /// <summary>
        /// 扫码积分图片
        /// </summary>
        public string ScanIcon { get; set; }


        /// <summary>
        /// 扫码积分描述
        /// </summary>
        public string ScanContent { get; set; }


        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }


    }
}
