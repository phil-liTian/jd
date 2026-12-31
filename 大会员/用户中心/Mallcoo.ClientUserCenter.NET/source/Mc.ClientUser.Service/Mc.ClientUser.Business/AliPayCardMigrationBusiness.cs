using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Repository.AliPay;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business
{
    public interface IAliPayCompensationOperations
    {
        Task<AliPayCardMigrationBusiness.CompensationRoundState> GetRoundStateAsync(long mallId, long taskId,
            string targetTemplateId);
        Task<MallCardSNS> GetCardAsync(long mallId, long userId, long snsId, string refId);
        Task<AliPayCardUpgradeDetail> GetUpgradeDetailAsync(long mallId, long userId, long snsId,
            string refId, string targetTemplateId, long taskId);
        Task ClearCanceledAsync(MallCardSNS card, long taskId, string targetTemplateId);
        Task<ResponseModel> MigrateAsync(long mallId, long userId, long snsId, string refId,
            string targetTemplateId, long taskId, Func<Task> beforeRemote);
        Task<bool> AcquireParentAsync(long mallId, long taskId, string targetTemplateId, string token);
        Task<bool> RenewParentAsync(long mallId, long taskId, string targetTemplateId, string token);
        Task ReleaseParentAsync(long taskId, string token);
    }

    internal sealed class AliPayCompensationOperations : IAliPayCompensationOperations
    {
        public async Task<bool> AcquireParentAsync(long mallId, long taskId, string targetTemplateId, string token)
        {
            var now = DateTime.Now;
            var tasks = RepositoryContainer.Resolve<AliPayCardUpgradeTaskRepo>();
            var acquired = await tasks.FindOneAndUpdateAsync(t => t.ID == taskId && t.MallID == mallId
                && t.TaskModelVersion == 2 && t.TargetTemplateID == targetTemplateId
                && (t.Status == 20 || t.Status == 30)
                && (t.DispatchLease == null || t.LeaseExpiresAt <= now),
                AliPayCardUpgradeTaskRepo.Update.Set(t => t.DispatchLease, token)
                    .Set(t => t.LeaseExpiresAt, now.AddMinutes(15))
                    .Inc(t => t.LeaseVersion, 1));
            return acquired != null;
        }

        public async Task<bool> RenewParentAsync(long mallId, long taskId, string targetTemplateId, string token)
        {
            var now = DateTime.Now;
            var updated = await RepositoryContainer.Resolve<AliPayCardUpgradeTaskRepo>().UpdateOneAsync(
                t => t.ID == taskId && t.MallID == mallId && t.TaskModelVersion == 2
                    && t.TargetTemplateID == targetTemplateId && (t.Status == 20 || t.Status == 30)
                    && t.DispatchLease == token && t.LeaseExpiresAt > now,
                AliPayCardUpgradeTaskRepo.Update.Set(t => t.LeaseExpiresAt, now.AddMinutes(15)));
            return updated.MatchedCount == 1;
        }

        public async Task ReleaseParentAsync(long taskId, string token)
            => await RepositoryContainer.Resolve<AliPayCardUpgradeTaskRepo>().UpdateOneAsync(
                t => t.ID == taskId && t.DispatchLease == token,
                AliPayCardUpgradeTaskRepo.Update.Set(t => t.DispatchLease, (string)null)
                    .Set(t => t.LeaseExpiresAt, (DateTime?)null));

        public Task<AliPayCardMigrationBusiness.CompensationRoundState> GetRoundStateAsync(long mallId,
            long taskId, string targetTemplateId)
            => AliPayCardMigrationBusiness.LoadCompensationRoundAsync(mallId, taskId, targetTemplateId);

        public Task<MallCardSNS> GetCardAsync(long mallId, long userId, long snsId, string refId)
            => RepositoryContainer.Resolve<MallCardSNSRepo>().GetAliPayIdentityAsync(mallId, userId, snsId, refId);

        public Task<AliPayCardUpgradeDetail> GetUpgradeDetailAsync(long mallId, long userId, long snsId,
            string refId, string targetTemplateId, long taskId)
            => RepositoryContainer.Resolve<AliPayCardUpgradeDetailRepo>().GetAsync(
                d => d.TaskID == taskId && d.MallID == mallId && d.UserID == userId
                    && d.MallCardSNSID == snsId && d.RefID == refId
                    && d.TargetTemplateID == targetTemplateId && d.IsRollbackOnly != true,
                readPreference: ReadPreference.Primary);

        public async Task ClearCanceledAsync(MallCardSNS card, long taskId, string targetTemplateId)
        {
            var cards = RepositoryContainer.Resolve<MallCardSNSRepo>();
            if (card.AliPayAppliedTemplateID == targetTemplateId)
                await cards.ClearAliPayPendingAsync(card.MallID, card.UserID, card.ID, card.RefID,
                    taskId, targetTemplateId);
            else
                await cards.CancelAliPayPendingAsync(card.MallID, card.UserID, card.ID, card.RefID,
                    taskId, targetTemplateId, DateTime.Now);
        }

        public Task<ResponseModel> MigrateAsync(long mallId, long userId, long snsId, string refId,
            string targetTemplateId, long taskId, Func<Task> beforeRemote)
            => AliPayCardMigrationBusiness.ExecuteBoundCompensationAsync(mallId, userId, snsId,
                refId, targetTemplateId, beforeRemote, taskId);
    }

    public static class AliPayCardMigrationBusiness
    {
        private static MallCardSNSRepo Cards => RepositoryContainer.Resolve<MallCardSNSRepo>();
        private static MemberCardConfigSNSRepo Templates => RepositoryContainer.Resolve<MemberCardConfigSNSRepo>();

        public static async Task<ResponseModel> ExecuteAsync(long mallId, long userId, long snsId,
            string refId, string targetTemplateId, Func<Task> beforeRemote, long taskId = 0)
            => await ExecuteCoreAsync(mallId, userId, snsId, refId, targetTemplateId, beforeRemote, 0, taskId);

        private static async Task<ResponseModel> ExecuteCoreAsync(long mallId, long userId, long snsId,
            string refId, string targetTemplateId, Func<Task> beforeRemote, long expectedTaskId, long taskId)
        {
            if (mallId <= 0 || userId <= 0 || snsId <= 0 || string.IsNullOrWhiteSpace(refId)
                || string.IsNullOrWhiteSpace(targetTemplateId)) return Failed("卡身份或目标模板无效");
            var card = await Cards.GetAsync(t => t.ID == snsId, readPreference: ReadPreference.Primary);
            if (card == null || card.Status != Status.Normal) return new ResponseModel { Message = "Skipped" };
            if (card.MallID != mallId || card.UserID != userId || card.SNSType != SNSType.AliPay || card.RefID != refId)
                return Failed("卡关系身份不匹配");
            if (expectedTaskId > 0 && card.AliPayMigrationTaskID != expectedTaskId)
                return new ResponseModel { Message = "Skipped" };
            if (taskId > 0 && card.AliPayMigrationTaskID != 0 && card.AliPayMigrationTaskID != taskId)
                return Failed("卡关系升级轮次不匹配");
            if (!string.IsNullOrWhiteSpace(card.AliPayRequiredTemplateID)
                && card.AliPayRequiredTemplateID != targetTemplateId) return Failed("卡关系期望模板不匹配");
            if (card.AliPayAppliedTemplateID == targetTemplateId)
            {
                if (card.AliPayMigrationPending && card.AliPayRequiredTemplateID == targetTemplateId)
                    await Cards.ClearAliPayPendingAsync(mallId, userId, snsId, refId,
                        card.AliPayMigrationTaskID, targetTemplateId);
                return new ResponseModel();
            }
            var config = await Templates.GetAliPayTemplateByRefAsync(mallId, targetTemplateId);
            if (config == null || config.CardVersion != 31 || config.MemberCardConfigID != 0)
                return Failed("目标项目模板缺失");
            return await AliPayCardUpdateCoordinator.UpdateAsync(card, targetTemplateId, 0, beforeRemote,
                true, taskId > 0 ? taskId : card.AliPayMigrationTaskID);
        }

        internal static Task<ResponseModel> ExecuteBoundCompensationAsync(long mallId, long userId, long snsId,
            string refId, string targetTemplateId, Func<Task> beforeRemote, long taskId)
            => ExecuteCoreAsync(mallId, userId, snsId, refId, targetTemplateId, beforeRemote, taskId, taskId);

        public enum CompensationRoundState { Active, Obsolete, Deferred, Canceled }

        public static CompensationRoundState CheckCompensationRound(long mallId, long taskId, string targetTemplateId,
            AliPayCRMConfig config, AliPayCardUpgradeTask round)
        {
            if (taskId <= 0 || string.IsNullOrWhiteSpace(targetTemplateId)
                || round == null || round.MallID != mallId || round.ID != taskId
                || round.TaskModelVersion != 2 || round.TargetTemplateID != targetTemplateId)
                return CompensationRoundState.Obsolete;
            if (round.Status == 90) return CompensationRoundState.Canceled;
            if (config == null || config.MallID != mallId || config.UpgradeTaskID != taskId)
                return CompensationRoundState.Obsolete;
            if (config.UpgradeStatus == 90) return CompensationRoundState.Canceled;
            if (round.Status == 21 || round.Status == 22 || config.UpgradeStatus == 21 || config.UpgradeStatus == 22)
                return CompensationRoundState.Deferred;
            if (round.Status == 20 && config.UpgradeStatus == 20 && config.CardVersion == 30
                || round.Status == 30 && config.UpgradeStatus == 30 && config.CardVersion == 31)
                return CompensationRoundState.Active;
            return CompensationRoundState.Deferred;
        }

        internal static async Task<CompensationRoundState> LoadCompensationRoundAsync(long mallId, long taskId,
            string targetTemplateId)
        {
            var config = await RepositoryContainer.Resolve<AliPayCRMConfigRepo>().GetAsync(
                t => t.MallID == mallId, readPreference: ReadPreference.Primary);
            var round = await RepositoryContainer.Resolve<AliPayCardUpgradeTaskRepo>().GetAsync(
                t => t.ID == taskId && t.MallID == mallId, readPreference: ReadPreference.Primary);
            return CheckCompensationRound(mallId, taskId, targetTemplateId, config, round);
        }

        public static Task<ResponseModel> ExecuteCompensationAsync(long mallId, long userId, long snsId,
            string refId, string targetTemplateId, long taskId)
            => ExecuteCompensationAsync(mallId, userId, snsId, refId, targetTemplateId, taskId,
                new AliPayCompensationOperations());

        public static async Task<ResponseModel> ExecuteCompensationAsync(long mallId, long userId, long snsId,
            string refId, string targetTemplateId, long taskId, IAliPayCompensationOperations operations)
        {
            var state = await operations.GetRoundStateAsync(mallId, taskId, targetTemplateId);
            if (state == CompensationRoundState.Obsolete) return new ResponseModel { Message = "Skipped" };
            if (state == CompensationRoundState.Deferred)
                return new ResponseModel { Code = 2, Message = "升级轮次暂停或待恢复" };
            if (state == CompensationRoundState.Canceled)
            {
                var existing = await operations.GetCardAsync(mallId, userId, snsId, refId);
                if (existing?.AliPayMigrationTaskID == taskId && existing.AliPayMigrationPending
                    && existing.AliPayRequiredTemplateID == targetTemplateId)
                    await operations.ClearCanceledAsync(existing, taskId, targetTemplateId);
                return new ResponseModel { Message = "Skipped" };
            }
            var card = await operations.GetCardAsync(mallId, userId, snsId, refId);
            if (card == null) return new ResponseModel { Message = "Skipped" };
            if (card.AliPayMigrationTaskID != taskId || card.AliPayRequiredTemplateID != targetTemplateId)
                return new ResponseModel { Message = "Skipped" };
            if (!card.AliPayMigrationPending)
                return new ResponseModel { Message = "Skipped" };
            var detail = await operations.GetUpgradeDetailAsync(mallId, userId, snsId, refId, targetTemplateId, taskId);
            if (BlocksAutomaticCompensation(detail))
                return detail.ProcessState == ProcessState.Processing
                    ? new ResponseModel { Code = 2, Message = "升级明细正在执行" }
                    : new ResponseModel { Message = "升级明细已失败或人工跳过，等待人工处理" };
            var token = Guid.NewGuid().ToString("N");
            if (!await operations.AcquireParentAsync(mallId, taskId, targetTemplateId, token))
                return new ResponseModel { Code = 2, Message = "升级轮次忙" };
            using var stop = new CancellationTokenSource();
            var renewal = RenewParentAsync(operations, mallId, taskId, targetTemplateId, token, stop.Token);
            try
            {
                if (await operations.GetRoundStateAsync(mallId, taskId, targetTemplateId) != CompensationRoundState.Active
                    || !await operations.RenewParentAsync(mallId, taskId, targetTemplateId, token))
                    return new ResponseModel { Code = 2, Message = "升级轮次已暂停或租约失效" };
                return await operations.MigrateAsync(mallId, userId, snsId, refId, targetTemplateId, taskId, async () =>
                {
                    var current = await operations.GetRoundStateAsync(mallId, taskId, targetTemplateId);
                    if (current != CompensationRoundState.Active
                        || !await operations.RenewParentAsync(mallId, taskId, targetTemplateId, token))
                        throw new AliPayCardUpdateDeferredException("升级轮次已暂停、取消或租约失效");
                    var exact = await operations.GetCardAsync(mallId, userId, snsId, refId);
                    if (exact == null || exact.AliPayMigrationTaskID != taskId
                        || exact.AliPayRequiredTemplateID != targetTemplateId || !exact.AliPayMigrationPending)
                        throw new AliPayCardUpdateDeferredException("卡关系升级目标已改变");
                    if (BlocksAutomaticCompensation(await operations.GetUpgradeDetailAsync(mallId, userId,
                        snsId, refId, targetTemplateId, taskId)))
                        throw new AliPayCardUpdateDeferredException("升级明细已失败、人工跳过或正在执行");
                });
            }
            finally
            {
                stop.Cancel();
                try { await renewal; }
                finally { await operations.ReleaseParentAsync(taskId, token); }
            }
        }

        private static async Task RenewParentAsync(IAliPayCompensationOperations operations,
            long mallId, long taskId, string targetTemplateId, string token, CancellationToken stop)
        {
            try
            {
                while (!stop.IsCancellationRequested)
                {
                    await Task.Delay(TimeSpan.FromSeconds(30), stop);
                    if (!await operations.RenewParentAsync(mallId, taskId, targetTemplateId, token)) break;
                }
            }
            catch (OperationCanceledException) when (stop.IsCancellationRequested) { }
        }

        public static Task<ResponseModel> UpdateRoutineAsync(long mallId, long userId, long snsId, string refId, double bonus)
            => AliPayCardUpdateCoordinator.UpdateRoutineAsync(mallId, userId, snsId, refId, bonus);

        private static ResponseModel Failed(string message) => new ResponseModel { Code = -1, Message = message };

        public static bool BlocksAutomaticCompensation(AliPayCardUpgradeDetail detail)
            => detail != null && (detail.ProcessState == ProcessState.Fail
                || detail.ProcessState == ProcessState.Processing
                || AliPayCardUpgradeManualSkipRules.IsManualSkip(detail));

        public static async Task<ResponseModel> CompensateAsync(int limit)
        {
            if (limit < 1 || limit > 500) return Failed("limit 必须在 1～500 之间");
            var compensation = new AliPayCompensationOperations();
            var configRepo = RepositoryContainer.Resolve<AliPayCRMConfigRepo>();
            var configs = await configRepo.GetListAsync(
                t => t.UpgradeTaskID > 0 && (t.UpgradeStatus == 20 || t.UpgradeStatus == 30 || t.UpgradeStatus == 90)
                    && (t.AliPayNextCompensationTime == null || t.AliPayNextCompensationTime <= DateTime.Now),
                null, t => t.AliPayNextCompensationTime, MallCoo.Framework.MongoDB.SortType.Ascending, limit, 0,
                readPreference: ReadPreference.Primary);
            var sent = 0;
            var inspected = 0;
            foreach (var config in configs)
            {
                if (inspected >= limit) break;
                await configRepo.UpdateOneAsync(t => t.ID == config.ID && t.UpgradeTaskID == config.UpgradeTaskID,
                    AliPayCRMConfigRepo.Update.Set(t => t.AliPayNextCompensationTime, DateTime.Now.AddMinutes(1)));
                var round = await RepositoryContainer.Resolve<AliPayCardUpgradeTaskRepo>().GetAsync(
                    t => t.ID == config.UpgradeTaskID && t.MallID == config.MallID,
                    readPreference: ReadPreference.Primary);
                var state = CheckCompensationRound(config.MallID, config.UpgradeTaskID, round?.TargetTemplateID,
                    config, round);
                if (state == CompensationRoundState.Canceled)
                {
                    var canceled = await Cards.GetAliPayCanceledPageAsync(config.MallID, config.UpgradeTaskID,
                        round.TargetTemplateID, DateTime.Now, Math.Min(limit - inspected, Math.Max(1, limit / configs.Count)));
                    foreach (var card in canceled)
                    {
                        inspected++;
                        if (card.AliPayAppliedTemplateID == round.TargetTemplateID)
                            await Cards.ClearAliPayPendingAsync(card.MallID, card.UserID, card.ID,
                                card.RefID, config.UpgradeTaskID, round.TargetTemplateID);
                        else
                            await Cards.CancelAliPayPendingAsync(card.MallID, card.UserID, card.ID, card.RefID,
                                config.UpgradeTaskID, round.TargetTemplateID, DateTime.Now);
                    }
                    continue;
                }
                if (state != CompensationRoundState.Active) continue;
                var foreign = await Cards.GetAliPayForeignPendingPageAsync(config.MallID,
                    config.UpgradeTaskID, DateTime.Now, Math.Min(limit - inspected,
                        Math.Max(1, limit / configs.Count)));
                foreach (var card in foreign)
                {
                    inspected++;
                    if (!await Cards.ResetAliPayForeignRoundAsync(card.MallID, card.UserID, card.ID,
                        card.RefID, card.AliPayMigrationTaskID, card.AliPayRequiredTemplateID, DateTime.Now))
                        await Cards.DeferAliPayForeignRoundAsync(card.MallID, card.UserID, card.ID,
                            card.RefID, card.AliPayMigrationTaskID, card.AliPayRequiredTemplateID,
                            DateTime.Now.AddMinutes(5));
                }
                if (inspected >= limit) break;
                var target = await Templates.GetAliPayTemplateByRefAsync(config.MallID, round.TargetTemplateID);
                if (target == null || target.CardVersion != 31 || target.MemberCardConfigID != 0) continue;
                var now = DateTime.Now;
                var page = await Cards.GetAliPayPendingPageAsync(config.MallID, 0, now,
                    Math.Min(limit - inspected, Math.Max(1, limit / configs.Count)), config.UpgradeTaskID);
                if (page == null) continue;
                foreach (var card in page)
                {
                    inspected++;
                    var detail = await compensation.GetUpgradeDetailAsync(card.MallID,
                        card.UserID, card.ID, card.RefID, target.RefID, config.UpgradeTaskID);
                    if (BlocksAutomaticCompensation(detail))
                    {
                        await Cards.DeferAliPayForeignRoundAsync(card.MallID, card.UserID, card.ID,
                            card.RefID, card.AliPayMigrationTaskID, card.AliPayRequiredTemplateID, now.AddMinutes(5));
                        continue;
                    }
                    if (card.AliPayAppliedTemplateID == target.RefID)
                    {
                        if (card.AliPayRequiredTemplateID == target.RefID)
                        {
                            if (!await Cards.ClearAliPayPendingAsync(card.MallID, card.UserID, card.ID,
                                card.RefID, config.UpgradeTaskID, target.RefID))
                                await Cards.DeferAliPayForeignRoundAsync(card.MallID, card.UserID, card.ID,
                                    card.RefID, card.AliPayMigrationTaskID, card.AliPayRequiredTemplateID,
                                    now.AddMinutes(5));
                        }
                        else if ((card.AliPayMigrationTaskID == 0
                            || card.AliPayMigrationTaskID == config.UpgradeTaskID)
                            && card.AliPayRequiredTemplateID == null)
                        {
                            if (!await Cards.ClearUnboundAppliedPendingAsync(card.MallID, card.UserID, card.ID,
                                card.RefID, card.AliPayMigrationTaskID, target.RefID))
                                await Cards.DeferAliPayForeignRoundAsync(card.MallID, card.UserID, card.ID,
                                    card.RefID, card.AliPayMigrationTaskID, card.AliPayRequiredTemplateID,
                                    now.AddMinutes(5));
                        }
                        else
                            await Cards.DeferAliPayForeignRoundAsync(card.MallID, card.UserID, card.ID,
                                card.RefID, card.AliPayMigrationTaskID, card.AliPayRequiredTemplateID,
                                now.AddMinutes(5));
                        continue;
                    }
                    if (!await Cards.SetAliPayRequiredTemplateAsync(card.MallID, card.UserID, card.ID,
                        card.RefID, config.UpgradeTaskID, target.RefID))
                    {
                        await Cards.DeferAliPayForeignRoundAsync(card.MallID, card.UserID, card.ID,
                            card.RefID, card.AliPayMigrationTaskID, card.AliPayRequiredTemplateID,
                            now.AddMinutes(5));
                        continue;
                    }
                    if (!await Cards.ReserveAliPayCompensationAsync(card.MallID, card.UserID, card.ID,
                        card.RefID, now, now.AddMinutes(5))) continue;
                    var queue = RepositoryContainer.Resolve<MallCardSNSTaskRepo>();
                    if (await queue.GetPendingAliPayMigrationAsync(card.MallID, card.ID, target.RefID,
                        config.UpgradeTaskID) != null) continue;
                    await queue.InsertAsync(new Mc.ClientUser.Entity.Task.MallCardSNSTask
                    {
                        MallID = card.MallID, UserID = card.UserID, SNSType = SNSType.AliPay, Act = 2,
                        MallCardSNSID = card.ID, RefID = card.RefID, AliPayTargetTemplateID = target.RefID,
                        AliPayMigrationTaskID = config.UpgradeTaskID
                    });
                    sent++;
                }
            }
            return new ResponseModel { Message = sent.ToString() };
        }
    }
}
