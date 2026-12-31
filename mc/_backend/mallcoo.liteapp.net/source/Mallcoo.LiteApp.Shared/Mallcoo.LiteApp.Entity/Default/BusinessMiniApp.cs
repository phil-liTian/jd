using Mallcoo.LiteApp.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mallcoo.LiteApp.Entity
{
    /// <summary>
    /// 业务默认小程序配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BusinessMiniApp : BaseEntity, IEntity<string>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 使用环境
        /// </summary>
        public UseEnvironmentType UseEnvironmentType { get; set; }

        /// <summary>
        /// 业务
        /// </summary>
        public CommonCodeBussiness CommonCodeBussiness { get; set; }

        /// <summary>
        /// 小程序主键ID
        /// </summary>
        public long MiniId { get; set; }
    }
}
