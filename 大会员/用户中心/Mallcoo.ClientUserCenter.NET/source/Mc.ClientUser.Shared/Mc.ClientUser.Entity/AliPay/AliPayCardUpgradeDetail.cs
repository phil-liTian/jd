using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using Mc.ClientUser.Enum;

namespace Mc.ClientUser.Entity.AliPay
{
    [BsonIgnoreExtraElements]
    public class AliPayCardUpgradeDetail : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        public long TaskID { get; set; }

        public long MallID { get; set; }

        public long MallCardSNSID { get; set; }

        public long UserID { get; set; }

        public string RefID { get; set; }

        public string OpenID { get; set; }

        public int Status { get; set; }

        public int LockState { get; set; }

        public ProcessState ProcessState { get; set; } = ProcessState.NotProcess;
        public bool IsLocked { get; set; }
        public string TargetTemplateID { get; set; }
        public bool IsRollbackOnly { get; set; }
        public int RollbackState { get; set; }
        public bool RollbackRequired { get; set; }
        public long RollbackAttemptCount { get; set; }
        public long RollbackRetryGeneration { get; set; }
        public long RollbackLeaseVersion { get; set; }
        public string RollbackTargetTemplateID { get; set; }
        public string RollbackLastError { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RollbackRetryTime { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RollbackTime { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? FirstDeliveredAt { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? DeliveryWaitExpiresAt { get; set; }
        public string PushLease { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PushLeaseExpiresAt { get; set; }
        public string ProcessLease { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ProcessLeaseExpiresAt { get; set; }
        public long LeaseVersion { get; set; }
        public long ReceiptSequence { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? NextRetryTime { get; set; }
        public long AttemptCount { get; set; }
        public long? RemoteAttemptCount { get; set; }
        public long PushAttemptCount { get; set; }
        public string LastPushError { get; set; }
        public string Outcome { get; set; }
        public string LastRetryBatchID { get; set; }
        public string SkipReason { get; set; }
        public List<AliPayCardUpgradeManualOperation> ManualOperations { get; set; } = new List<AliPayCardUpgradeManualOperation>();
        public bool StatisticsPending { get; set; }
        public List<AliPayCardUpgradeStatistics> PendingStatistics { get; set; } = new List<AliPayCardUpgradeStatistics>();

        public AliPayCardUpgradeStatistics FirstDeliveryReceipt() => FirstDeliveredAt == null
            ? new AliPayCardUpgradeStatistics
            {
                ID = $"{ID}:{ReceiptSequence + 1}", Sequence = ReceiptSequence + 1, Pushed = 1
            }
            : null;

        public long RetryCount { get; set; }

        public long MaxRetry { get; set; }

        public static Tuple<ProcessState, bool> ConvertLegacyState(int status)
        {
            switch (status)
            {
                case 0:
                    return Tuple.Create(ProcessState.NotProcess, false);
                case 1:
                    return Tuple.Create(ProcessState.NotProcess, true);
                case 2:
                    return Tuple.Create(ProcessState.Success, true);
                case 3:
                    return Tuple.Create(ProcessState.Fail, true);
                default:
                    throw new ArgumentOutOfRangeException(nameof(status));
            }
        }

        public string LastError { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? StartTime { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EndTime { get; set; }

        public AliPayCardUpgradeDetail()
        {
            Status = 0;
            LockState = 0;
            RetryCount = 0;
            MaxRetry = 3;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
