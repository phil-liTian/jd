using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using System;
using System.Threading.Tasks;

namespace Mc.ClientUser.MP.Business.AliPay
{
    public interface IAliPayCardUpgradeLifecycleOperations
    {
        Task<AliPayCardUpgradeTask> GetAsync(long id);
        Task<string> CheckAndGetTargetAsync(AliPayCardUpgradeTask task);
        Task<bool> ChangeStatusAsync(AliPayCardUpgradeTask task, int nextStatus, string target);
        Task<bool> SyncConfigAsync(AliPayCardUpgradeTask task, int from, int to);
    }

    public class AliPayCardUpgradeLifecycle
    {
        public const string ReadOnlyTaskError = "此任务已不是当前升级任务，仅可查看，请刷新后操作当前任务";

        private readonly IAliPayCardUpgradeLifecycleOperations operations;

        public AliPayCardUpgradeLifecycle(IAliPayCardUpgradeLifecycleOperations operations)
        {
            this.operations = operations;
        }

        public static bool CanControl(AliPayCardUpgradeTask task) =>
            task != null && task.TaskModelVersion == 2 && task.CurrentStep != (int)AliPayCardUpgradeStep.ApplyingVersion
            && !IsRollbackStatus(task.Status);

        public static bool IsRollbackStatus(int status) => status == (int)AliPayCardUpgradeStatus.RollbackRunning
            || status == (int)AliPayCardUpgradeStatus.RollbackFailed
            || status == (int)AliPayCardUpgradeStatus.RollbackCompleted;

        public static bool CanRollback(AliPayCardUpgradeTask task, long currentTaskId, int cardVersion) =>
            IsCurrent(task, currentTaskId) && task.TaskModelVersion == 2 && cardVersion == 30
            && task.CurrentStep != (int)AliPayCardUpgradeStep.ApplyingVersion
            && (task.Status == (int)AliPayCardUpgradeStatus.Paused || task.Status == (int)AliPayCardUpgradeStatus.Failed
                || task.Status == (int)AliPayCardUpgradeStatus.Canceled || task.Status == (int)AliPayCardUpgradeStatus.RollbackRunning
                || task.Status == (int)AliPayCardUpgradeStatus.RollbackFailed);

        public static bool CanReadd(AliPayCardUpgradeTask task, long currentTaskId, int cardVersion) =>
            IsCurrent(task, currentTaskId) && task.TaskModelVersion == 2 && cardVersion == 30 && !task.IsActive
            && task.CurrentStep != (int)AliPayCardUpgradeStep.ApplyingVersion
            && (task.Status == (int)AliPayCardUpgradeStatus.Canceled || task.Status == (int)AliPayCardUpgradeStatus.RollbackCompleted)
            && (task.DispatchLease == null || (task.LeaseExpiresAt.HasValue && task.LeaseExpiresAt <= DateTime.Now));

        public static bool IsCurrent(AliPayCardUpgradeTask task, long currentTaskId) =>
            task != null && task.ID > 0 && task.ID == currentTaskId;

        public static bool CanControl(AliPayCardUpgradeTask task, long currentTaskId) =>
            IsCurrent(task, currentTaskId) && CanControl(task);

        public static int StatusAfterRetry(int status) => status == (int)AliPayCardUpgradeStatus.Failed
            ? (int)AliPayCardUpgradeStatus.Upgrading : status;

        public static AliPayCardUpgradeStatistics RetryReceipt(AliPayCardUpgradeDetail detail) => new AliPayCardUpgradeStatistics
        {
            ID = detail.ID + ":" + (detail.ReceiptSequence + 1),
            Sequence = detail.ReceiptSequence + 1,
            Fail = -1
        };

        public async Task<string> StartAsync(long taskId)
        {
            var task = await operations.GetAsync(taskId);
            if (task == null) return "任务不存在";
            if (task.TaskModelVersion != 2) return "历史模型任务需先迁移后操作";
            if (IsRollbackStatus(task.Status)) return "回滚任务不能恢复原升级，请等待回滚完成后重新添加";
            if (!CanControl(task)) return "版本切换中，请稍后刷新";

            var before = task.Status;
            if (before == (int)AliPayCardUpgradeStatus.Upgrading)
                return await operations.SyncConfigAsync(task, (int)AliPayCardUpgradeStatus.Configured, before)
                    ? null : "配置状态同步失败，请核查当前升级任务关联后重试";
            if (before != (int)AliPayCardUpgradeStatus.Configured
                && before != (int)AliPayCardUpgradeStatus.Paused
                && before != (int)AliPayCardUpgradeStatus.Failed)
                return "当前状态不能开始升级";

            string target = null;
            if (before == (int)AliPayCardUpgradeStatus.Configured)
            {
                try { target = await operations.CheckAndGetTargetAsync(task); }
                catch (InvalidOperationException ex) { return ex.Message; }
                if (string.IsNullOrWhiteSpace(target)) return "缺少唯一3.1项目模板";
            }
            if (!await operations.ChangeStatusAsync(task, (int)AliPayCardUpgradeStatus.Upgrading, target))
                return "状态已变化，请刷新后重试";
            if (!await operations.SyncConfigAsync(task, before, (int)AliPayCardUpgradeStatus.Upgrading))
                return "任务状态已更新，但配置状态同步失败，请刷新后重试";
            return null;
        }
    }
}
