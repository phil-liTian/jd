using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity
{
    public class GoodsTagBindUserInfo : IEntity<String>
    {
        /// <summary>
        /// 主键   useId+GoodsTagConfigId
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// GoodsTag配置Id
        /// </summary>
        public long GoodsTagConfigId { get; set; }

        /// <summary>
        /// 用户Id
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
