using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Entity.Common
{
    /// <summary>
    /// 微信分享
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WeixinRelay
    {
        /// <summary>
        /// 分享图片
        /// </summary>
        [Description("分享图片")]
        public string Photo;

        /// <summary>
        /// 转发标题
        /// </summary>
        [Description("转发标题")]
        public string Title;

        /// <summary>
        /// 转发内容
        /// </summary>
        [Description("转发内容")]
        public string Content;

    }
}
