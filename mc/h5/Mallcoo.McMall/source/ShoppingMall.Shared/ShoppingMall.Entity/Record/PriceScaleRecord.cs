using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Record
{
    /// <summary>
    /// 批量设置公共商品价格 比例记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PriceScaleRecord : BaseEntity,IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        public long ChannelID { get; set; }

        /// <summary>
        /// 设置比例
        /// </summary>
        public double Scale { get; set; }

        /// <summary>
        /// 设置比例类型
        /// </summary>
        public ScaleType ScaleType { get; set; }

        public PriceScaleRecord() {
            ScaleType = ScaleType.Point;
        }
    }
}
