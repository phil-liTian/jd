using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository.AliPay;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgentOnline;
using NLog;

namespace Mc.ClientUser.Service.TaskService
{
    public class AliPayCardUpgradeTspService
    {
        public const int LockTimeoutMinutes = 30;
        private const int LeaseMinutes = 15;
        private const int MaxMaintenanceLimit = 5000;
        private readonly IAliPayCardUpgradeStore store;
        private readonly IAliPayCardUpgradeDispatcher dispatcher;
        private readonly IAliPayCardUpgradeOperations operations;
        private readonly Func<DateTime> clock;
        private readonly Logger logger = LogManager.GetCurrentClassLogger();

        public AliPayCardUpgradeTspService(string appId) : this(new AliPayCardUpgradeStore(),
            new AliPayCardUpgradeDispatcher(appId), new AliPayCardUpgradeOperations()) { }

        public AliPayCardUpgradeTspService(IAliPayCardUpgradeStore store, IAliPayCardUpgradeDispatcher dispatcher,
            IAliPayCardUpgradeOperations operations, Func<DateTime> clock = null)
        {
            this.store = store;
            this.dispatcher = dispatcher;
            this.operations = operations;
            this.clock = clock ?? (() => DateTime.Now);
        }

        public async Task<ResponseModel> EnqueueAsync(int batchLimit = 100)
        {
            if (!ValidLimit(batchLimit, AliPayCardUpgradeStore.MaxEnqueueLimit))
                return InvalidLimit(AliPayCardUpgradeStore.MaxEnqueueLimit);
            var attempted = 0;
            var succeeded = 0;
            var failures = 0;
            var deadline = clock().AddSeconds(45);
            var tasks = await store.GetDispatchAsync(clock(), Math.Min(batchLimit, 20));
            foreach (var candidate in tasks ?? new List<AliPayCardUpgradeTask>())
            {
                if (attempted >= batchLimit || clock() >= deadline) break;
                var token = Token();
                var task = await store.AcquireTaskAsync(candidate.ID, token, clock(), clock().AddMinutes(LeaseMinutes));
                if (task == null) continue;
                var lease = TaskLease(task.ID, token, deadline);
                try
                {
                    if (HasRetryBatch(task) || task.Status != 20 || task.CurrentStep == (int)AliPayCardUpgradeStep.ApplyingVersion) continue;
                    await lease.CheckWorkAsync();
                    if (!await store.SynchronizeConfigAsync(task, 20, false, clock())) continue;
                    if (!task.Initialized)
                    {
                        if (!await InitializeAsync(task, token, lease)) continue;
                        task = await store.GetTaskAsync(task.ID);
                    }
                    if (task == null || task.Status != 20) continue;
                    await lease.CheckWorkAsync();
                    var backlog = await store.GetBacklogAsync(task.ID, batchLimit, clock());
                    if (backlog.InFlight >= batchLimit * 2) continue;
                    var budget = batchLimit - attempted;
                    await lease.CheckWorkAsync();
                    var candidates = await store.GetUnsentAsync(task.ID, clock(), budget)
                        ?? new List<AliPayCardUpgradeDetail>();
                    var prepared = 0;
                    while (backlog.Unsent <= batchLimit && candidates.Count < budget
                        && !task.ScanCompleted && prepared < budget)
                    {
                        await lease.CheckWorkAsync();
                        var size = Math.Min(budget - candidates.Count, budget - prepared);
                        var page = task.SourceBatch?.Take(size).ToList();
                        if (page == null || page.Count == 0)
                        {
                            page = await store.GetSourcePageAsync(task.MallID, task.ScanCursor, task.SourceUpperID, size)
                                ?? new List<Mc.ClientUser.Entity.MallCardSNS>();
                            await lease.CheckWorkAsync();
                            if (page.Count > 0
                                && !await store.ReserveSourceBatchAsync(task.ID, token, task.ScanCursor, page, clock()))
                                throw new InvalidOperationException("保存待生成批次失败");
                        }
                        if (page.Count > 0)
                        {
                            await lease.CheckWorkAsync();
                            var generated = await store.CreateDetailsAsync(task, page, clock());
                            if (generated == null || generated.Count != page.Count
                                || !generated.Select(d => d.MallCardSNSID).OrderBy(id => id)
                                    .SequenceEqual(page.Select(c => c.ID)))
                                throw new InvalidOperationException("本批明细未全部生成，保留预留批次重试");
                            candidates = candidates.Concat(generated).GroupBy(d => d.ID).Select(g => g.First()).ToList();
                            prepared += page.Count;
                        }
                        var cursor = page.Count == 0 ? task.ScanCursor : page[page.Count - 1].ID;
                        await lease.CheckWorkAsync();
                        if (!await store.SaveScanAsync(task.ID, token, task.ScanCursor, cursor, page.Count == 0, clock()))
                            throw new InvalidOperationException("保存扫描进度失败");
                        task.ScanCursor = cursor;
                        task.ScanCompleted = page.Count == 0;
                        task.SourceBatch?.RemoveAll(c => c.ID <= cursor);
                    }
                    if (candidates.Count == 0) continue;
                    await lease.CheckWorkAsync();
                    var outgoing = await store.AcquirePushBatchAsync(task.ID, candidates.Select(d => d.ID).ToList(),
                        token, clock(), clock().AddMinutes(LeaseMinutes));
                    if (outgoing.Count == 0) continue;
                    await lease.CheckWorkAsync();
                    attempted += outgoing.Count;
                    var delivery = await dispatcher.SendAsync(outgoing);
                    await lease.CheckAsync();
                    var delivered = new HashSet<long>(delivery?.Succeeded ?? Array.Empty<long>());
                    var failed = new HashSet<long>(delivery?.Failed ?? Array.Empty<long>());
                    var confirmed = outgoing.Where(d => delivered.Contains(d.ID) && !failed.Contains(d.ID)).ToList();
                    var rejected = outgoing.Where(d => failed.Contains(d.ID) && !delivered.Contains(d.ID)).ToList();
                    if (confirmed.Count > 0)
                        succeeded += await store.EnqueueSuccessBatchAsync(confirmed, token, clock());
                    if (rejected.Count > 0)
                    {
                        await lease.CheckAsync();
                        failures += await store.EnqueueFailBatchAsync(rejected, token, delivery?.Error ?? "TSP推送失败", clock());
                    }
                    await lease.CheckWorkAsync();
                    await store.AdvancePushCursorAsync(task.ID, token, batchLimit, clock());
                }
                catch (WorkBudgetExceededException) { }
                catch (Exception ex)
                {
                    logger.Error(ex, $"支付宝升级推送失败 TaskID={candidate.ID}");
                    await operations.WriteLogAsync(task, 3, "本批推送中断，已有明细保留恢复：" + ex.Message);
                }
                finally
                {
                    await lease.DisposeAsync();
                    await store.ReleaseTaskAsync(candidate.ID, token, clock());
                }
            }
            return new ResponseModel { Message = $"交付尝试 {attempted}，本次确认成功 {succeeded}，确认失败 {failures}" };
        }

