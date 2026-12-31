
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
    /// 保时捷服务单task表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PorscheOrderTask : IEntity<string>
    {
        /// <summary>
        /// 
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 猫酷车场ID
        /// </summary>
        public long MCPID { get; set; }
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
        /// 执行时间
        /// </summary>
        public DateTime NextRunTime { get; set; }
        /// <summary>
        /// 执行次数
        /// </summary>
        public int RunCount { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string Error { get; set; }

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
        /// 版本
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public PorscheOrderTask()
        {
            ProcessState = ProcessState.Wait;
            RunCount = 0;
            NextRunTime = DateTime.Now.AddMinutes(10);
            CreateTime = DateTime.Now;
        }
    }
}
