using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 订单相关节点事件任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderEventTask : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 关键Id 信息 比如 orderId 、orderTradeId
        /// </summary>
        public long TargetId { get; set; }

        /// <summary>
        /// 订单事件类型
        /// </summary>
        public OrderEventType OrderEventType { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteTimes { get; set; }

        /// <summary>
        /// 执行信息 记录
        /// </summary>
        public string Message { get; set; }

        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        #endregion

        public OrderEventTask() {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ExecuteTimes = 0;
            Status = Mallcoo.Lib.Enum.Status.Normal;
        }

    }
}
