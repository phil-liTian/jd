using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.ClientUser.Repository.AliPay
{
    public class AliPayCardRollbackStore : IAliPayCardRollbackStore
    {
        private readonly AliPayCardUpgradeTaskRepo tasks = RepositoryContainer.Resolve<AliPayCardUpgradeTaskRepo>();
        private readonly AliPayCardUpgradeDetailRepo details = RepositoryContainer.Resolve<AliPayCardUpgradeDetailRepo>();
        private readonly AliPayCRMConfigRepo configs = RepositoryContainer.Resolve<AliPayCRMConfigRepo>();
        private readonly MallCardSNSRepo cards = RepositoryContainer.Resolve<MallCardSNSRepo>();
        private static readonly UpdateDefinitionBuilder<AliPayCardUpgradeTask> TU = Builders<AliPayCardUpgradeTask>.Update;
        private static readonly UpdateDefinitionBuilder<AliPayCardUpgradeDetail> DU = Builders<AliPayCardUpgradeDetail>.Update;

        public static Expression<Func<AliPayCardUpgradeTask, bool>> LeaseFilter(AliPayCardUpgradeTask task, DateTime now)
            => t => t.ID == task.ID && t.TaskModelVersion == 2 && (t.Status == 40 || t.Status == 42)
                && t.DispatchLease == task.DispatchLease && t.LeaseVersion == task.LeaseVersion && t.LeaseExpiresAt > now;

        public static Expression<Func<AliPayCardUpgradeTask, bool>> CandidateFilter(DateTime now)
            => t => t.TaskModelVersion == 2 && t.Status == 40 && t.IsActive
                && (t.NextMaintenanceTime == null || t.NextMaintenanceTime <= now)
                && (t.DispatchLease == null || t.LeaseExpiresAt <= now);

        public async Task<List<AliPayCardUpgradeTask>> GetCandidatesAsync(DateTime now, int limit)
        {
            var running = await tasks.GetListAsync(CandidateFilter(now), null, t => t.NextMaintenanceTime,
                MallCoo.Framework.MongoDB.SortType.Ascending, limit, 0, readPreference: ReadPreference.Primary);
            if (running.Count < limit)
                running.AddRange(await tasks.GetListAsync(t => t.TaskModelVersion == 2 && t.Status == 42
                    && !t.IsActive && (t.NextMaintenanceTime == null || t.NextMaintenanceTime <= now)
                    && (t.DispatchLease == null || t.LeaseExpiresAt <= now), null, t => t.NextMaintenanceTime,
                    MallCoo.Framework.MongoDB.SortType.Ascending, limit - running.Count, 0, readPreference: ReadPreference.Primary));
            return running;
        }

        public Task<AliPayCardUpgradeTask> GetAsync(long id)
            => tasks.GetAsync(t => t.ID == id && t.TaskModelVersion == 2, readPreference: ReadPreference.Primary);

        public async Task<AliPayCardUpgradeTask> AcquireAsync(long id, string token, DateTime now)
        {
            var claimed = await tasks.FindOneAndUpdateAsync(t => t.ID == id && t.TaskModelVersion == 2
                    && (t.Status == 40 || t.Status == 42) && (t.DispatchLease == null || t.LeaseExpiresAt <= now),
                TU.Set(t => t.DispatchLease, token).Set(t => t.LeaseExpiresAt, now.AddMinutes(15))
                    .Inc(t => t.LeaseVersion, 1), writeConcern: WriteConcern.Acknowledged);
            return claimed == null ? null : await tasks.GetAsync(t => t.ID == id && t.DispatchLease == token,
                readPreference: ReadPreference.Primary);
        }

        public async Task<bool> RenewAsync(AliPayCardUpgradeTask task, DateTime now)
            => await tasks.FindOneAndUpdateAsync(LeaseFilter(task, now),
                TU.Set(t => t.LeaseExpiresAt, now.AddMinutes(15)), writeConcern: WriteConcern.Acknowledged) != null;

        public async Task ReleaseAsync(AliPayCardUpgradeTask task, DateTime now)
            => await tasks.UpdateOneAsync(t => t.ID == task.ID && t.DispatchLease == task.DispatchLease
                    && t.LeaseVersion == task.LeaseVersion,
                TU.Set(t => t.DispatchLease, (string)null).Set(t => t.LeaseExpiresAt, (DateTime?)null)
                    .Set(t => t.NextMaintenanceTime, task.Status == 42 ? now.AddMinutes(5) : now.AddSeconds(5)),
                writeConcern: WriteConcern.Acknowledged);

        public async Task<string> StartAsync(long taskId, long operatorId, string operatorName)
        {
            var task = await GetAsync(taskId);
            var config = task == null ? null : await configs.GetAsync(c => c.MallID == task.MallID,
                readPreference: ReadPreference.Primary);
            var error = AliPayCardRollbackRules.Validate(task, config);
            if (error != null) return error;
            var now = DateTime.Now;
            var token = Guid.NewGuid().ToString("N");
            var held = await tasks.FindOneAndUpdateAsync(t => t.ID == taskId && t.TaskModelVersion == 2
                    && t.Status == task.Status && t.CurrentStep != 5
                    && (t.DispatchLease == null || t.LeaseExpiresAt <= now),
                TU.Set(t => t.DispatchLease, token).Set(t => t.LeaseExpiresAt, now.AddMinutes(15))
                    .Inc(t => t.LeaseVersion, 1), writeConcern: WriteConcern.Acknowledged);
            if (held == null) return "任务仍在调度或补偿中，请稍后重试";
            task = await tasks.GetAsync(t => t.ID == taskId && t.DispatchLease == token, readPreference: ReadPreference.Primary);
            try
            {
                config = await configs.GetAsync(c => c.MallID == task.MallID, readPreference: ReadPreference.Primary);
                error = AliPayCardRollbackRules.Validate(task, config);
                if (error != null) return error;
                if (task.StatisticsBatch != null || task.RetryBatchID != null || (task.RetryBatch?.Count ?? 0) > 0)
                    return "升级统计或重推批次尚未归集，请稍后重试";
                var inflight = await details.GetCollection(ReadPreference.Primary).Find(
                    Builders<AliPayCardUpgradeDetail>.Filter.Where(d => d.TaskID == taskId
                        && (d.ProcessState == ProcessState.Processing || d.StatisticsPending
                            || d.PendingStatistics.Count > 0))).Limit(1).ToListAsync();
                if (inflight.Count > 0) return "仍有升级执行或统计回执，请等待维护归集后重试";
                var priorStatus = task.Status;
                var update = TU.Set(t => t.Status, 40).Set(t => t.IsActive, true)
                    .Set(t => t.CurrentStepName, "回滚卡模板")
                    .Set(t => t.RollbackLastError, (string)null).Set(t => t.UpdateTime, now)
                    .Set(t => t.NextMaintenanceTime, now);
                if (!task.RollbackStartTime.HasValue) update = update.Set(t => t.RollbackStartTime, now);
                if (priorStatus == 41) update = update.Inc(t => t.RollbackRetryGeneration, 1)
                    .Set(t => t.RollbackBoundaryCaptured, false).Set(t => t.RollbackCursor, 0L)
                    .Set(t => t.RollbackScanCompleted, false);
                var changed = await tasks.UpdateOneAsync(t => t.ID == task.ID && t.Status == priorStatus
                        && t.DispatchLease == token && t.LeaseVersion == task.LeaseVersion && t.LeaseExpiresAt > now,
                    update, writeConcern: WriteConcern.Acknowledged);
                if (changed.MatchedCount != 1) return "任务状态已变化，请刷新后重试";
                task = await GetAsync(taskId);
                if (!await SyncConfigAsync(task, 40, now)) return "回滚已登记，配置状态待同步，请重试或等待回滚周期";
                await RepositoryContainer.Resolve<AliPayCardUpgradeLogRepo>().InsertAsync(new AliPayCardUpgradeLog
                {
                    TaskID = task.ID, MallID = task.MallID, Level = 1, LogType = 4,
                    Message = priorStatus == 41 ? "重试升级回滚" : "登记升级回滚，按当前等级退回3.0模板",
                    OperatorID = operatorId, Operator = operatorName
                });
                return null;
            }
            finally { await ReleaseAsync(task, DateTime.Now); }
        }

        public async Task<bool> SyncConfigAsync(AliPayCardUpgradeTask task, int status, DateTime now)
        {
            if (!await RenewAsync(task, now)) return false;
            var config = await configs.GetAsync(c => c.MallID == task.MallID, readPreference: ReadPreference.Primary);
            if (config == null || config.UpgradeTaskID != task.ID || config.CardVersion != 30) return false;
            if (config.UpgradeStatus != 21 && config.UpgradeStatus != 22 && config.UpgradeStatus != 90
                && config.UpgradeStatus != 40 && config.UpgradeStatus != 41 && config.UpgradeStatus != 42) return false;
            var filter = Builders<AliPayCRMConfig>.Filter.Where(c => c.ID == config.ID && c.MallID == task.MallID
                    && c.UpgradeTaskID == task.ID && c.CardVersion == 30 && c.UpgradeStatus == config.UpgradeStatus)
                & AliPayCardUpgradeStore.ConfigFenceFilter(task.ID, task.LeaseVersion);
            var result = await configs.UpdateOneAsync(filter, Builders<AliPayCRMConfig>.Update
                .Set(c => c.UpgradeStatus, status).Set(c => c.UpgradeLeaseVersion, task.LeaseVersion)
                .Set(c => c.UpdateTime, now), writeConcern: WriteConcern.Acknowledged);
            return result.MatchedCount == 1;
        }

        public async Task<bool> CaptureBoundaryAsync(AliPayCardUpgradeTask task, DateTime now)
        {
            var upper = await new AliPayCardUpgradeSourceRepo().GetUpperAsync(task.MallID);
            return await ChangeAsync(task, now, TU.Set(t => t.RollbackUpperID, upper)
                .Set(t => t.RollbackBoundaryCaptured, true));
        }

        public Task<List<MallCardSNS>> GetPageAsync(AliPayCardUpgradeTask task, int limit)
            => cards.GetCollection(ReadPreference.Primary).Find(AliPayCardUpgradeSourceRepo.PageFilter(
                task.MallID, task.RollbackCursor, task.RollbackUpperID)).Sort(Builders<MallCardSNS>.Sort.Ascending(c => c.ID))
                .Limit(limit).ToListAsync();

        public async Task<bool> ReservePageAsync(AliPayCardUpgradeTask task, List<MallCardSNS> page, DateTime now)
        {
            if (page == null || page.Count == 0 || page.Count > 500 || page.Any(c => c.MallID != task.MallID
                || c.ID <= task.RollbackCursor || c.ID > task.RollbackUpperID || c.SNSType != SNSType.AliPay
                || c.Status != Status.Normal) || page.Select(c => c.ID).Distinct().Count() != page.Count
                || !page.Select(c => c.ID).SequenceEqual(page.Select(c => c.ID).OrderBy(c => c))) return false;
            var result = await tasks.UpdateOneAsync(ReservePageFilter(task, now),
                TU.Set(t => t.RollbackCursor, task.RollbackCursor).Set(t => t.RollbackSourceBatch, page),
                writeConcern: WriteConcern.Acknowledged);
            return result.MatchedCount == 1;
        }

        public async Task<bool> PrepareDetailAsync(AliPayCardUpgradeTask task, MallCardSNS card, DateTime now)
        {
            if (!await RenewAsync(task, now) || task.RollbackSourceBatch?.Any(c => c.ID == card.ID
                && c.MallID == card.MallID && c.UserID == card.UserID && c.RefID == card.RefID) != true) return false;
            var detail = await details.GetAsync(d => d.TaskID == task.ID && d.MallCardSNSID == card.ID,
                readPreference: ReadPreference.Primary);
            if (!AliPayCardRollbackRules.NeedsRollback(task, card, detail)) return true;
            if (detail == null)
            {
                detail = new AliPayCardUpgradeDetail { TaskID = task.ID, MallID = card.MallID,
                    MallCardSNSID = card.ID, UserID = card.UserID, RefID = card.RefID, OpenID = card.OpenID,
                    TargetTemplateID = task.TargetTemplateID, IsRollbackOnly = true, ReceiptSequence = 1,
                    ProcessState = ProcessState.Success, Outcome = "RollbackOnly", RollbackState = 1,
                    RollbackRequired = true, CreateTime = now, UpdateTime = now };
                try { await details.InsertAsync(detail); }
                catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey) { }
            }
            else if (detail.RollbackState == 0 || ((detail.RollbackState == 2 || detail.RollbackState == 3)
                && card.AliPayAppliedTemplateID == task.TargetTemplateID))
            {
                if (detail.UserID != card.UserID || detail.RefID != card.RefID) return false;
                var result = await details.UpdateOneAsync(PrepareDetailFilter(detail),
                    DU.Set(d => d.RollbackState, 1).Set(d => d.RollbackRequired, true)
                        .Set(d => d.RollbackAttemptCount, 0).Set(d => d.RollbackRetryGeneration, task.RollbackRetryGeneration)
                        .Set(d => d.RollbackRetryTime, (DateTime?)null), writeConcern: WriteConcern.Acknowledged);
                if (result.MatchedCount != 1) return false;
            }
            return true;
        }

        public async Task<bool> SaveCursorAsync(AliPayCardUpgradeTask task, long cursor, bool completed, DateTime now)
        {
            var batch = task.RollbackSourceBatch ?? new List<MallCardSNS>();
            if (cursor < task.RollbackCursor || cursor > task.RollbackUpperID
                || (cursor > task.RollbackCursor && !batch.Any(c => c.ID == cursor))
                || (completed && batch.Count != 0)) return false;
            return await ChangeAsync(task, now, TU.Set(t => t.RollbackCursor, cursor)
                .Set(t => t.RollbackScanCompleted, completed)
                .Set(t => t.RollbackSourceBatch, batch.Where(c => c.ID > cursor).ToList()));
        }

        public Task<List<AliPayCardUpgradeDetail>> GetPendingAsync(AliPayCardUpgradeTask task, DateTime now, int limit)
            => details.GetListAsync(d => d.TaskID == task.ID && (d.RollbackState == 1
                    || (d.RollbackState == 4 && d.RollbackRetryGeneration < task.RollbackRetryGeneration))
                && (d.RollbackRetryTime == null || d.RollbackRetryTime <= now), null, d => d.ID,
                MallCoo.Framework.MongoDB.SortType.Ascending, limit, 0, readPreference: ReadPreference.Primary);

        public async Task<AliPayCardUpgradeDetail> ClaimDetailAsync(AliPayCardUpgradeTask task,
            AliPayCardUpgradeDetail detail, DateTime now)
        {
            if (!await RenewAsync(task, now)) return null;
            var update = DU.Set(d => d.RollbackState, 1).Set(d => d.RollbackRequired, true)
                .Set(d => d.RollbackLeaseVersion, task.LeaseVersion).Set(d => d.RollbackRetryGeneration, task.RollbackRetryGeneration);
            if (detail.RollbackRetryGeneration < task.RollbackRetryGeneration) update = update.Set(d => d.RollbackAttemptCount, 0);
            var result = await details.UpdateOneAsync(ClaimDetailFilter(task, detail),
                update, writeConcern: WriteConcern.Acknowledged);
            return result.MatchedCount == 1 ? await details.GetAsync(detail.ID, readPreference: ReadPreference.Primary) : null;
        }

        public async Task<bool> SaveResultAsync(AliPayCardUpgradeTask task, AliPayCardUpgradeDetail detail,
            int state, string error, string templateId, DateTime now, bool attempted = true)
        {
            if (!await RenewAsync(task, now)) return false;
            var result = await details.UpdateOneAsync(SaveResultFilter(task, detail),
                ResultUpdate(state, error, templateId, now, attempted), writeConcern: WriteConcern.Acknowledged);
            return result.MatchedCount == 1;
        }

        public static FilterDefinition<AliPayCardUpgradeTask> ReservePageFilter(AliPayCardUpgradeTask task, DateTime now)
        {
            var f = Builders<AliPayCardUpgradeTask>.Filter;
            var cursor = f.Eq(t => t.RollbackCursor, task.RollbackCursor);
            if (task.RollbackCursor == 0) cursor |= f.Exists(t => t.RollbackCursor, false);
            return f.Where(LeaseFilter(task, now)) & cursor
                & (f.Eq(t => t.RollbackSourceBatch, null) | f.Size(t => t.RollbackSourceBatch, 0));
        }

        public static FilterDefinition<AliPayCardUpgradeDetail> PrepareDetailFilter(AliPayCardUpgradeDetail detail)
            => Builders<AliPayCardUpgradeDetail>.Filter.Where(d => d.ID == detail.ID && d.TaskID == detail.TaskID)
                & DetailStateFilter(detail.RollbackState);

        public static FilterDefinition<AliPayCardUpgradeDetail> ClaimDetailFilter(AliPayCardUpgradeTask task,
            AliPayCardUpgradeDetail detail)
        {
            var f = Builders<AliPayCardUpgradeDetail>.Filter;
            return f.Where(d => d.ID == detail.ID && d.TaskID == task.ID) & DetailStateFilter(detail.RollbackState)
                & (f.Lte(d => d.RollbackLeaseVersion, task.LeaseVersion) | f.Exists(d => d.RollbackLeaseVersion, false));
        }

        public static FilterDefinition<AliPayCardUpgradeDetail> SaveResultFilter(AliPayCardUpgradeTask task,
            AliPayCardUpgradeDetail detail)
        {
            var f = Builders<AliPayCardUpgradeDetail>.Filter;
            var attempts = f.Eq(d => d.RollbackAttemptCount, detail.RollbackAttemptCount);
            if (detail.RollbackAttemptCount == 0) attempts |= f.Exists(d => d.RollbackAttemptCount, false);
            return f.Where(d => d.ID == detail.ID && d.TaskID == task.ID
                && d.RollbackState == 1 && d.RollbackLeaseVersion == task.LeaseVersion) & attempts;
        }

        private static FilterDefinition<AliPayCardUpgradeDetail> DetailStateFilter(int state)
        {
            var f = Builders<AliPayCardUpgradeDetail>.Filter;
            var filter = f.Eq(d => d.RollbackState, state);
            return state == 0 ? filter | f.Exists(d => d.RollbackState, false) : filter;
        }

        public static UpdateDefinition<AliPayCardUpgradeDetail> ResultUpdate(int state, string error,
            string templateId, DateTime now, bool attempted)
        {
            var update = DU.Set(d => d.RollbackState, state).Set(d => d.RollbackLastError, error)
                    .Set(d => d.RollbackTargetTemplateID, templateId).Set(d => d.RollbackTime, now)
                    .Set(d => d.RollbackRetryTime, state == 1 ? now.AddMinutes(1) : (DateTime?)null);
            return attempted ? update.Inc(d => d.RollbackAttemptCount, 1) : update;
        }

        public async Task<AliPayCardRollbackStatistics> GetStatisticsAsync(long taskId)
        {
            var collection = details.GetCollection(ReadPreference.Primary);
            var options = new CountOptions { MaxTime = TimeSpan.FromSeconds(5) };
            var f = Builders<AliPayCardUpgradeDetail>.Filter;
            var basis = f.Eq(d => d.TaskID, taskId);
            return new AliPayCardRollbackStatistics
            {
                Total = await collection.CountDocumentsAsync(basis & f.Gt(d => d.RollbackState, 0), options),
                Success = await collection.CountDocumentsAsync(basis & f.Eq(d => d.RollbackState, 2), options),
                Skipped = await collection.CountDocumentsAsync(basis & f.Eq(d => d.RollbackState, 3), options),
                Failed = await collection.CountDocumentsAsync(basis & f.Eq(d => d.RollbackState, 4), options)
            };
        }

        public Task<bool> SaveStatisticsAsync(AliPayCardUpgradeTask task, AliPayCardRollbackStatistics stats, DateTime now)
            => ChangeAsync(task, now, TU.Set(t => t.RollbackTotalCount, stats.Total)
                .Set(t => t.RollbackSuccessCount, stats.Success).Set(t => t.RollbackSkippedCount, stats.Skipped)
                .Set(t => t.RollbackFailCount, stats.Failed).Set(t => t.UpdateTime, now));

        public async Task<bool> ReconcileAsync(AliPayCardUpgradeTask task, DateTime now)
        {
            var residual = await cards.GetCollection(ReadPreference.Primary).Find(ResidualFilter(task.MallID, task.ID, task.TargetTemplateID))
                .Sort(Builders<MallCardSNS>.Sort.Descending(c => c.ID)).Limit(1).ToListAsync();
            if (residual.Count == 0) return true;
            var skipped = await details.GetAsync(d => d.TaskID == task.ID && d.MallCardSNSID == residual[0].ID
                && d.UserID == residual[0].UserID && d.RefID == residual[0].RefID && d.RollbackState == 3,
                readPreference: ReadPreference.Primary);
            if (skipped != null)
            {
                await FinishAsync(task, 41, "已跳过的失效会员卡仍有3.1模板或迁移标记，请确认清理结果后重试回滚", now);
                return false;
            }
            await ChangeAsync(task, now, TU.Set(t => t.RollbackUpperID, Math.Max(task.RollbackUpperID, residual[0].ID))
                .Set(t => t.RollbackCursor, 0L).Set(t => t.RollbackScanCompleted, false));
            return false;
        }

        public static FilterDefinition<MallCardSNS> ResidualFilter(long mallId, long taskId, string templateId)
            => AliPayCardUpgradeSourceRepo.BaseFilter(mallId) & Builders<MallCardSNS>.Filter.Where(c =>
                c.AliPayAppliedTemplateID == templateId
                || ((c.AliPayMigrationTaskID == taskId || c.AliPayMigrationTaskID == 0)
                    && c.AliPayRequiredTemplateID == templateId));

        public async Task<bool> ReactivateAsync(AliPayCardUpgradeTask task, DateTime now)
        {
            if (task.Status != 42) return false;
            var config = await configs.GetAsync(c => c.MallID == task.MallID, readPreference: ReadPreference.Primary);
            if (config == null || config.CardVersion != 30 || config.UpgradeTaskID != task.ID || config.UpgradeStatus != 42)
                return false;
            var residual = await cards.GetCollection(ReadPreference.Primary).Find(ResidualFilter(task.MallID, task.ID, task.TargetTemplateID))
                .Sort(Builders<MallCardSNS>.Sort.Descending(c => c.ID)).Limit(1).ToListAsync();
            if (residual.Count == 0) return false;
            return await ChangeAsync(task, now, TU.Set(t => t.Status, 40).Set(t => t.IsActive, true)
                .Set(t => t.CurrentStepName, "回滚晚到卡关系")
                .Set(t => t.RollbackUpperID, Math.Max(task.RollbackUpperID, residual[0].ID))
                .Set(t => t.RollbackBoundaryCaptured, true).Set(t => t.RollbackCursor, 0L)
                .Set(t => t.RollbackScanCompleted, false).Set(t => t.RollbackEndTime, (DateTime?)null)
                .Set(t => t.RollbackLastError, "发现晚到卡关系，继续回滚"));
        }

        public async Task<bool> FinishAsync(AliPayCardUpgradeTask task, int status, string error, DateTime now)
        {
            if (status != 41 && status != 42) return false;
            if (!await SyncConfigAsync(task, status, now)) return false;
            var update = TU.Set(t => t.Status, status).Set(t => t.IsActive, status == 41)
                .Set(t => t.CurrentStepName, status == 42 ? "回滚完成" : "回滚失败")
                .Set(t => t.RollbackLastError, error).Set(t => t.UpdateTime, now);
            if (status == 42) update = update.Set(t => t.RollbackEndTime, now);
            return await ChangeAsync(task, now, update);
        }

        public Task<bool> SaveErrorAsync(AliPayCardUpgradeTask task, string error, DateTime now)
            => ChangeAsync(task, now, TU.Set(t => t.RollbackLastError, error).Set(t => t.UpdateTime, now));

        private async Task<bool> ChangeAsync(AliPayCardUpgradeTask task, DateTime now, UpdateDefinition<AliPayCardUpgradeTask> update)
            => await tasks.FindOneAndUpdateAsync(LeaseFilter(task, now), update, writeConcern: WriteConcern.Acknowledged) != null;
    }
}
