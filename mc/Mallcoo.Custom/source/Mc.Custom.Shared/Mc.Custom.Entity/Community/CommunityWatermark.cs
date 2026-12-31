using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Community
{
    /// <summary>
    ///新天地-社群水印贴纸配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CommunityWatermark : LBaseMPEntity
    {
        /// <summary>
        /// 选项图片
        /// </summary>
        public string OptionPhoto { get; set; }
        /// <summary>
        /// 水印
        /// </summary>
        public string Watermark { get; set; }
        /// <summary>
        /// 水印名称
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        public long Rank { get; set; }
    }
}
