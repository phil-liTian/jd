using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.Promotion.ActivityEntity
{
    /// <summary>商场活动用户身份的汇总计数，Title 保存身份值。</summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ActivityLabelSummary : IEntity<ObjectId>
    {
        [BsonId]
        public ObjectId ID { get; set; }

        public long MallID { get; set; }

        /// <summary>用户身份值，对应 ActivityEntity.UserIdentity 的常量。</summary>
        public string Title { get; set; } = string.Empty;

        public long ActivityCount { get; set; }

        public int Sort { get; set; }
    }
}
