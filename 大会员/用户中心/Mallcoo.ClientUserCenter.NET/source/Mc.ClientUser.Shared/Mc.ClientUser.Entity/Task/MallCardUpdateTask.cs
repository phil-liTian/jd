using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.Task
{
    /// <summary>
    /// 会员同步任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallCardUpdateTask : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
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
        /// 异步卡开失败状态码(7:超时，1成功，其他是失败)
        /// </summary>
        public int SyncErrCode { get; set; }
        /// <summary>
        /// 异步开卡状态
        /// </summary>
        public SyncState SyncState { get; set; }
        /// <summary>
        /// 同步次数
        /// </summary>
        public int SyncTimes { get; set; }
        /// <summary>
        ///提示信息
        /// </summary>
        public string SyncMessage { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 开始执行时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        ///任务锁定状态（0：未锁定，1：锁定）
        /// </summary>
        public int LockSate { get; set; }

        public MallCardUpdateTask()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            SyncState = SyncState.Processing;
        }
    }
}
