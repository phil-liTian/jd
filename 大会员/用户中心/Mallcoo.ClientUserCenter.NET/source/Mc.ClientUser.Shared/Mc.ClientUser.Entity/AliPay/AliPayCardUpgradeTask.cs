using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using Mc.ClientUser.Entity;

namespace Mc.ClientUser.Entity.AliPay
{
    [BsonIgnoreExtraElements]
    public class AliPayCardUpgradeTask : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        public long MallID { get; set; }

        public int FromVersion { get; set; }

        public int ToVersion { get; set; }

        public int Status { get; set; }

        public int CurrentStep { get; set; }

        public string CurrentStepName { get; set; }

        public long TotalCount { get; set; }

        public long SuccessCount { get; set; }

        public long FailCount { get; set; }

        public long RetryCount { get; set; }

        public long UnresolvedFailCount { get; set; }

        public int TaskModelVersion { get; set; } = 1;
        public bool IsActive { get; set; }
        public bool Initialized { get; set; }
        public string TargetTemplateID { get; set; }
        public long RollbackUpperID { get; set; }
        public bool RollbackBoundaryCaptured { get; set; }
        public long RollbackCursor { get; set; }
        public bool RollbackScanCompleted { get; set; }
        public List<MallCardSNS> RollbackSourceBatch { get; set; } = new List<MallCardSNS>();
        public long RollbackTotalCount { get; set; }
        public long RollbackSuccessCount { get; set; }
        public long RollbackSkippedCount { get; set; }
        public long RollbackFailCount { get; set; }
        public long RollbackRetryGeneration { get; set; }
        public string RollbackLastError { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RollbackStartTime { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RollbackEndTime { get; set; }
        public long SourceUpperID { get; set; }
        public bool SourceBoundaryCaptured { get; set; }
        public List<MallCardSNS> SourceBatch { get; set; } = new List<MallCardSNS>();
        public long ScanCursor { get; set; }
        public long PushCursor { get; set; }
        public bool ScanCompleted { get; set; }
        public long InitialTotalCount { get; set; }
        public bool InitialTotalCountCaptured { get; set; }
        public long GeneratedCount { get; set; }
        public long PushedCount { get; set; }
        public long ProcessedCount { get; set; }
        public long SkippedCount { get; set; }
        public long FailureAttemptCount { get; set; }
        public bool FinalizeRequested { get; set; }
        public string DispatchLease { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? LeaseExpiresAt { get; set; }
        public long LeaseVersion { get; set; }
        public long ManualOperationRevision { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? NextDispatchTime { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? NextMaintenanceTime { get; set; }
        public AliPayCardUpgradeStatisticsBatch StatisticsBatch { get; set; }
        public string RetryBatchID { get; set; }
        public List<long> RetryBatch { get; set; } = new List<long>();

        public string Checkpoint { get; set; }

        public bool DetailGenerated { get; set; }

        public string GenerateLease { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? GenerateLeaseTime { get; set; }

        public string LastError { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? StartTime { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EndTime { get; set; }

        public long ElapsedMs { get; set; }

        public long CreatorID { get; set; }

        public string Creator { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public AliPayCardUpgradeTask()
        {
            FromVersion = 30;
            ToVersion = 31;
            Status = 10;
            CurrentStep = 1;
            CurrentStepName = "生成明细";
            DetailGenerated = false;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
