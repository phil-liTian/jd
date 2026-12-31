using MongoDB.Bson.Serialization.Attributes;

namespace Mallcoo.OPService.Entity
{
    [BsonIgnoreExtraElements]
    public class WxMiniAppConfig : BaseCommonEntity
    {
        public string AppID { get; set; }
        public string AppSecrect { get; set; }

        public bool? IsOpenGetToken { get; set; }
    }
}
