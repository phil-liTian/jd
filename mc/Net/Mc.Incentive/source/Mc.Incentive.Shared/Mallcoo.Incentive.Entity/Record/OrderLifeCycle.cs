using Mc.Incentive.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity.Record
{
    /// <summary>
    /// 订单生命周期表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderLifeCycle : IEntity<string>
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
        public long MallID { get; set; }

        /// <summary>
        /// 满赠订单ID(IncentiveOrder._id)
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号(IncentiveOrder.OrderNumber)
        /// </summary>
        public string OrderNumber { get; set; }

        /// <summary>
        /// 订单操作类型
        /// </summary>
        public OrderOperationType OrderOperationType { get; set; }
        
        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatingID { get; set; }

        /// <summary>
        /// 操作人姓名
        /// </summary>
        public string OperatingName { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperatingTime { get; set; }

        /// <summary>
        /// 操作描述
        /// </summary>
        public string OperatingMsg;
    }
}
