using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 微信永久素材（不含图文素材）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WeixinMaterial : BaseCommonEntity
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 源素材url
        /// </summary>
        public string SourceUrl { get; set; }

        #region 微信字段
        /// <summary>
        /// 媒体文件类型，分别有图片（image）、语音（voice）、视频（video）和缩略图（thumb）
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// 新增的永久素材的media_id
        /// </summary>
        public string Media_id { get; set; }
        /// <summary>
        /// 新增的图片素材的图片URL（仅新增图片素材时会返回该字段）
        /// </summary>
        public string Url { get; set; }
        #endregion
    }
}
