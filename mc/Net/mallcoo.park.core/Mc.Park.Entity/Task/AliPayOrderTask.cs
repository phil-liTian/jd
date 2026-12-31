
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
    /// AliPay Task表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AliPayOrderTask : IEntity<string>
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
        /// 支付宝车场编号
        /// </summary>
        public string ThirdPayParkID { get; set; }

        /// <summary>
        /// 车场交易订单号 
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 蚂蚁森林同步状态
        /// </summary>
        public Status MYStatus { get; set; }

        /// <summary>
        /// 场内支付同步状态
        /// </summary>
        public Status ParkingPayStatus { get; set; }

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
        public int MYRunCount { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ParkingPayRunCount { get; set; }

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
        public AliPayOrderTask()
        {
            MYStatus = Status.Normal;
            ParkingPayStatus = Status.Normal;
            ProcessState = ProcessState.Wait;
            MYRunCount = 0;
            ParkingPayRunCount = 0;
            NextRunTime = DateTime.Now.AddMinutes(10);
            CreateTime = DateTime.Now;
        }
    }
}
