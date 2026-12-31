using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Entity
{
    /// <summary>
    /// 微信分享
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class WeixinRelay
    {
        /// <summary>
        /// 分享图片
        /// </summary>
        public string Photo;

        /// <summary>
        /// 转发标题
        /// </summary>
        public string Title;

        /// <summary>
        /// 转发内容
        /// </summary>
        public string Content;

        /// <summary>
        /// 转发链接
        /// </summary>
        public string Url;
    }
}
