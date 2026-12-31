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
    /// 员工代下单 回滚任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class StaffSubmitRollbackTask : Repository.IEntity.IAutoIncr<long>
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
        /// Drp定制单号
        /// </summary>
        public string CustomNbr { get; set; }

        /// <summary>
        /// 电商交易订单ID
        /// </summary>
        public long TradeID { get; set; }

        /// <summary>
        /// C端用户ID
        /// </summary>
        public long UID { get; set; }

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

        /// <summary>
        /// 构造
        /// </summary>
        public StaffSubmitRollbackTask()
        {
            CreateTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            ExecuteTime = DateTime.Now;
        }

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="customNbr"></param>
        /// <param name="tradeID"></param>
        /// <param name="uID"></param>
        public StaffSubmitRollbackTask(long mallID, string customNbr, long tradeID, long uID)
        {
            MallID = mallID;
            CustomNbr = customNbr;
            TradeID = tradeID;
            UID = uID;
            CreateTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            ExecuteTime = DateTime.Now;
        }
    }
}