        private async Task<bool> InitializeAsync(AliPayCardUpgradeTask task, string token, Lease lease)
        {
            if (string.IsNullOrWhiteSpace(task.TargetTemplateID))
            {
                await operations.WriteLogAsync(task, 3, "缺少本轮固定目标模板");
                return false;
            }
            await lease.CheckWorkAsync();
            var prepared = await operations.PrepareAsync(task, lease.CheckWorkAsync);
            if (prepared == null || prepared.Code != 1)
            {
                await operations.WriteLogAsync(task, 3, prepared?.Message ?? "准备开卡表单无响应");
                return false;
            }
            await lease.CheckWorkAsync();
            if (!task.SourceBoundaryCaptured)
            {
                await lease.CheckWorkAsync();
                var upper = await store.GetSourceUpperAsync(task.MallID);
                await lease.CheckWorkAsync();
                if (!await store.CaptureSourceBoundaryAsync(task.ID, token, upper, clock())) return false;
                task = await store.GetTaskAsync(task.ID);
            }
            await lease.CheckWorkAsync();
            var count = await store.CountSourceAsync(task.MallID, task.SourceUpperID);
            await lease.CheckWorkAsync();
            return await store.InitializeAsync(task.ID, token, task.SourceUpperID, count, task.TargetTemplateID, clock());
        }

