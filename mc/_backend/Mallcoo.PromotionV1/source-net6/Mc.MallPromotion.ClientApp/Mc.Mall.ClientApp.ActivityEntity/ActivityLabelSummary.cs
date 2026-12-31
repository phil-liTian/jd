using MongoDB.Bson.Serialization.Attributes;

namespace Mc.Mall.ClientApp.ActivityEntity
{
    [BsonIgnoreExtraElements]
    public class ActivityLabelSummary
    {
        public const string CollectionName = "ActivityLabelSummary";
        public long MallID { get; set; }
        public string Title { get; set; } = string.Empty;
        public long ActivityCount { get; set; }
        public int Sort { get; set; }
    }
}
