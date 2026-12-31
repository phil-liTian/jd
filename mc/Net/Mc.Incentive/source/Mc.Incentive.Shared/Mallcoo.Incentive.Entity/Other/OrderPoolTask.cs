using Mc.Incentive.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity.Other
{
    /// <summary>
    /// 订单任务池实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderPoolTask : IEntity<string>
    {
        /// <summary>
        ///主键（PoolTaskType_OrderID）
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 本条数据是否已锁定（true：已锁定），默认false
        /// </summary>
        public bool IsLock { get; set; }

        /// <summary>
        /// 本条数据的锁定时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LockTime { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }

        /// <summary>
        /// 传入参数
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 传出参数
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 订单任务池的任务类型
        /// </summary>
        public PoolTaskType PoolTaskType { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态（删除 | -1    表示此任务执行成功）
        /// </summary>
        public StateType State { get; set; }
    }

    /// <summary>
    /// 订单任务池的任务类型
    /// </summary>
    public enum PoolTaskType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 等待扣除积分去支付订单
        /// </summary>
        [Description("等待扣除积分去支付订单")]
        Pay = 1,

        /// <summary>
        /// 等待发送赠品
        /// </summary>
        [Description("等待发送赠品")]
        SendGift = 2,

        /// <summary>
        /// 等待处理订单总的赠品发送状态
        /// </summary>
        [Description("等待处理订单总的赠品发送状态")]
        OrderSendState = 3,
    }
}