        public async Task<ResponseModel> DequeueAsync(long detailId)
        {
            if (detailId <= 0) return new ResponseModel { Code = -1, Message = "明细ID无效" };
            var detail = await store.GetDetailAsync(detailId);
            if (detail == null) return new ResponseModel { Code = -1, Message = "明细不存在" };
            if (Terminal(detail.ProcessState)) return new ResponseModel { Message = "已处理" };
            var task = await store.GetTaskAsync(detail.TaskID);
            if (task == null || task.TaskModelVersion != 2) return new ResponseModel { Code = -1, Message = "任务需转换到新处理模型" };
            if (task.Status == (int)AliPayCardUpgradeStatus.Completed || task.Status == (int)AliPayCardUpgradeStatus.Canceled)
                return new ResponseModel { Message = "父任务已结束" };
            var token = Token();
            detail = await store.DequeueAsync(detailId, token, clock(), clock().AddMinutes(LeaseMinutes));
            if (detail == null)
            {
                var current = await store.GetDetailAsync(detailId);
                if (current != null && (DurableOutcome(current) || current.NextRetryTime > clock()))
                    return new ResponseModel { Message = "已处理或已安排重试" };
                return new ResponseModel { Code = -1, Message = "明细正由其他回调处理" };
            }
            await using var lease = ProcessLease(detailId, token);
            var attempted = false;
            try
            {
                task = await store.GetTaskAsync(detail.TaskID);
                if (task == null || task.Status != 20 || task.CurrentStep == (int)AliPayCardUpgradeStep.ApplyingVersion)
                {
                    if (!await store.UnDequeueAsync(detail, token, "父任务暂不可执行", clock(), clock()))
                        return NotSaved();
                    return new ResponseModel { Message = "已停放，恢复后重推" };
                }
                var result = await operations.ExecuteAsync(detail, async () =>
                {
                    await lease.CheckAsync();
                    var parent = await store.GetTaskAsync(detail.TaskID);
                    if (parent == null || parent.Status != 20 || parent.CurrentStep == (int)AliPayCardUpgradeStep.ApplyingVersion)
                        throw new AliPayCardUpdateDeferredException("父任务已暂停、取消或回滚");
                    var started = await store.BeginAttemptAsync(detailId, token, clock(), remote: true);
                    if (started == null) throw new InvalidOperationException("明细执行租约已失效");
                    detail = started;
                    attempted = true;
                });
                await lease.CheckAsync();
                if (result?.Code == 2)
                {
                    return await store.UnDequeueAsync(detail, token, "卡关系正在更新", clock().AddSeconds(10), clock())
                        ? new ResponseModel { Message = "卡关系忙，已安排重推" } : NotSaved();
                }
                var outcome = result?.Code == 1
                    ? (result is AliPayCardUpdateResult { IsSkipped: true } || result.Message == "Skipped"
                        ? "Skipped" : "Success")
                    : (detail.AttemptCount < detail.MaxRetry + 1 ? "Retry" : "Failed");
                if (!attempted && result?.Code != 1)
                {
                    var started = await store.BeginAttemptAsync(detailId, token, clock());
                    if (started == null) return NotSaved();
                    detail = started;
                    outcome = detail.AttemptCount < detail.MaxRetry + 1 ? "Retry" : "Failed";
                }
                if (result is AliPayCardUpdateResult { IsPermanentFailure: true } && result.Code != 1)
                    outcome = "Failed";
                string error = null;
                if (result == null) error = "改卡无响应";
                else if (result.Code != 1) error = string.IsNullOrWhiteSpace(result.Message)
                    ? "支付宝改卡失败" : result.Message;
                else if (outcome == "Skipped") error = result.Message;
                if (!await store.SettleAsync(detail, token, outcome, error, clock())) return NotSaved();
                await operations.WriteLogAsync(task, result?.Code == 1 ? 1 : 3, $"明细{detailId}：{outcome} {result?.Message}");
                return new ResponseModel { Message = outcome == "Retry" ? "失败已安排重试" : "结果已保存" };
            }
            catch (Exception ex)
            {
                logger.Error(ex, $"支付宝升级回调异常 DetailID={detailId}");
                try
                {
                    var current = await store.GetDetailAsync(detailId);
                    if (current != null && DurableOutcome(current)) return new ResponseModel { Message = "结果已保存" };
                    await lease.CheckAsync();
                    var started = attempted ? current : await store.BeginAttemptAsync(detailId, token, clock());
                    if (started == null) return NotSaved();
                    var outcome = started.AttemptCount < started.MaxRetry + 1 ? "Retry" : "Failed";
                    if (await store.SettleAsync(started, token, outcome, ex.Message, clock())) return new ResponseModel { Message = "异常已保存，按本地策略重试" };
                }
                catch (Exception saveError) { logger.Error(saveError, "保存升级异常结果失败"); }
                return NotSaved();
            }
        }

