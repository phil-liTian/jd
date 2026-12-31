using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.OpenPlatform.Entity.Log
{
    /// <summary>
    /// 调用量统计水位。每次任务只推进这一个文档，已封闭小时不会再次累加。
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OpenAPICallStatCursor : IEntity<string>
    {
        public const string DefaultId = "default";
        public const string StatusIdle = "Idle";
        public const string StatusRunning = "Running";

        /// <summary>
        /// 固定为 default。
        /// </summary>
        [BsonId]
        public string ID { get; set; } = DefaultId;

        /// <summary>
        /// 已完成覆盖写入的最后一个小时，格式 yyyyMMddHH。下次从下一小时开始。
        /// </summary>
        public string LastSealedHour { get; set; } = string.Empty;

        /// <summary>
        /// 相对当前小时的滞后。小于 1 时按 1 处理，当前小时不封闭。
        /// </summary>
        public int LagHours { get; set; } = 1;

        /// <summary>
        /// Idle 或 Running。
        /// </summary>
        public string Status { get; set; } = StatusIdle;

        /// <summary>
        /// 本次执行租约到期时间。进程中断后，过期租约允许下一次调用接手。
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LockExpireTime { get; set; }

        /// <summary>
        /// 拿到租约时写入的令牌，用于确认是哪一次调用在写。
        /// </summary>
        public string LockToken { get; set; } = string.Empty;

        /// <summary>
        /// 本次正在处理的小时。
        /// </summary>
        public string RunningHour { get; set; } = string.Empty;

        /// <summary>
        /// 最近一次失败原因。
        /// </summary>
        public string LastError { get; set; } = string.Empty;

        /// <summary>
        /// 水位更新时间。
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
