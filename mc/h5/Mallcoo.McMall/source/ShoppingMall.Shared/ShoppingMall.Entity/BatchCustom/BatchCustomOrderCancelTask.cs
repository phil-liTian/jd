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
    /// 批量定制 取消/未支付 任务 
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BatchCustomOrderCancelTask : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        public long MallID { get; set; }

        public long ShopID { get; set; }

        /// <summary>
        /// 批量定制ID
        /// </summary>
        public long OrderId { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExcuteCount { get; set; }

        /// <summary>
        /// 是否正在执行
        /// </summary>
        public bool IsProcessing { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string FailMessage { get; set; }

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

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }
    }
}