        public async Task<ResponseModel> MaintainAsync(int batchLimit = 100)
        {
            if (!ValidLimit(batchLimit, MaxMaintenanceLimit)) return InvalidLimit(MaxMaintenanceLimit);
            var budget = batchLimit;
            var deadline = clock().AddSeconds(45);
            var tasks = await store.GetMaintenanceAsync(clock(), Math.Min(batchLimit, 20));
            foreach (var candidate in tasks ?? new List<AliPayCardUpgradeTask>())
            {
                if (budget <= 0 || clock() >= deadline) break;
                var token = Token();
                var task = await store.AcquireTaskAsync(candidate.ID, token, clock(), clock().AddMinutes(LeaseMinutes));
                if (task == null) continue;
                var lease = TaskLease(task.ID, token, deadline);
                try
                {
                    await lease.CheckWorkAsync();
                    if (!task.Initialized && task.Status == 20)
                    {
                        if (!await InitializeAsync(task, token, lease)) continue;
                        task = await store.GetTaskAsync(task.ID);
                    }
                    if (task == null) continue;
                    if (task.StatisticsBatch != null)
                    {
                        budget -= await AggregateAsync(task, token, Math.Min(100, budget), lease);
                        task = await store.GetTaskAsync(task.ID);
                    }
                    if (task == null) continue;
                    await lease.CheckWorkAsync();
                    if (budget > 0 && HasRetryBatch(task))
                        budget -= await RecoverRetryBatchAsync(task, token, budget, lease);
                    await lease.CheckWorkAsync();
                    if (task.Status == 20 && task.CurrentStep != (int)AliPayCardUpgradeStep.ApplyingVersion)
                        await store.SynchronizeConfigAsync(task, 20, false, clock());
                    await lease.CheckWorkAsync();
                    if (budget > 0) budget -= await store.RecoverAsync(task.ID, token, clock(), Math.Min(500, budget), lease.CanContinueWorkAsync);
                    while (budget > 0 && task.StatisticsBatch == null)
                    {
                        var aggregated = await AggregateAsync(task, token, Math.Min(100, budget), lease);
                        budget -= aggregated;
                        if (aggregated == 0 || budget == 0) break;
                        await lease.CheckWorkAsync();
                        task = await store.GetTaskAsync(task.ID);
                        if (task == null) break;
                    }
                    if (task == null) continue;
                    await lease.CheckWorkAsync();
                    await ClearRetryBatchAsync(task, token, lease);
                    await lease.CheckWorkAsync();
                    await store.AdvancePushCursorAsync(task.ID, token, batchLimit, clock());
                    await lease.CheckWorkAsync();
                    if (task.ScanCompleted) await store.FinalizeTotalAsync(task.ID, token, clock());
                    await lease.CheckWorkAsync();
                    task = await store.GetTaskAsync(task.ID);
                    if (task != null) await FinishAsync(task, token, lease);
                }
                catch (WorkBudgetExceededException) { }
                catch (Exception ex)
                {
                    logger.Error(ex, $"支付宝升级维护异常 TaskID={candidate.ID}");
                    await operations.WriteLogAsync(task, 3, "维护中断，可恢复：" + ex.Message);
                }
                finally
                {
                    await lease.DisposeAsync();
                    await store.ReleaseTaskAsync(candidate.ID, token, clock());
                }
            }
            return new ResponseModel { Message = "任务恢复和统计已执行" };
        }

        public Task<ResponseModel> CompensateAsync(int batchLimit = 100) =>
            ValidLimit(batchLimit) ? operations.CompensateAsync(batchLimit) : Task.FromResult(InvalidLimit());

