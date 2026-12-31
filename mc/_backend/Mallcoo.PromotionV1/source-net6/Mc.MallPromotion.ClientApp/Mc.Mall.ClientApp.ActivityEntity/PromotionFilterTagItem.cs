using System;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.Mall.ClientApp.ActivityEntity
{
    /// <summary>优惠筛选标签</summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PromotionFilterTagItem
    {
        public string Title { get; set; }
        public string ExternalCode { get; set; }
        public int Sort { get; set; }
    }
}
