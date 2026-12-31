using Mc.MemberPro.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 退款任务表
    /// </summary>
    public class RefundTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 订单ID（Order.ID）
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 退款单编号（OrderRefund.ID）
        /// </summary>
        public string RefundNo { get; set; }

        /// <summary>
        /// 任务执行状态
        /// </summary>
        public TaskExecuteStatus ExecuteStatus { get; set; }

        /// <summary>
        /// 任务执行次数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 是否已被锁定
        /// </summary>
        public bool IsLock { get; set; }

        /// <summary>
        /// 退款时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LockTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