        private async Task<int> RecoverRetryBatchAsync(AliPayCardUpgradeTask task, string token, int limit, Lease lease)
        {
            if (string.IsNullOrEmpty(task.RetryBatchID) || task.RetryBatch == null
                || task.RetryBatch.Count == 0 || task.RetryBatch.Count > 200)
                throw new InvalidOperationException("重推批次记录不完整");
            var recovered = 0;
            foreach (var id in task.RetryBatch)
            {
                if (recovered >= limit) break;
                await lease.CheckWorkAsync();
                var detail = await store.GetDetailAsync(id);
                if (detail?.TaskID != task.ID) throw new InvalidOperationException("重推明细不属于当前任务");
                if (detail.LastRetryBatchID == task.RetryBatchID) continue;
                await lease.CheckWorkAsync();
                if (!await store.RetryReservedDetailAsync(task.ID, token, id, clock())) break;
                recovered++;
            }
            return recovered;
        }

        private async Task ClearRetryBatchAsync(AliPayCardUpgradeTask task, string token, Lease lease)
        {
            if (!HasRetryBatch(task)) return;
            await lease.CheckWorkAsync();
            if (!await store.ClearRetryBatchAsync(task.ID, token, clock())) return;
            await lease.CheckWorkAsync();
            task = await store.GetTaskAsync(task.ID);
            if (task?.Status == (int)AliPayCardUpgradeStatus.Upgrading)
            {
                await lease.CheckWorkAsync();
                await store.SynchronizeConfigAsync(task, (int)AliPayCardUpgradeStatus.Upgrading, false, clock());
            }
        }

        private async Task<int> AggregateAsync(AliPayCardUpgradeTask task, string token, int limit, Lease lease)
        {
            await lease.CheckWorkAsync();
            var batch = task.StatisticsBatch;
            var count = Math.Min(limit, batch?.Receipts.Count ?? 0);
            if (batch == null)
            {
                var details = await store.GetStatisticsAsync(task.ID, limit);
                if (details == null || details.Count == 0) return 0;
                batch = new AliPayCardUpgradeStatisticsBatch
                {
                    ID = Token(), Applied = false,
                    Receipts = details.SelectMany(x => x.PendingStatistics ?? new List<AliPayCardUpgradeStatistics>())
                        .Take(Math.Min(100, limit)).ToList()
                };
                if (batch.Receipts.Count == 0) return 0;
                count = batch.Receipts.Count;
                await lease.CheckWorkAsync();
                if (!await store.PrepareStatisticsAsync(task.ID, token, batch, clock())) throw new InvalidOperationException("保存统计批次失败");
            }
            await lease.CheckWorkAsync();
            if (!batch.Applied && !await store.ApplyStatisticsAsync(task.ID, token, batch.ID, clock()))
                throw new InvalidOperationException("应用统计批次失败");
            await lease.CheckWorkAsync();
            if (!await store.AcknowledgeStatisticsAsync(batch, token, limit, clock())) return count;
            await lease.CheckAsync();
            if (!await store.ClearStatisticsAsync(task.ID, token, batch.ID, clock())) throw new InvalidOperationException("确认统计批次失败");
            return count;
        }

