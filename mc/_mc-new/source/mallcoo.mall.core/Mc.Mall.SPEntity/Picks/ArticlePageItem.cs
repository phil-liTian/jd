using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 富文本组件
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ArticlePageItem : BasePageItem
    {
        /// <summary>
        /// 发布状态：0未发布，1已发布
        /// </summary>
        public int PublishState { get; set; }

        /// <summary>
        /// 富文本内容
        /// </summary>
        public string Content { get; set; }

        public ArticlePageItem()
        {
            PageAsse = Enum.PageAsse.Article;
        }
    }
}
