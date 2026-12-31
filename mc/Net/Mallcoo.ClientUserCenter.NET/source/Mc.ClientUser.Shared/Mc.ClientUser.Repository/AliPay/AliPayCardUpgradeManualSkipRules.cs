using System;
using System.Linq;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;

namespace Mc.ClientUser.Repository.AliPay
{
    public static class AliPayCardUpgradeManualSkipRules
    {
        public static bool CanControl(AliPayCardUpgradeTask task, AliPayCRMConfig config) =>
            task != null && task.ID > 0 && task.TaskModelVersion == 2 && task.IsActive &&
            (task.Status == 20 || task.Status == 21 || task.Status == 22) && task.CurrentStep != 5 &&
            config != null && config.MallID == task.MallID && config.UpgradeTaskID == task.ID &&
            config.CardVersion == 30 && (config.UpgradeStatus == 20 || config.UpgradeStatus == 21 || config.UpgradeStatus == 22);

        public static bool IsManualSkip(AliPayCardUpgradeDetail detail) =>
            detail != null && detail.ProcessState == ProcessState.Success && detail.Outcome == "Skipped" &&
            detail.ManualOperations?.Any(o => o.BeforeState == ProcessState.Fail &&
                o.AfterState == ProcessState.Success && o.AfterOutcome == "Skipped") == true;

        public static bool WasUpgradeFailed(AliPayCardUpgradeDetail detail) =>
            detail != null && (detail.ProcessState == ProcessState.Fail && detail.Outcome == "Failed" ||
                IsManualSkip(detail) && detail.ManualOperations.Any(o => o.BeforeState == ProcessState.Fail && o.BeforeOutcome == "Failed"));

        public static bool CanSkip(AliPayCardUpgradeTask task, AliPayCardUpgradeDetail detail, DateTime now) =>
            detail != null && detail.ID > 0 && detail.TaskID == task.ID && detail.MallID == task.MallID &&
            detail.ProcessState == ProcessState.Fail && !detail.IsRollbackOnly && detail.Outcome != "RollbackOnly" &&
            detail.RollbackState == 0 && !detail.StatisticsPending && (detail.PendingStatistics?.Count ?? 0) == 0 &&
            (detail.ManualOperations?.Count ?? 0) == 0 &&
            (detail.PushLease == null || detail.PushLeaseExpiresAt <= now) &&
            (detail.ProcessLease == null || detail.ProcessLeaseExpiresAt <= now);

        public static bool HasPendingBatch(AliPayCardUpgradeTask task) =>
            task.StatisticsBatch != null || task.RetryBatchID != null || (task.RetryBatch?.Count ?? 0) != 0;

        public static string ValidateReason(string reason) => string.IsNullOrWhiteSpace(reason)
            ? "请填写跳过原因" : reason.Trim().Length > 500 ? "跳过原因不能超过500个字符" : null;

        public static AliPayCardUpgradeManualOperation CreateOperation(AliPayCardUpgradeDetail detail,
            long logId, long operatorId, string operatorName, string reason, DateTime now) =>
            new AliPayCardUpgradeManualOperation
            {
                ID = Guid.NewGuid().ToString("N"), LogID = logId,
                ReceiptID = detail.ID + ":" + (detail.ReceiptSequence + 1),
                OperatorID = operatorId, Operator = operatorName, Time = now, Reason = reason.Trim(),
                BeforeState = detail.ProcessState, BeforeOutcome = detail.Outcome,
                AfterState = ProcessState.Success, AfterOutcome = "Skipped", Error = detail.LastError
            };
    }
}
