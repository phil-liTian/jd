using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    [BsonIgnoreExtraElements]
    public class GroupOrderCompleteTask : IEntity<string>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 拼团订单号
        /// </summary>
        public string GroupOrderNo { get; set; }

        /// <summary>
        /// 拼团订单状态
        /// </summary>
        public GroupOrderStatus GroupOrderStatus { get; set; }

        /// <summary>
        /// 是否已处理（true：已处理）
        /// </summary>
        public bool IsProcess { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExcuteCount { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// 任务执行错误订单
        /// </summary>
        public List<GroupTaskFailOrder> FailOrders { get; set; }

        /// <summary>
        /// 任务更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public GroupOrderCompleteTask()
        {
            ExcuteCount = 0;
            UpdateTime = DateTime.Now;
            IsProcess = false;
            Status = Status.Normal;
            FailOrders = new List<GroupTaskFailOrder>();
        }
    }

    /// <summary>
    /// 任务订单执行错误集合
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GroupTaskFailOrder
    { 
    
        public string OrderNo { get; set; }
    }
}
