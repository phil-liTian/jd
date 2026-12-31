using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 微信广告
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WeChatAdPageItem : BasePageItem
    {
        /// <summary>
        /// 微信广告ID
        /// </summary>
        public string WeChatID { get; set; }
        /// <summary>
        /// 微信广告类型
        /// </summary>
        public int WechatAdType { get; set; } = 0;
        /// <summary>
        /// 微信广告
        /// </summary>
        public WeChatAdPageItem()
        {
            PageAsse = Enum.PageAsse.WechatAd;
        }
    }
}
