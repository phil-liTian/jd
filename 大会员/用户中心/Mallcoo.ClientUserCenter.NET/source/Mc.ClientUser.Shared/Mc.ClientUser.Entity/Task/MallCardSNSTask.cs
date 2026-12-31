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
    /// 第三方平台会员推送
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallCardSNSTask : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 动作：1，新增；2修改;3 删除
        /// </summary>
        public int Act { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户授权token
        /// </summary>
        public string AuthToken { get; set; }
        /// <summary>
        /// 变更积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 外部单号
        /// </summary>
        public string RefID { get; set; }
        public long MallCardSNSID { get; set; }
        public string AliPayTargetTemplateID { get; set; }
        public long AliPayMigrationTaskID { get; set; }
        [BsonIgnoreIfNull]
        public string AliPayH5OpenID { get; set; }
        /// <summary>
        /// 第三方平台用户ID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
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
        /// <summary>
        /// Hangfire JobID
        /// </summary>
        public string JobID { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 消费积分来源
        /// </summary>
        public ConsBonusOrigin ConsBonusOrigin { get; set; }


        public MallCardSNSTask()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            SyncState = SyncState.Processing;
        }

    }
}
