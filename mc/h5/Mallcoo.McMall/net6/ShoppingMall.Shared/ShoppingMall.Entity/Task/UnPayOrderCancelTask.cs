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
    /// 未支付订单超时自动取消任务 
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UnPayOrderCancelTask : IAutoIncr<long>
    {


        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        public long MallID { get; set; }

        public long ShopID { get; set; }

        /// <summary>
        /// 订单Id
        /// </summary>
        public long OrderId { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OrderTime { get; set; }

        /// <summary>
        /// 订单取消时间
        /// </summary>
        [BsonDateTimeOptions(Kind =DateTimeKind.Local)]
        public DateTime? CancelTime { get; set; }
    }
}
