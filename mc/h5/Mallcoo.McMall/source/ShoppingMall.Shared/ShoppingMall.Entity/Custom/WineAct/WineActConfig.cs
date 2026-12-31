using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 酉无忌酒局活动配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WineActConfig : BaseEntity, Repository.IEntity.IEntity<string>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 投放库存
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 活动轮次标识
        /// </summary>
        public string RoundNo { get; set; }

        /// <summary>
        /// 用户最大创建酒局数量
        /// </summary>
        public int UserLimitCount { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ActStartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ActEndTime { get; set; }
    }
}
