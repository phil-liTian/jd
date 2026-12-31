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
    public class ArticlePageItemDraft : ArticlePageItem, IDraft
    {
    }
}
