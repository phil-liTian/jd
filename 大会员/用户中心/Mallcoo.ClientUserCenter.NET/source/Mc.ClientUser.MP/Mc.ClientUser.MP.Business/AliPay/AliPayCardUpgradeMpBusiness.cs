using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Repository.AliPay;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mc.ClientUser.MP.Business.AliPay
{
    public class AliPayCardUpgradeMallResult
    {
        public long MallID { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    public class AliPayCardUpgradeMpBusiness
    {
        private static readonly AliPayCardUpgradeTaskRepo TaskRepo = RepositoryContainer.Resolve<AliPayCardUpgradeTaskRepo>();
        private static readonly AliPayCardUpgradeDetailRepo DetailRepo = RepositoryContainer.Resolve<AliPayCardUpgradeDetailRepo>();
        private static readonly AliPayCardUpgradeLogRepo LogRepo = RepositoryContainer.Resolve<AliPayCardUpgradeLogRepo>();
        private static readonly AliPayCRMConfigRepo ConfigRepo = RepositoryContainer.Resolve<AliPayCRMConfigRepo>();
        private static readonly MemberCardConfigSNSRepo TemplateRepo = RepositoryContainer.Resolve<MemberCardConfigSNSRepo>();
        private static readonly AliPayCardUpgradeSourceRepo SourceRepo = RepositoryContainer.Resolve<AliPayCardUpgradeSourceRepo>();
        private static readonly MallRepo MallRepo = RepositoryContainer.Resolve<MallRepo>();
        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(3) };

        public async Task<List<AliPayCardUpgradeMallResult>> AddMallsAsync(IEnumerable<long> mallIds, long operatorId, string operatorName,
            long? sourceTaskId = null)
        {
            var results = new List<AliPayCardUpgradeMallResult>();
            foreach (var mallId in mallIds.Distinct())
            {
                var config = await ConfigRepo.GetAsync(t => t.MallID == mallId, readPreference: ReadPreference.Primary);
                var active = await TaskRepo.GetAsync(
                    t => t.MallID == mallId
                        && t.Status != (int)AliPayCardUpgradeStatus.Completed
                        && t.Status != (int)AliPayCardUpgradeStatus.Canceled
                        && (t.Status != (int)AliPayCardUpgradeStatus.RollbackCompleted || t.IsActive),
                    readPreference: ReadPreference.Primary);
                if (!sourceTaskId.HasValue && active?.TaskModelVersion == 2 && active.Status == (int)AliPayCardUpgradeStatus.PendingCheck
                    && config?.UpgradeStatus == (int)AliPayCardUpgradeStatus.PendingCheck && config.UpgradeTaskID == 0)
                {
                    var repaired = await ConfigRepo.UpdateOneAsync(
                        t => t.MallID == mallId && t.CardVersion == 30 && t.UpgradeTaskID == 0
                            && t.UpgradeStatus == (int)AliPayCardUpgradeStatus.PendingCheck,
                        Builders<AliPayCRMConfig>.Update.Set(t => t.UpgradeTaskID, active.ID)
                            .Set(t => t.UpgradeLeaseVersion, 0L).Set(t => t.UpdateTime, DateTime.Now));
                    results.Add(new AliPayCardUpgradeMallResult { MallID = mallId, Success = repaired?.MatchedCount > 0,
                        Message = repaired?.MatchedCount > 0 ? "已恢复已有升级任务的配置关联" : "关联状态已变化，请刷新后重试" });
                    continue;
                }
                AliPayCardUpgradeTask linkedTask = null;
                async Task<AliPayCardUpgradeTask> ReadLinkedTaskAsync(long taskId)
                {
                    linkedTask = await TaskRepo.GetAsync(taskId, readPreference: ReadPreference.Primary);
                    return linkedTask;
                }
                var reason = await AliPayCardUpgradeAddMallRules.ValidateAsync(config, active != null,
                    ReadLinkedTaskAsync, sourceTaskId, HasRollbackResidualAsync);
                if (reason != null)
                {
                    results.Add(new AliPayCardUpgradeMallResult { MallID = mallId, Success = false, Message = reason });
                    continue;
                }

                AliPayCardUpgradeTask task;
                try
                {
                    task = await AliPayCardUpgradeAddMallRules.CreateTaskAsync(mallId, operatorId, operatorName, SourceRepo.CountCurrentAsync);
                }
                catch (Exception ex)
                {
                    Trace.TraceError("加入升级名单统计失败 MallID=" + mallId + " " + ex);
                    results.Add(new AliPayCardUpgradeMallResult { MallID = mallId, Success = false, Message = "有效支付宝会员卡数量统计失败，请重试" });
                    continue;
                }

                if (linkedTask?.Status == (int)AliPayCardUpgradeStatus.RollbackCompleted)
                {
                    reason = await AliPayCardUpgradeAddMallRules.ValidateAsync(config, false,
                        ReadLinkedTaskAsync, sourceTaskId, HasRollbackResidualAsync);
                    if (reason != null)
                    {
                        results.Add(new AliPayCardUpgradeMallResult { MallID = mallId, Success = false, Message = reason });
                        continue;
                    }
                }
                var claimFilter = AliPayCardUpgradeAddMallRules.ClaimFilter(config);
                var claimed = await ConfigRepo.UpdateOneAsync(
                    claimFilter,
                    Builders<AliPayCRMConfig>.Update
                        .Set(t => t.CardVersion, (int)AliPayCardVersion.V3_0)
                        .Set(t => t.UpgradeStatus, (int)AliPayCardUpgradeStatus.PendingCheck)
                        .Set(t => t.UpgradeTaskID, 0L)
                        .Set(t => t.UpgradeLeaseVersion, 0L)
                        .Set(t => t.UpdateTime, DateTime.Now));
                if (claimed == null || claimed.ModifiedCount == 0)
                {
                    results.Add(new AliPayCardUpgradeMallResult { MallID = mallId, Success = false, Message = "配置状态已变化或正在加入升级名单，请刷新后重试" });
                    continue;
                }

                var inserted = false;
                try
                {
                    await TaskRepo.InsertAsync(task);
                    inserted = true;

                    var associated = await ConfigRepo.UpdateOneAsync(
                        t => t.MallID == mallId && t.CardVersion == 30 && t.UpgradeTaskID == 0
                            && t.UpgradeStatus == (int)AliPayCardUpgradeStatus.PendingCheck,
                        Builders<AliPayCRMConfig>.Update.Set(t => t.UpgradeTaskID, task.ID)
                            .Set(t => t.UpgradeLeaseVersion, 0L).Set(t => t.UpdateTime, DateTime.Now));
                    if (associated == null || associated.MatchedCount == 0)
                    {
                        Trace.TraceError("升级任务关联配置失败 MallID=" + mallId + " TaskID=" + task.ID);
                        results.Add(new AliPayCardUpgradeMallResult { MallID = mallId, Success = false, Message = "任务已创建但关联配置失败，请核查后重试" });
                        continue;
                    }
                }
                catch (Exception ex)
                {
                    Trace.TraceError("加入升级名单失败 " + mallId + " " + ex);
                    if (!inserted)
                    {
                        await ConfigRepo.UpdateOneAsync(
                            t => t.MallID == mallId && t.UpgradeTaskID == 0 && t.UpgradeStatus == (int)AliPayCardUpgradeStatus.PendingCheck,
                            Builders<AliPayCRMConfig>.Update.Set(t => t.UpgradeStatus, (int)AliPayCardUpgradeStatus.None));
                    }
                    results.Add(new AliPayCardUpgradeMallResult { MallID = mallId, Success = false,
                        Message = inserted ? "任务已创建但关联配置失败，请核查后重试" : "加入升级名单失败，请重试" });
                    continue;
                }

                var recoveryDetail = config.UpgradeStatus != (int)AliPayCardUpgradeStatus.None
                    && config.UpgradeStatus != (int)AliPayCardUpgradeStatus.Canceled
                    ? (config.UpgradeStatus == (int)AliPayCardUpgradeStatus.RollbackCompleted
                        ? "回滚完成后加入新升级轮次，保留原升级与回滚历史，原TaskID="
                        : "恢复已清理、已取消或已回滚任务的配置占位，原TaskID=") + config.UpgradeTaskID
                        + "，原UpgradeStatus=" + config.UpgradeStatus + "，原UpgradeLeaseVersion=" + config.UpgradeLeaseVersion
                    : null;
                await WriteLogAsync(mallId, task.ID, 4, 1, 0, "加入升级名单", recoveryDetail, operatorId, operatorName);
                results.Add(new AliPayCardUpgradeMallResult { MallID = mallId, Success = true, Message = "已加入升级名单" });
            }

            return results;
        }

        public async Task<string> ReaddAsync(long taskId, long operatorId, string operatorName)
        {
            var task = await TaskRepo.GetAsync(taskId, readPreference: ReadPreference.Primary);
            if (task == null) return "任务不存在";
            if (!AliPayCardUpgradeLifecycle.CanReadd(task, task.ID, 30))
                return "只有已取消或回滚完成且无有效租约的非活动模型2任务可以重新添加";

            var results = await AddMallsAsync(new[] { task.MallID }, operatorId, operatorName, task.ID);
            var result = results.FirstOrDefault();
            return result?.Success == true ? null : result?.Message ?? "重新添加失败，请重试";
        }

        public Task<string> RollbackAsync(long taskId, long operatorId, string operatorName) =>
            new AliPayCardRollbackStore().StartAsync(taskId, operatorId, operatorName);

        private static async Task<bool> HasRollbackResidualAsync(AliPayCardUpgradeTask task) =>
            await SourceRepo.GetCollection(ReadPreference.Primary).Find(AliPayCardUpgradeAddMallRules.RollbackResidualFilter(task))
                .Limit(1).Project(t => t.ID).FirstOrDefaultAsync() > 0;

        public async Task<string> CheckConfigAsync(long taskId, long operatorId, string operatorName)
        {
            var task = await TaskRepo.GetAsync(taskId, readPreference: ReadPreference.Primary);
            if (task == null)
            {
                return "任务不存在";
            }

            if (task.TaskModelVersion != 2) return "历史模型任务需先迁移后操作";
            if (AliPayCardUpgradeLifecycle.IsRollbackStatus(task.Status)) return "回滚任务不能检查原升级配置";
            if (!await IsCurrentTaskAsync(task)) return AliPayCardUpgradeLifecycle.ReadOnlyTaskError;

            if (task.Status != (int)AliPayCardUpgradeStatus.PendingCheck
                && task.Status != (int)AliPayCardUpgradeStatus.WaitingConfig
                && task.Status != (int)AliPayCardUpgradeStatus.Configured)
            {
                return "当前状态不能检查配置";
            }

            var token = Guid.NewGuid().ToString("N");
            var held = await AcquireControlAsync(taskId, token);
            if (held == null) return "任务正在调度中，请稍后重试";
            try
            {
                if (held.Status != task.Status || !string.IsNullOrWhiteSpace(held.TargetTemplateID))
                    return "状态或升级目标已变化，请刷新后重试";
                var failed = await RunCheckAsync(held.MallID);
                var next = failed.Count == 0 ? (int)AliPayCardUpgradeStatus.Configured : (int)AliPayCardUpgradeStatus.WaitingConfig;
                var statusError = await SetStatusAsync(held, next, operatorId, operatorName,
                    failed.Count == 0 ? "配置检查通过" : "配置检查未通过", token);
                if (statusError != null) return statusError;
                return failed.Count == 0 ? null : string.Join("；", failed.Select(x => x.Code + " " + x.Reason));
            }
            finally { await new AliPayCardUpgradeStore().ReleaseTaskAsync(taskId, token, DateTime.Now); }
        }

        public async Task<string> StartAsync(long taskId, long operatorId, string operatorName)
        {
            var snapshot = await TaskRepo.GetAsync(taskId, readPreference: ReadPreference.Primary);
            if (snapshot == null) return "任务不存在";
            if (AliPayCardUpgradeLifecycle.IsRollbackStatus(snapshot.Status)) return "回滚任务不能恢复原升级，请等待回滚完成后重新添加";
            if (!AliPayCardUpgradeLifecycle.CanControl(snapshot)) return "历史任务需迁移或版本切换中，不能开始";
            if (!await IsCurrentTaskAsync(snapshot)) return AliPayCardUpgradeLifecycle.ReadOnlyTaskError;
            var token = Guid.NewGuid().ToString("N");
            var lease = await AcquireControlAsync(taskId, token);
            if (lease == null) return "任务正在调度中，请稍后重试";
            try
            {
                var result = await new AliPayCardUpgradeLifecycle(new LifecycleOperations(this, lease, token)).StartAsync(taskId);
                if (result == null && lease.Status != (int)AliPayCardUpgradeStatus.Upgrading)
                    await WriteLogAsync(lease.MallID, lease.ID, 4, 1, lease.CurrentStep,
                        "开始或恢复升级，等待周期任务", null, operatorId, operatorName);
                return result;
            }
            finally { await new AliPayCardUpgradeStore().ReleaseTaskAsync(taskId, token, DateTime.Now); }
        }

        public async Task<string> PauseAsync(long taskId, long operatorId, string operatorName)
        {
            var task = await TaskRepo.GetAsync(taskId, readPreference: ReadPreference.PrimaryPreferred);
            if (task != null && AliPayCardUpgradeLifecycle.IsRollbackStatus(task.Status)) return "回滚任务不能暂停原升级";
            if (task != null && !AliPayCardUpgradeLifecycle.CanControl(task)) return "历史任务需迁移或版本切换中，不能暂停";
            if (task != null && !await IsCurrentTaskAsync(task)) return AliPayCardUpgradeLifecycle.ReadOnlyTaskError;
            if (task == null || task.Status != (int)AliPayCardUpgradeStatus.Upgrading)
            {
                return "只有升级中的任务可以暂停";
            }

            var token = Guid.NewGuid().ToString("N");
            var lease = await AcquireControlAsync(taskId, token);
            if (lease == null) return "任务仍在调度中，请稍后重试";
            try
            {
                if (lease.Status != task.Status) return "状态已变化，请刷新后重试";
                return await SetStatusAsync(lease, (int)AliPayCardUpgradeStatus.Paused, operatorId, operatorName, "暂停升级", token);
            }
            finally { await new AliPayCardUpgradeStore().ReleaseTaskAsync(taskId, token, DateTime.Now); }
        }

        public async Task<string> CancelAsync(long taskId, long operatorId, string operatorName)
        {
            var task = await TaskRepo.GetAsync(taskId, readPreference: ReadPreference.PrimaryPreferred);
            if (task == null)
            {
                return "任务不存在";
            }
            if (AliPayCardUpgradeLifecycle.IsRollbackStatus(task.Status)) return "回滚任务不能取消，请等待回滚完成";
            if (!AliPayCardUpgradeLifecycle.CanControl(task)) return "历史任务需迁移或版本切换中，不能取消";
            if (!await IsCurrentTaskAsync(task)) return AliPayCardUpgradeLifecycle.ReadOnlyTaskError;
            if (task.Status == (int)AliPayCardUpgradeStatus.Canceled)
            {
                var retryToken = Guid.NewGuid().ToString("N");
                var held = await AcquireControlAsync(taskId, retryToken);
                if (held == null) return "任务仍在调度中，请稍后重试";
                try
                {
                    if (held.Status != (int)AliPayCardUpgradeStatus.Canceled) return "状态已变化，请刷新后重试";
                    var config = await ConfigRepo.GetAsync(t => t.MallID == task.MallID, readPreference: ReadPreference.Primary);
                    if (config?.UpgradeTaskID != task.ID || config.CardVersion != 30)
                        return "配置状态同步失败，请核查本轮任务关联后重试";
                    var expected = config.UpgradeStatus;
                    if (expected != (int)AliPayCardUpgradeStatus.Canceled
                        && expected != (int)AliPayCardUpgradeStatus.PendingCheck
                        && expected != (int)AliPayCardUpgradeStatus.WaitingConfig
                        && expected != (int)AliPayCardUpgradeStatus.Configured
                        && expected != (int)AliPayCardUpgradeStatus.Upgrading
                        && expected != (int)AliPayCardUpgradeStatus.Paused
                        && expected != (int)AliPayCardUpgradeStatus.Failed)
                        return "配置状态已变化，请刷新后重试";
                    return await SetConfigStatusAsync(held, (int)AliPayCardUpgradeStatus.Canceled, expected, retryToken)
                        ? null : "配置状态同步失败，请核查本轮任务关联后重试";
                }
                finally { await new AliPayCardUpgradeStore().ReleaseTaskAsync(taskId, retryToken, DateTime.Now); }
            }

            var allowed = new[]
            {
                (int)AliPayCardUpgradeStatus.PendingCheck,
                (int)AliPayCardUpgradeStatus.WaitingConfig,
                (int)AliPayCardUpgradeStatus.Configured,
                (int)AliPayCardUpgradeStatus.Paused,
                (int)AliPayCardUpgradeStatus.Failed
            };
            if (!allowed.Contains(task.Status))
            {
                return "当前状态不能取消";
            }

            var store = new AliPayCardUpgradeStore();
            var token = Guid.NewGuid().ToString("N");
            var leased = await AcquireControlAsync(taskId, token);
            if (leased == null) return "任务仍在调度中，请稍后重试";
            try
            {
                if (leased.Status != task.Status || leased.CurrentStep == (int)AliPayCardUpgradeStep.ApplyingVersion)
                    return "状态已变化，请刷新后重试";
                if (leased.StatisticsBatch != null || leased.RetryBatchID != null || (leased.RetryBatch?.Count ?? 0) > 0)
                    return "重推批次或统计回执正在归集，请稍后重试";
                var receipts = await DetailRepo.GetListAsync(
                    t => t.TaskID == taskId && t.StatisticsPending,
                    null, t => t.ID, MallCoo.Framework.MongoDB.SortType.Ascending, 1, 0,
                    readPreference: ReadPreference.PrimaryPreferred);
                if (receipts != null && receipts.Count > 0) return "统计回执尚未归集，请稍后重试";
                var pending = await DetailRepo.GetListAsync(
                    t => t.TaskID == taskId && t.PendingStatistics.Count > 0,
                    null, t => t.ID, MallCoo.Framework.MongoDB.SortType.Ascending, 1, 0,
                    readPreference: ReadPreference.PrimaryPreferred);
                if (pending != null && pending.Count > 0) return "统计回执尚未归集，请稍后重试";
                var processing = await DetailRepo.GetListAsync(
                    t => t.TaskID == taskId && t.ProcessState == ProcessState.Processing,
                    null, t => t.ID, MallCoo.Framework.MongoDB.SortType.Ascending, 1, 0,
                    readPreference: ReadPreference.PrimaryPreferred);
                if (processing != null && processing.Count > 0) return "仍有明细执行中，请稍后重试";
                return await SetStatusAsync(leased, (int)AliPayCardUpgradeStatus.Canceled, operatorId, operatorName,
                    "取消升级（已更新的卡保留）", token);
            }
            finally
            {
                await store.ReleaseTaskAsync(taskId, token, DateTime.Now);
            }
        }

        public async Task<string> RetryFailedDetailsAsync(long taskId, IEnumerable<long> detailIds, long operatorId, string operatorName)
        {
            var task = await TaskRepo.GetAsync(taskId, readPreference: ReadPreference.PrimaryPreferred);
            if (task == null)
            {
                return "任务不存在";
            }
            if (AliPayCardUpgradeLifecycle.IsRollbackStatus(task.Status)) return "回滚任务不能重推原升级失败明细";
            if (!AliPayCardUpgradeLifecycle.CanControl(task)) return "历史任务需迁移或版本切换中，不能重推";
            if (!await IsCurrentTaskAsync(task)) return AliPayCardUpgradeLifecycle.ReadOnlyTaskError;

            if (task.Status != (int)AliPayCardUpgradeStatus.Upgrading
                && task.Status != (int)AliPayCardUpgradeStatus.Paused
                && task.Status != (int)AliPayCardUpgradeStatus.Failed)
            {
                return "当前状态不能重推失败明细";
            }

            if (task.DispatchLease != null && task.LeaseExpiresAt > DateTime.Now)
                return "任务正在调度中，请稍后重试";

            var ids = (detailIds ?? Enumerable.Empty<long>()).Distinct().Take(201).ToList();
            if (ids.Count > 200) return "每次最多重推200条";
            var store = new AliPayCardUpgradeStore();
            var token = Guid.NewGuid().ToString("N");
            var leaseTask = await AcquireControlAsync(taskId, token);
            if (leaseTask == null || leaseTask.Status != task.Status)
            {
                if (leaseTask != null) await store.ReleaseTaskAsync(taskId, token, DateTime.Now);
                return "任务正在调度或状态已变化，请稍后重试";
            }
            try
            {
            if (ids.Count == 0) return "没有可重推的失败明细";
            if (!await store.ReserveRetryBatchAsync(taskId, token, ids, DateTime.Now))
                return "失败明细状态或重推批次已变化，请刷新后重试";
            var reset = 0;
            foreach (var id in ids)
            {
                if (!await store.RenewTaskAsync(taskId, token, DateTime.Now, DateTime.Now.AddMinutes(10)))
                    return "租约已失效，重推批次将由周期任务恢复";
                if (!await store.RetryReservedDetailAsync(taskId, token, id, DateTime.Now))
                    return "重推批次尚未完成，周期任务将继续恢复";
                reset++;
            }

            if (reset > 0 && AliPayCardUpgradeLifecycle.StatusAfterRetry(task.Status) != task.Status)
            {
                var resumed = await TaskRepo.UpdateOneAsync(
                    t => t.ID == taskId && t.TaskModelVersion == 2 && t.Status == (int)AliPayCardUpgradeStatus.Failed
                        && t.CurrentStep != (int)AliPayCardUpgradeStep.ApplyingVersion
                        && t.DispatchLease == token && t.LeaseExpiresAt > DateTime.Now,
                    Builders<AliPayCardUpgradeTask>.Update
                        .Set(t => t.Status, AliPayCardUpgradeLifecycle.StatusAfterRetry(task.Status))
                        .Set(t => t.NextDispatchTime, (DateTime?)DateTime.Now)
                        .Set(t => t.UpdateTime, DateTime.Now));
                if (resumed == null || resumed.MatchedCount == 0
                    || !await SetConfigStatusAsync(leaseTask, (int)AliPayCardUpgradeStatus.Upgrading, task.Status, token))
                    return "明细已重推，但状态同步失败，请刷新后重试";
            }

            // 回执尚未归集时保留父批次，周期任务确认归集后清除。

            await WriteLogAsync(task.MallID, task.ID, 4, 1, task.CurrentStep, "重推失败明细 " + reset + " 条", null, operatorId, operatorName);
            return reset == 0 ? "没有可重推的失败明细" : null;
            }
            finally
            {
                await store.ReleaseTaskAsync(taskId, token, DateTime.Now);
            }
        }

        private async Task<List<AliPayCardCheckItem>> RunCheckAsync(long mallId)
        {
            var config = await ConfigRepo.GetAsync(t => t.MallID == mallId, readPreference: ReadPreference.Primary);
            var mall = await MallRepo.GetAsync(t => t.ID == mallId);
            var templates = await TemplateRepo.GetListAsync(t =>
                t.MallID == mallId
                && t.SNSType == SNSType.AliPay
                && t.CardVersion == (int)AliPayCardVersion.V3_1
                && t.MemberCardConfigID == 0
                && t.IsDeleted == false,
                null, t => t.ID, MallCoo.Framework.MongoDB.SortType.Ascending, 2, 0,
                readPreference: ReadPreference.Primary);
            var input = new AliPayCardCheckInput
            {
                UnifiedBackgroundImage = config?.UnifiedBackgroundImage,
                BackgroundReachable = await IsReachableAsync(config?.UnifiedBackgroundImage),
                IsDiyCardTitle = config?.IsDiyCardTitile ?? false,
                DiyCardTitle = config?.DiyCardTitle,
                MallName = mall?.Name,
                CardNoShowWays = config?.CardNoShowWays ?? 0,
                ProjectTemplateCount = templates?.Count ?? 0,
                ProjectTemplateRefId = templates != null && templates.Count == 1 ? templates[0].RefID : null
            };

            var failed = AliPayCardConfigChecker.Check(input);
            if (templates == null || templates.Count == 0)
            {
                var templateItem = failed.FirstOrDefault(x => x.Code == "C-4");
                if (templateItem == null)
                {
                    failed.Add(new AliPayCardCheckItem
                    {
                        Code = "C-4",
                        Name = "合并模板",
                        Reason = "未找到3.1项目级会员卡模板，请填写集团共用模板ID或保存卡详情创建模板"
                    });
                }
                else
                {
                    templateItem.Reason = "未找到3.1项目级会员卡模板，请填写集团共用模板ID或保存卡详情创建模板";
                }
            }

            return failed;
        }

        private static async Task<bool> IsReachableAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return false;
            }

            try
            {
                using var response = await Http.GetAsync(url);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Trace.TraceWarning("统一背景图不可访问 " + url + " " + ex);
                return false;
            }
        }

        private static async Task<bool> IsCurrentTaskAsync(AliPayCardUpgradeTask task)
        {
            if (task == null) return false;
            var config = await ConfigRepo.GetAsync(t => t.MallID == task.MallID, readPreference: ReadPreference.Primary);
            return AliPayCardUpgradeLifecycle.IsCurrent(task, config?.UpgradeTaskID ?? 0);
        }

        private static Task<AliPayCardUpgradeTask> AcquireControlAsync(long taskId, string token) =>
            new AliPayCardUpgradeStore().AcquireControlTaskAsync(taskId, token);

        private async Task<string> SetStatusAsync(AliPayCardUpgradeTask task, int next, long operatorId, string operatorName, string message, string token = null)
        {
            if (token == null)
            {
                var controlToken = Guid.NewGuid().ToString("N");
                var held = await AcquireControlAsync(task.ID, controlToken);
                if (held == null) return "任务正在调度中，请稍后重试";
                try
                {
                    if (held.Status != task.Status) return "状态已变化，请刷新后重试";
                    return await SetStatusAsync(held, next, operatorId, operatorName, message, controlToken);
                }
                finally { await new AliPayCardUpgradeStore().ReleaseTaskAsync(task.ID, controlToken, DateTime.Now); }
            }
            var now = DateTime.Now;
            var filter = Builders<AliPayCardUpgradeTask>.Filter.And(
                Builders<AliPayCardUpgradeTask>.Filter.Eq(t => t.ID, task.ID),
                Builders<AliPayCardUpgradeTask>.Filter.Eq(t => t.TaskModelVersion, 2),
                Builders<AliPayCardUpgradeTask>.Filter.Eq(t => t.Status, task.Status),
                Builders<AliPayCardUpgradeTask>.Filter.Ne(t => t.CurrentStep, (int)AliPayCardUpgradeStep.ApplyingVersion),
                Builders<AliPayCardUpgradeTask>.Filter.Eq(t => t.DispatchLease, token),
                Builders<AliPayCardUpgradeTask>.Filter.Gt(t => t.LeaseExpiresAt, now));
            var updated = await TaskRepo.UpdateOneAsync(filter,
                Builders<AliPayCardUpgradeTask>.Update.Set(t => t.Status, next)
                    .Set(t => t.IsActive, next != (int)AliPayCardUpgradeStatus.Canceled)
                    .Set(t => t.UpdateTime, now));
            if (updated == null || updated.MatchedCount == 0)
            {
                return "状态已变化，请刷新后重试";
            }

            if (!await SetConfigStatusAsync(task, next, task.Status, token))
            {
                Trace.TraceError("任务状态已更新但配置状态同步失败，MallID=" + task.MallID + " TaskID=" + task.ID + " From=" + task.Status + " To=" + next);
                return "任务状态已更新，但配置状态同步失败，请刷新后重试";
            }

            await WriteLogAsync(task.MallID, task.ID, 4, 1, task.CurrentStep, message, null, operatorId, operatorName);
            return null;
        }

        private static async Task<bool> SetConfigStatusAsync(AliPayCardUpgradeTask task, int status, int expectedStatus, string token)
        {
            if ((expectedStatus == (int)AliPayCardUpgradeStatus.Completed || expectedStatus == (int)AliPayCardUpgradeStatus.Canceled)
                && status != expectedStatus)
            {
                Trace.TraceError("拒绝覆盖已结束的配置状态，MallID=" + task.MallID + " Expected=" + expectedStatus + " Target=" + status);
                return false;
            }

            var store = new AliPayCardUpgradeStore();
            if (!await store.RenewTaskAsync(task.ID, token, DateTime.Now, DateTime.Now.AddMinutes(10))) return false;
            var owner = await TaskRepo.GetAsync(t => t.ID == task.ID && t.DispatchLease == token,
                readPreference: ReadPreference.Primary);
            if (owner == null || owner.LeaseExpiresAt <= DateTime.Now || owner.MallID != task.MallID
                || owner.CurrentStep == (int)AliPayCardUpgradeStep.ApplyingVersion || owner.Status != status)
                return false;
            var filter = Builders<AliPayCRMConfig>.Filter.Where(t => t.MallID == task.MallID
                    && t.UpgradeTaskID == task.ID && t.CardVersion == 30 && t.UpgradeStatus == expectedStatus)
                & AliPayCardUpgradeStore.ConfigFenceFilter(task.ID, owner.LeaseVersion);
            var update = Builders<AliPayCRMConfig>.Update.Set(t => t.UpgradeStatus, status)
                .Set(t => t.UpgradeLeaseVersion, owner.LeaseVersion).Set(t => t.UpdateTime, DateTime.Now);
            var updated = await ConfigRepo.UpdateOneAsync(filter, update);
            if (updated?.MatchedCount > 0) return true;
            // 同目标也要执行带 fence 的 CAS，不能靠读取相等状态直接宣布成功。
            var same = Builders<AliPayCRMConfig>.Filter.Where(t => t.MallID == task.MallID
                    && t.UpgradeTaskID == task.ID && t.CardVersion == 30 && t.UpgradeStatus == status)
                & AliPayCardUpgradeStore.ConfigFenceFilter(task.ID, owner.LeaseVersion);
            return (await ConfigRepo.UpdateOneAsync(same, update))?.MatchedCount > 0;
        }

        private sealed class LifecycleOperations : IAliPayCardUpgradeLifecycleOperations
        {
            private readonly AliPayCardUpgradeMpBusiness business;
            private readonly AliPayCardUpgradeTask leased;
            private readonly string token;

            public LifecycleOperations(AliPayCardUpgradeMpBusiness business, AliPayCardUpgradeTask leased, string token)
            { this.business = business; this.leased = leased; this.token = token; }

            public Task<AliPayCardUpgradeTask> GetAsync(long id) => Task.FromResult(leased);

            public async Task<string> CheckAndGetTargetAsync(AliPayCardUpgradeTask task)
            {
                var failed = await business.RunCheckAsync(task.MallID);
                if (failed.Count > 0) throw new InvalidOperationException(string.Join("；", failed.Select(x => x.Code + " " + x.Reason)));
                var templates = await TemplateRepo.GetListAsync(t => t.MallID == task.MallID
                    && t.SNSType == SNSType.AliPay
                    && t.CardVersion == (int)AliPayCardVersion.V3_1
                    && t.MemberCardConfigID == 0 && !t.IsDeleted,
                    null, t => t.ID, MallCoo.Framework.MongoDB.SortType.Ascending, 2, 0,
                    readPreference: ReadPreference.Primary);
                if (templates == null || templates.Count != 1 || string.IsNullOrWhiteSpace(templates[0].RefID))
                    throw new InvalidOperationException("缺少唯一3.1项目模板");
                var config = await ConfigRepo.GetAsync(t => t.MallID == task.MallID, readPreference: ReadPreference.Primary);
                if (config == null || config.UpgradeTaskID != task.ID || config.UpgradeStatus != task.Status || config.CardVersion != 30)
                    throw new InvalidOperationException("配置已变化，请刷新后重试");
                return templates[0].RefID;
            }

            public async Task<bool> ChangeStatusAsync(AliPayCardUpgradeTask task, int nextStatus, string target)
            {
                var now = DateTime.Now;
                if (!await new AliPayCardUpgradeStore().RenewTaskAsync(task.ID, token, now, now.AddMinutes(10))) return false;
                var filter = Builders<AliPayCardUpgradeTask>.Filter.And(
                    Builders<AliPayCardUpgradeTask>.Filter.Eq(t => t.ID, task.ID),
                    Builders<AliPayCardUpgradeTask>.Filter.Eq(t => t.TaskModelVersion, 2),
                    Builders<AliPayCardUpgradeTask>.Filter.Eq(t => t.Status, task.Status),
                    Builders<AliPayCardUpgradeTask>.Filter.Ne(t => t.CurrentStep, (int)AliPayCardUpgradeStep.ApplyingVersion),
                    Builders<AliPayCardUpgradeTask>.Filter.Eq(t => t.DispatchLease, token),
                    Builders<AliPayCardUpgradeTask>.Filter.Gt(t => t.LeaseExpiresAt, now));
                var update = Builders<AliPayCardUpgradeTask>.Update
                    .Set(t => t.Status, nextStatus).Set(t => t.UpdateTime, now)
                    .Set(t => t.NextDispatchTime, (DateTime?)now);
                if (target != null)
                    update = update.Set(t => t.TargetTemplateID, target)
                        .Set(t => t.Initialized, false)
                        .Set(t => t.CurrentStep, (int)AliPayCardUpgradeStep.Initializing)
                        .Set(t => t.CurrentStepName, "初始化")
                        .Set(t => t.StartTime, (DateTime?)now);
                var result = await TaskRepo.UpdateOneAsync(filter, update);
                return result != null && result.MatchedCount > 0;
            }

            public async Task<bool> SyncConfigAsync(AliPayCardUpgradeTask task, int from, int to)
            {
                if (await SetConfigStatusAsync(task, to, from, token)) return true;
                if (to != (int)AliPayCardUpgradeStatus.Upgrading) return false;
                var config = await ConfigRepo.GetAsync(t => t.MallID == task.MallID, readPreference: ReadPreference.PrimaryPreferred);
                if (config?.UpgradeTaskID != task.ID || config.CardVersion != 30) return false;
                if (config.UpgradeStatus != (int)AliPayCardUpgradeStatus.Configured
                    && config.UpgradeStatus != (int)AliPayCardUpgradeStatus.Upgrading
                    && config.UpgradeStatus != (int)AliPayCardUpgradeStatus.Paused
                    && config.UpgradeStatus != (int)AliPayCardUpgradeStatus.Failed) return false;
                return await SetConfigStatusAsync(task, to, config.UpgradeStatus, token);
            }
        }

        private static async Task WriteLogAsync(long mallId, long taskId, int logType, int level, int step, string message, string detail, long operatorId, string operatorName)
        {
            try
            {
                await LogRepo.InsertAsync(new AliPayCardUpgradeLog
                {
                    MallID = mallId,
                    TaskID = taskId,
                    LogType = logType,
                    Level = level,
                    Step = step,
                    Message = message,
                    Detail = detail,
                    OperatorID = operatorId,
                    Operator = operatorName
                });
            }
            catch (Exception ex)
            {
                Trace.TraceError("写入升级日志失败 " + ex);
            }
        }
    }
}
