using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity.dingzhi
{
    /// <summary>
    /// 保时捷 降锁/升锁
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PorscheLock:IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }
        public long MallID { get; set; }
        /// <summary>
        /// 猫酷车场ID
        /// </summary>
        public long MCPID { get; set; }
        /// <summary>
        /// 车牌 索引
        /// </summary>
        public string PlateNumber { get; set; }
        /// <summary>
        /// 用户标识
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// 第三方停车场ID
        /// </summary>
        public string ParkId { get; set; }
        /// <summary>
        /// 第三方订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 状态 1|降锁，2|升锁
        /// </summary>
        public PorscheLockState LockState { get; set; }
        /// <summary>
        /// 降锁时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UnLockTime { get; set; }
        /// <summary>
        /// 升锁时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? LockTime { get; set; }

        /// <summary>
        /// 手动升锁时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? OutLockTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public PorscheLock()
        {
            LockState = PorscheLockState.UnLock;
            CreateTime = DateTime.Now;
        }
    }
    /// <summary>
    /// 锁状态枚举
    /// </summary>
    public enum PorscheLockState
    {
        /// <summary>
        /// 1降锁 未锁
        /// </summary>
        [Description("降锁")]
        UnLock = 1,
        /// <summary>
        /// 2升锁 已锁
        /// </summary>
        [Description("升锁")]
        Lock = 2,
        /// <summary>
        /// 3 出场升锁
        /// </summary>
        [Description("出场升锁")]
        OutLock = 3
    }
}
