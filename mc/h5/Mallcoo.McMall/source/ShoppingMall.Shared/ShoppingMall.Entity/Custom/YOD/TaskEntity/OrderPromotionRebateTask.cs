using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD.TaskEntity
{

    /// <summary>
    /// 经销商优惠返点任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderPromotionRebateTask : Repository.IEntity.IAutoIncr<long>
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
        /// 交易单ID
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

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
        /// 修改积分时 传得唯一标识（接口幂等）
        /// </summary>
        public string RefOrderNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Msg { get; set; }

        public OrderPromotionRebateTask()
        {
            ExecuteTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            RefOrderNo = Guid.NewGuid().ToString("N");
        }

        public OrderPromotionRebateTask(long mallID, long orderTradeID, long orderID)
        {
           
            OrderTradeID = orderTradeID;
            MallID = mallID;
            OrderID = orderID;
            ExecuteTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            RefOrderNo = Guid.NewGuid().ToString("N");

        }

    }
}
