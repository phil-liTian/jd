using Mc.Park.Enum;
using Mc.Park.Enum.Task;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 订单任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderNodeTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场交易订单号 
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 车场订单状态
        /// </summary>
        public ParkOrderStatus OrderStatus { get; set; }

        /// <summary>
        /// 车牌
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 执行状态
        /// </summary>
        public ProcessState ProcessState { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 备注信息
        /// </summary>
        public string Memo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public OrderNodeTask()
        {
            ProcessState = ProcessState.Wait;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
