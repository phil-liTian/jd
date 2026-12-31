using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.CustomTask
{
    /// <summary>
    /// 酒窖单通知提醒
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WineCellarNotifyTask : Repository.IEntity.IAutoIncr<long>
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
        /// 酒窖单ID
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 提醒时间节点
        /// </summary>
        public CellarNotifyNodeEnum NotifyNode { get; set; }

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
        /// 无参构造
        /// </summary>
        public WineCellarNotifyTask()
        {
            CreateTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
        }

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cellarID"></param>
        /// <param name="notifyNode"></param>
        /// <param name="executeTime"></param>
        public WineCellarNotifyTask(long mallID, long cellarID, CellarNotifyNodeEnum notifyNode, DateTime executeTime)
        {
            MallID = mallID;
            CellarID = cellarID;
            NotifyNode = notifyNode;
            ExecuteTime = executeTime;
            CreateTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
        }
    }
}
