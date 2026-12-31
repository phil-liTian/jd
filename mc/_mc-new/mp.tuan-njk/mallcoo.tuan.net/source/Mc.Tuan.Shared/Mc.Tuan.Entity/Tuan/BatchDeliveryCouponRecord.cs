using Mc.Tuan.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 批次发券记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BatchDeliveryCouponRecord : IEntity<string>
    {
        /// <summary>
        /// 主键  订单ID
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 猫酷Mallid
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 订单项Id
        /// </summary>
        public string OrderItemID { get; set; }
        /// <summary>
        /// 批次Id
        /// </summary>
        public int BatchId { get; set; }
        /// <summary>
        /// 订单Id
        /// </summary>
        public string OrderID { get; set; }

        /// <summary>
        /// 发券结果状态
        /// </summary>
        public DeliveryCouponResultStatus Status { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 发券失败记录
        /// </summary>
        public List<DeliveryErrorRecord> ErrorRecords { get; set; }
    }



    /// <summary>
    /// 发券失败记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DeliveryErrorRecord
    {
        /// <summary>
        /// Code值
        /// </summary>
        public int ErrorCode { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string ErrorMsg { get; set; }

        //
        // 摘要:
        //     投放ID
        public long PICMID { get; set; }
        //
        // 摘要:
        //     事务ID
        public string BussinessID { get; set; }

        /// <summary>
        /// 发券结果状态
        /// </summary>
        public DeliveryCouponResultStatus SendResult { get; set; }

    }
}
