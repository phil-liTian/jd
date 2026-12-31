using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Repository.AliPay;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgentOnline;
using NLog;

namespace Mc.ClientUser.Service.TaskService
{
    public class AliPayCardRollbackTspService
    {
        private readonly IAliPayCardRollbackStore store;
        private readonly IAliPayCardRollbackExecutor executor;
        private readonly Func<DateTime> clock;
        private static readonly Logger Log = LogManager.GetCurrentClassLogger();

        public AliPayCardRollbackTspService() : this(new AliPayCardRollbackStore(), new AliPayCardRollbackExecutor()) { }

        public AliPayCardRollbackTspService(IAliPayCardRollbackStore store, IAliPayCardRollbackExecutor executor,
            Func<DateTime> clock = null)
        {
            this.store = store;
            this.executor = executor;
            this.clock = clock ?? (() => DateTime.Now);
        }

        public async Task<ResponseModel> RollbackAsync(int limit = 100)
        {
            if (limit < 1 || limit > 500) return new ResponseModel { Code = -1, Message = "limit必须为1至500" };
            var remaining = limit;
            var processed = 0;
            var errors = 0;
            var deadline = clock().AddSeconds(45);
            var candidates = await store.GetCandidatesAsync(clock(), Math.Min(limit, 20));
            foreach (var candidate in candidates ?? new List<AliPayCardUpgradeTask>())
            {
                if (remaining <= 0 || clock() >= deadline) break;
                var task = await store.AcquireAsync(candidate.ID, Guid.NewGuid().ToString("N"), clock());
                if (task == null) continue;
                await using var lease = new RollbackLease(() => store.RenewAsync(task, clock()));
                try
                {
                    async Task CheckAsync()
                    {
                        if (clock() >= deadline) throw new RollbackBudgetException();
                        await lease.CheckAsync();
                    }
                    await CheckAsync();
                    if (task.Status == 42)
                    {
                        remaining--;
                        if (!await store.ReactivateAsync(task, clock())) continue;
                        task = await store.GetAsync(task.ID);
                    }
                    if (!await store.SyncConfigAsync(task, 40, clock())) continue;
                    if (!task.RollbackBoundaryCaptured)
                    {
                        if (!await store.CaptureBoundaryAsync(task, clock())) continue;
                        task = await store.GetAsync(task.ID);
                    }
                    if (task == null) continue;
                    var pending = await store.GetPendingAsync(task, clock(), remaining);
                    foreach (var item in pending ?? new List<AliPayCardUpgradeDetail>())
                    {
                        await CheckAsync();
                        var detail = await store.ClaimDetailAsync(task, item, clock());
                        if (detail == null) continue;
                        remaining--;
                        var result = await executor.ExecuteAsync(task, detail, CheckAsync);
                        await lease.CheckAsync();
                        var skipped = result is AliPayCardUpdateResult { IsSkipped: true } || result?.Message == "Skipped";
                        var state = result?.Code == 1 ? (skipped ? 3 : 2)
                            : result?.Code == 2 || detail.RollbackAttemptCount < 2 ? 1 : 4;
                        string error = null;
                        if (result == null) error = "回滚无响应";
                        else if (result.Code != 1) error = string.IsNullOrWhiteSpace(result.Message)
                            ? (result.Code == 2 ? "回滚已延后" : "支付宝回滚改卡失败") : result.Message;
                        else if (skipped) error = result.Message;
                        if (!await store.SaveResultAsync(task, detail, state, error,
                            detail.RollbackTargetTemplateID, clock(), result?.Code != 2))
                            throw new InvalidOperationException("回滚结果未可靠保存");
                        processed++;
                    }
                    await CheckAsync();
                    if (remaining > 0 && !task.RollbackScanCompleted)
                    {
                        var page = task.RollbackSourceBatch;
                        if (page == null || page.Count == 0)
                        {
                            page = await store.GetPageAsync(task, remaining);
                            await CheckAsync();
                            if (page != null && page.Count > 0)
                            {
                                if (!await store.ReservePageAsync(task, page, clock()))
                                    throw new InvalidOperationException("回滚扫描页未可靠预留，请检查任务游标、预留字段或租约状态");
                                task = await store.GetAsync(task.ID);
                            }
                        }
                        var cursor = task.RollbackCursor;
                        foreach (var card in page ?? new List<Mc.ClientUser.Entity.MallCardSNS>())
                        {
                            if (remaining <= 0) break;
                            await CheckAsync();
                            if (!await store.PrepareDetailAsync(task, card, clock()))
                                throw new InvalidOperationException("回滚明细未可靠保存");
                            cursor = card.ID;
                            remaining--;
                        }
                        await CheckAsync();
                        if (!await store.SaveCursorAsync(task, cursor, page == null || page.Count == 0, clock()))
                            throw new InvalidOperationException("回滚扫描游标未可靠保存");
                        task = await store.GetAsync(task.ID);
                    }
                    await CheckAsync();
                    var stats = await store.GetStatisticsAsync(task.ID);
                    if (!await store.SaveStatisticsAsync(task, stats, clock())) continue;
                    if (!task.RollbackScanCompleted || (task.RollbackSourceBatch?.Count ?? 0) > 0 || stats.Pending != 0) continue;
                    if ((await store.GetPendingAsync(task, clock(), 1)).Count != 0) continue;
                    await CheckAsync();
                    if (stats.Failed > 0)
                    {
                        await store.FinishAsync(task, 41, "存在回滚失败卡，请查看明细后重试回滚", clock());
                        continue;
                    }
                    if (!await store.ReconcileAsync(task, clock())) continue;
                    await CheckAsync();
                    if (!await store.FinishAsync(task, 42, null, clock()))
                        throw new InvalidOperationException("回滚完成状态未可靠保存");
                }
                catch (RollbackBudgetException) { }
                catch (Exception ex)
                {
                    errors++;
                    Log.Error(ex, $"支付宝回滚周期失败 TaskID={task.ID}");
                    try { await store.SaveErrorAsync(task, ex.Message, clock()); }
                    catch (Exception saveError) { Log.Error(saveError, $"支付宝回滚错误未保存 TaskID={task.ID}"); }
                }
                finally { await store.ReleaseAsync(task, clock()); }
            }
            return new ResponseModel { Code = errors == 0 ? 1 : -1,
                Message = $"回滚处理{processed}张，扫描与处理共使用{limit - remaining}个额度，周期错误{errors}个" };
        }

        private sealed class RollbackBudgetException : Exception { }

        private sealed class RollbackLease : IAsyncDisposable
        {
            private readonly Func<Task<bool>> renew;
            private readonly CancellationTokenSource stop = new CancellationTokenSource();
            private readonly Task heartbeat;
            private volatile bool lost;

            public RollbackLease(Func<Task<bool>> renew)
            {
                this.renew = renew;
                heartbeat = HeartbeatAsync();
            }

            private async Task HeartbeatAsync()
            {
                try
                {
                    while (!stop.IsCancellationRequested)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(30), stop.Token);
                        if (!await renew()) { lost = true; break; }
                    }
                }
                catch (OperationCanceledException) when (stop.IsCancellationRequested) { }
                catch { lost = true; }
            }

            public async Task CheckAsync()
            {
                if (lost || !await renew()) throw new InvalidOperationException("回滚父租约已失效");
            }

            public async ValueTask DisposeAsync()
            {
                stop.Cancel();
                await heartbeat;
                stop.Dispose();
            }
        }
    }
}
