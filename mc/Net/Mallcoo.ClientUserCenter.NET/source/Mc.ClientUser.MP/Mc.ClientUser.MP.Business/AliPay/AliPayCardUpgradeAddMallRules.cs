using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository.AliPay;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace Mc.ClientUser.MP.Business.AliPay
{
    public static class AliPayCardUpgradeAddMallRules
    {
        public static string Validate(bool hasConfig, int cardVersion, int upgradeStatus, bool hasActiveTask)
        {
            if (!hasConfig)
            {
                return "商场不存在支付宝会员卡配置";
            }

            if (cardVersion != 30)
            {
                return "商场已是3.1版本";
            }

            if (hasActiveTask)
            {
                return "商场存在进行中的升级任务";
            }

            if (upgradeStatus != (int)AliPayCardUpgradeStatus.None
                && upgradeStatus != (int)AliPayCardUpgradeStatus.Canceled
                && upgradeStatus != (int)AliPayCardUpgradeStatus.RollbackCompleted
                && !IsRecoverableStatus(upgradeStatus))
            {
                return "当前升级状态不允许重新加入名单";
            }

            return null;
        }

        public static async Task<string> ValidateAsync(AliPayCRMConfig config, bool hasActiveTask,
            Func<long, Task<AliPayCardUpgradeTask>> getLinkedTask, long? sourceTaskId = null,
            Func<AliPayCardUpgradeTask, Task<bool>> hasRollbackResidual = null)
        {
            if (sourceTaskId.HasValue && (sourceTaskId.Value <= 0 || config?.UpgradeTaskID != sourceTaskId.Value))
                return AliPayCardUpgradeLifecycle.ReadOnlyTaskError;

            var error = Validate(config != null,
                AliPayCardRules.ResolveCardVersion(config != null, config?.CardVersion ?? 0),
                config?.UpgradeStatus ?? 0, hasActiveTask);
            if (error != null || (config.UpgradeStatus == (int)AliPayCardUpgradeStatus.None && config.UpgradeTaskID <= 0)) return error;

            // TaskID=0 可能仍处在占位成功、任务尚未插入的窗口，不能按孤立任务回收。
            if (config.UpgradeTaskID <= 0) return config.UpgradeStatus == (int)AliPayCardUpgradeStatus.Canceled
                ? null : "配置存在尚未关联任务的升级占位，请核查后重试";
            var linked = await getLinkedTask(config.UpgradeTaskID);
            if (linked == null) return config.UpgradeStatus == (int)AliPayCardUpgradeStatus.RollbackCompleted
                ? "回滚任务不存在，无法确认回滚完成，请核查后重试" : null;
            if (linked.ID != config.UpgradeTaskID || linked.MallID != config.MallID || linked.TaskModelVersion != 2
                || (linked.Status != (int)AliPayCardUpgradeStatus.Canceled && linked.Status != (int)AliPayCardUpgradeStatus.RollbackCompleted)
                || (config.UpgradeStatus == (int)AliPayCardUpgradeStatus.RollbackCompleted && linked.Status != (int)AliPayCardUpgradeStatus.RollbackCompleted)
                || linked.IsActive
                || linked.CurrentStep == (int)AliPayCardUpgradeStep.ApplyingVersion)
                return "配置关联的升级任务仍存在，请核查后重试";
            if (linked.DispatchLease != null && (!linked.LeaseExpiresAt.HasValue || linked.LeaseExpiresAt > DateTime.Now))
                return linked.Status == (int)AliPayCardUpgradeStatus.RollbackCompleted
                    ? "回滚状态正在同步，请稍后重试" : "取消状态正在同步，请稍后重试";
            if (linked.Status == (int)AliPayCardUpgradeStatus.RollbackCompleted)
            {
                if (string.IsNullOrWhiteSpace(linked.TargetTemplateID) || hasRollbackResidual == null)
                    return "无法核查回滚残留会员卡，请核查原目标模板后重试";
                var targetTemplateId = linked.TargetTemplateID;
                if (await hasRollbackResidual(linked))
                    return "仍有本轮3.1模板或待迁移的会员卡残留，请等待回滚补偿完成后重新添加";
                linked = await getLinkedTask(config.UpgradeTaskID);
                if (linked == null || linked.MallID != config.MallID || linked.TargetTemplateID != targetTemplateId
                    || linked.Status != (int)AliPayCardUpgradeStatus.RollbackCompleted
                    || !AliPayCardUpgradeLifecycle.CanReadd(linked, config.UpgradeTaskID, 30))
                    return "回滚状态已变化或正在补偿，请刷新后重试";
            }
            return null;
        }

        public static FilterDefinition<MallCardSNS> RollbackResidualFilter(AliPayCardUpgradeTask task)
        {
            if (task == null || task.ID <= 0 || task.MallID <= 0 || string.IsNullOrWhiteSpace(task.TargetTemplateID))
                throw new ArgumentException("回滚任务及目标模板不能为空", nameof(task));
            var filter = Builders<MallCardSNS>.Filter;
            return AliPayCardUpgradeSourceRepo.BaseFilter(task.MallID)
                & (filter.Eq(t => t.AliPayAppliedTemplateID, task.TargetTemplateID)
                    | (filter.Eq(t => t.AliPayMigrationTaskID, task.ID) & filter.Eq(t => t.AliPayRequiredTemplateID, task.TargetTemplateID)));
        }

        public static async Task<AliPayCardUpgradeTask> CreateTaskAsync(long mallId, long operatorId, string operatorName,
            Func<long, Task<long>> countSource)
        {
            var count = await countSource(mallId);
            return new AliPayCardUpgradeTask
            {
                MallID = mallId,
                TaskModelVersion = 2,
                IsActive = true,
                CurrentStep = (int)AliPayCardUpgradeStep.Initializing,
                CurrentStepName = "待初始化",
                Status = (int)AliPayCardUpgradeStatus.PendingCheck,
                InitialTotalCount = count,
                InitialTotalCountCaptured = true,
                CreatorID = operatorId,
                Creator = operatorName
            };
        }

        public static FilterDefinition<AliPayCRMConfig> ClaimFilter(AliPayCRMConfig config)
        {
            var filter = Builders<AliPayCRMConfig>.Filter;
            var version = filter.Eq(t => t.CardVersion, config.CardVersion);
            if (AliPayCardRules.ResolveCardVersion(true, config.CardVersion) == (int)AliPayCardVersion.V3_0)
                version = filter.In(t => t.CardVersion, new[] { 0, (int)AliPayCardVersion.V3_0 })
                    | filter.Exists(t => t.CardVersion, false);
            var taskId = filter.Eq(t => t.UpgradeTaskID, config.UpgradeTaskID);
            if (config.UpgradeTaskID == 0) taskId |= filter.Exists(t => t.UpgradeTaskID, false);
            var status = filter.Eq(t => t.UpgradeStatus, config.UpgradeStatus);
            if (config.UpgradeStatus == 0) status |= filter.Exists(t => t.UpgradeStatus, false);
            var fence = filter.Eq(t => t.UpgradeLeaseVersion, config.UpgradeLeaseVersion);
            if (config.UpgradeLeaseVersion == 0) fence |= filter.Exists(t => t.UpgradeLeaseVersion, false);
            return filter.Eq(t => t.ID, config.ID)
                & filter.Eq(t => t.MallID, config.MallID)
                & version & taskId & status & fence;
        }

        private static bool IsRecoverableStatus(int status) =>
            status == (int)AliPayCardUpgradeStatus.PendingCheck
            || status == (int)AliPayCardUpgradeStatus.WaitingConfig
            || status == (int)AliPayCardUpgradeStatus.Configured
            || status == (int)AliPayCardUpgradeStatus.Upgrading
            || status == (int)AliPayCardUpgradeStatus.Paused
            || status == (int)AliPayCardUpgradeStatus.Failed;
    }
}