        private async Task FinishAsync(AliPayCardUpgradeTask task, string token, Lease lease)
        {
            await lease.CheckWorkAsync();
            if (HasRetryBatch(task)) return;
            if (task.Status == 21 || task.Status == 22)
            {
                await lease.CheckWorkAsync();
                await store.SynchronizeConfigAsync(task, task.Status, false, clock());
                return;
            }
            if (task.Status != 20) return;
            if (task.CurrentStep == (int)AliPayCardUpgradeStep.ApplyingVersion)
            {
                if (await operations.IsVersionAppliedAsync(task))
                {
                    await lease.CheckWorkAsync();
                    await store.SetTaskStatusAsync(task.ID, token, 30, (int)AliPayCardUpgradeStep.Finished, null, clock());
                    return;
                }
            }
            await lease.CheckWorkAsync();
            if (!await store.SynchronizeConfigAsync(task, 20, false, clock())) return;
            await lease.CheckWorkAsync();
            if (!task.Initialized || !task.ScanCompleted || (task.SourceBatch?.Count ?? 0) > 0
                || task.StatisticsBatch != null || await store.HasPendingAsync(task.ID)) return;
            await lease.CheckWorkAsync();
            // 最终失败也属于已处理明细，保留失败记录供人工处理，不阻止项目切换版本。
            if (task.ProcessedCount != task.TotalCount || task.TotalCount != task.GeneratedCount) return;
            await lease.CheckWorkAsync();
            var prepared = await operations.PrepareAsync(task, lease.CheckWorkAsync);
            if (prepared?.Code != 1) return;
            await lease.CheckWorkAsync();
            if (!await store.SetTaskStatusAsync(task.ID, token, 20, (int)AliPayCardUpgradeStep.ApplyingVersion, null, clock())) return;
            await lease.CheckWorkAsync();
            if (!await store.SynchronizeConfigAsync(task, 30, true, clock())) return;
            await lease.CheckAsync();
            if (await store.SetTaskStatusAsync(task.ID, token, 30, (int)AliPayCardUpgradeStep.Finished, null, clock()))
                await operations.WriteLogAsync(task, task.FailCount > 0 ? 2 : 1,
                    task.FailCount > 0
                        ? $"历史明细处理已结束，配置确认切换3.1；保留失败明细 {task.FailCount} 条，待人工处理"
                        : "历史明细已完成，配置确认切换3.1");
        }

        private Lease TaskLease(long id, string token, DateTime deadline) => new Lease(
            () => store.RenewTaskAsync(id, token, clock(), clock().AddMinutes(LeaseMinutes)), () => clock() < deadline);
        private Lease ProcessLease(long id, string token) => new Lease(() => store.RenewProcessAsync(id, token, clock(), clock().AddMinutes(LeaseMinutes)));
        private static bool Terminal(ProcessState state) => state == ProcessState.Success || state == ProcessState.Fail;
        private static bool DurableOutcome(AliPayCardUpgradeDetail detail) => Terminal(detail.ProcessState)
            || (detail.ProcessState == ProcessState.NotProcess && detail.Outcome == "Retry" && detail.StatisticsPending);
        private static bool ValidLimit(int limit, int maxLimit = 500) => limit >= 1 && limit <= maxLimit;
        private static ResponseModel InvalidLimit(int maxLimit = 500) =>
            new ResponseModel { Code = -1, Message = $"limit必须为1至{maxLimit}，默认100" };
        private static ResponseModel NotSaved() => new ResponseModel { Code = -1, Message = "结果尚未可靠保存，请TSP重试" };
        private static string Token() => Guid.NewGuid().ToString("N");

        private static bool HasRetryBatch(AliPayCardUpgradeTask task) =>
            !string.IsNullOrEmpty(task.RetryBatchID) || (task.RetryBatch?.Count ?? 0) > 0;

        private sealed class WorkBudgetExceededException : Exception { }

        private sealed class Lease : IAsyncDisposable
        {
            private readonly Func<Task<bool>> renew;
            private readonly Func<bool> withinBudget;
            private readonly CancellationTokenSource cancellation = new CancellationTokenSource();
            private readonly Task heartbeat;
            private volatile bool lost;
            public Lease(Func<Task<bool>> renew, Func<bool> withinBudget = null)
            {
                this.renew = renew;
                this.withinBudget = withinBudget ?? (() => true);
                heartbeat = RunAsync();
            }
            private async Task RunAsync()
            {
                try
                {
                    while (true)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(30), cancellation.Token);
                        if (!await renew()) { lost = true; return; }
                    }
                }
                catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { }
                catch { lost = true; }
            }
            public async Task CheckAsync()
            {
                if (lost || !await renew()) throw new InvalidOperationException("升级处理租约已失效");
            }
            public async Task CheckWorkAsync()
            {
                if (!withinBudget()) throw new WorkBudgetExceededException();
                await CheckAsync();
                if (!withinBudget()) throw new WorkBudgetExceededException();
            }
            public async Task<bool> CanContinueWorkAsync()
            {
                if (!withinBudget() || lost) return false;
                await CheckAsync();
                return withinBudget();
            }
            public async ValueTask DisposeAsync()
            {
                cancellation.Cancel();
                await heartbeat;
                cancellation.Dispose();
            }
        }
    }
}
