using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity.CheckIn
{
    [BsonIgnoreExtraElements]
    /// <summary>
    /// 集团签到索引
    /// </summary>
    public class GroupCheckinUniqueIndex : IEntity<string>
    {
        /// <summary>
        /// 签到唯一索引
        /// </summary>
        [BsonId]
        public string ID { get; set; }
    }
}
