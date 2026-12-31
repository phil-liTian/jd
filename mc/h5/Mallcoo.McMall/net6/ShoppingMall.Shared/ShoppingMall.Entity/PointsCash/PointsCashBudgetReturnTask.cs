using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.PointsCash
{
    /// <summary>
    /// 积分抵现退还任务
    /// </summary>
    public class PointsCashBudgetReturnTask: Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 任务类型 1 交易单  2 订单  3 退单
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 交易单单号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 退单ID
        /// </summary>
        public long ReturnOrderID { get; set; }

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

        public PointsCashBudgetReturnTask()
        {
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="type">任务类型 1 交易单  2 订单  3 退单</param>
        /// <param name="orderTradeID"></param>
        /// <param name="orderID"></param>
        /// <param name="returnOrderID"></param>
        public PointsCashBudgetReturnTask(long mallID, int type, string orderTradeNo, long orderID, long returnOrderID)
            :this()
        {
            MallID = mallID;
            Type = type;
            OrderTradeNo = orderTradeNo;
            OrderID = orderID;
            ReturnOrderID = returnOrderID;
        }
    }
}
