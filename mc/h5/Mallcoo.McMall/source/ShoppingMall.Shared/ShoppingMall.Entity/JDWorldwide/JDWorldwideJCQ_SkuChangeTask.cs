using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 京东全球购商品JCQ更新任务
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class JDWorldwideJCQ_SkuChangeTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 京东商品编号
        /// </summary>
        public long skuId { get; set; }

        /// <summary>
        /// 1 | 基础信息更新，由云交易商品信息变更MQ生成
        /// 2 | 价格信息变更，由云交易商品价格变更MQ生成
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExcuteCount { get; set; }

        /// <summary>
        /// 执行提示
        /// </summary>
        public string ExcuteMessage { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public JDWorldwideJCQ_SkuChangeTask()
        {
            this.UpdateTime = DateTime.Now;
        }
    }
}
