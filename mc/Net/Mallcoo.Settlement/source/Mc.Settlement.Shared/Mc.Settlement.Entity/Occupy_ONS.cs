using Mc.Settlement.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Settlement.Entity
{
    [BsonIgnoreExtraElements]
    public class Occupy_ONS : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 资金池平台ID
        /// </summary>
        public long CashPlatformID { get; set; }
        /// <summary>
        /// 商场资金池ID
        /// </summary>
        public long CashPoolingID { get; set; }
        /// <summary>
        /// 资金池业务ID
        /// </summary>
        public long CashBusinessID { get; set; }
        /// <summary>
        /// Mallcoo业务资金占用关联ID【商场资金池ID+资金池业务ID+RefID唯一】
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 消息状态1：半消息，2：commit，3：rollback
        /// </summary>
        public int MsgStatus { get; set; }
        /// <summary>
        /// 业务资金操作类型
        /// </summary>
        public PreType PreType { get; set; }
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
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 业务回调域名
        /// </summary>
        public string Domain { get; set; }
        /// <summary>
        /// 销控产品子项ID
        /// </summary>
        public string ProdSubID { get; set; }
        /// <summary>
        ///任务锁定状态（0：未锁定，1：锁定）
        /// </summary>
        public int LockSate { get; set; }
        /// <summary>
        /// 开始执行时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        public Occupy_ONS()
        {
            MsgStatus = 1;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            StartTime = DateTime.Now;
            LockSate = 0;
            Status = Status.Normal;
        }



    }
}
