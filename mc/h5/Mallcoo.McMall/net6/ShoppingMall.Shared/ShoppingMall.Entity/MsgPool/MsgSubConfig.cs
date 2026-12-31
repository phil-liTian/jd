using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.MsgPool
{
    /// <summary>
    /// 消息订阅配置
    /// </summary>
    public class MsgSubConfig:BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 分销商表Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品渠道来源
        /// </summary>
        public ProductSource3TP ProductSource { get; set; }

    }
}
