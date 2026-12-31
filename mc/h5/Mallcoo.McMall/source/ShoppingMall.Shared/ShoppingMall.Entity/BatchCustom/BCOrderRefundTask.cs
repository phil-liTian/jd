using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.BatchCustom
{
    /// <summary>
    /// 批量下单-用户申请退款后 自动审核与自动确认打款 任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BCOrderRefundTask : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 退款单ID
        /// </summary>
        public long RefundOrderID { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }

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

        public BCOrderRefundTask()
        {
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
        }

        public BCOrderRefundTask(long mallID, long refundOrderID)
        {
            MallID = mallID;
            RefundOrderID = refundOrderID;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
        }
    }
}
