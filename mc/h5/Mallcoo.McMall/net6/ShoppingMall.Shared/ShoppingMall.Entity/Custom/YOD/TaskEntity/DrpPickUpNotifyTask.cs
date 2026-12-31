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
    /// 分销 拣货通知
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DrpPickUpNotifyTask : Repository.IEntity.IAutoIncr<long>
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
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// UID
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
        /// 
        /// </summary>
        public string Msg { get; set; }

        public DrpPickUpNotifyTask()
        {
            ExecuteTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
        }
        public DrpPickUpNotifyTask(long mallID, long orderID, long uid)
        {
            MallID = mallID;
            OrderID = orderID;
            UID = uid;
            ExecuteTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
        }
    }
}
