using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.BatchCustom
{
    /// <summary>
    /// 消费积分任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BatchCustomConsumeTask : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 批量下单ID
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 请求参数
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 返回参数
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 消费积分金额
        /// </summary>
        public decimal TotalPrice { get; set; }


        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExcuteCount { get; set; }


        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }

        /// <summary>
        /// 执行状态 
        /// </summary>
        public ExecuteStatusEnum ExecuteStatus { get; set; }


        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 任务执行描述
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 添加消费积分任务
        /// </summary>
        public BatchCustomConsumeTask()
        {
            Status = Status.Normal;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
        }

        public BatchCustomConsumeTask(long mallID, long orderID)
        {
            MallID = mallID;
            OrderID = orderID;
            Status = Status.Normal;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
        }
    }
}
