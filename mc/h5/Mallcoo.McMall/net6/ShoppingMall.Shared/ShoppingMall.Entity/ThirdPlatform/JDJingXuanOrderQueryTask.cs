using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.ThirdPlatform
{
    /// <summary>
    /// 京东菁选 订单结果查询任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JDJingXuanOrderQueryTask : Repository.IEntity.IAutoIncr<long>
    {

        public JDJingXuanOrderQueryTask()
        {
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
        }

        public JDJingXuanOrderQueryTask(long mallID, string orderNo,long orderID, int type)
        {
            MallID = mallID;
            OrderNo = orderNo;
            Type = type;
            OrderID = orderID;
        }


        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }


        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 猫酷订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 类型 1 订单 
        /// </summary>
        public int Type { get; set; }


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
    }
}
