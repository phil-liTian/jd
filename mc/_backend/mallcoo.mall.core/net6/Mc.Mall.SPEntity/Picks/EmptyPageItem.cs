using MongoDB.Bson.Serialization.Attributes;
using Mc.Mall.Enum;

namespace Mc.Mall.Entity
{
    [BsonIgnoreExtraElements]
    public class EmptyPageItem: BasePageItem
    {
        /// <summary>
        /// 高度
        /// </summary>
        public double Height { get; set; }
        public EmptyPageItem()
        {
            PageAsse = PageAsse.Empty;
        }
    }
}
