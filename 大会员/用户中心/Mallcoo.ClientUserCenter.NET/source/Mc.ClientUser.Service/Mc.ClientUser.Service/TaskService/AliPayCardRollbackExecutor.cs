using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Repository.AliPay;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Enum;
using NLog;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.TaskService
{
    public interface IAliPayCardRollbackExecutor
    {
        Task<ResponseModel> ExecuteAsync(AliPayCardUpgradeTask task, AliPayCardUpgradeDetail detail,
            Func<Task> beforeRemote);
    }

    public sealed class AliPayCardRollbackExecutor : IAliPayCardRollbackExecutor
    {
        private readonly IAliPayCardRollbackOperations operations;

        public AliPayCardRollbackExecutor() : this(new AliPayCardRollbackOperations()) { }

        public AliPayCardRollbackExecutor(IAliPayCardRollbackOperations operations)
        {
            this.operations = operations ?? throw new ArgumentNullException(nameof(operations));
        }

        public async Task<ResponseModel> ExecuteAsync(AliPayCardUpgradeTask task, AliPayCardUpgradeDetail detail,
            Func<Task> beforeRemote)
        {
            if (task == null || detail == null || task.ID <= 0 || task.MallID <= 0
                || task.TaskModelVersion != 2 || task.Status != 40 || task.CurrentStep == 5
                || string.IsNullOrWhiteSpace(task.TargetTemplateID)
                || detail.TaskID != task.ID || detail.MallID != task.MallID
                || detail.UserID <= 0 || detail.MallCardSNSID <= 0 || string.IsNullOrWhiteSpace(detail.RefID)
                || !detail.RollbackRequired)
                return Failure("回滚轮次、卡身份或持久化回滚意图无效");

            try
            {
                if (!IsCurrentRound(task, await operations.LoadConfigAsync(task.MallID)))
                    return Failure("商场版本或当前回滚轮次已变化");
                var card = await LoadCardAsync(detail);
                if (!MatchesIdentity(card, detail)) return Failure("卡关系身份无法确认");
                if (card.Status == Status.Deleted) return Skipped("原支付宝卡关系已失效");
                if (card.Status != Status.Normal) return Failure("支付宝卡关系状态无法确认");

                var token = Guid.NewGuid().ToString("N");
                var acquired = await operations.AcquireAsync(card, token, DateTime.Now);
                if (acquired == null) return new ResponseModel { Code = 2, Message = "卡关系忙" };
                using var stop = new CancellationTokenSource();
                var renewal = RenewAsync(acquired, token, stop.Token);
                try
                {
                    if (!MatchesIdentity(acquired, detail) || acquired.Status != Status.Normal
                        || acquired.AliPayCardUpdateToken != token)
                        return Failure("卡关系租约身份无法确认");
                    if (AliPayCardRollbackRules.HasNoRemoteAttempt(task, acquired, detail))
                    {
                        var noAttemptError = await CheckMigrationAsync(acquired, task);
                        if (noAttemptError != null) return noAttemptError;
                        if (!await operations.RenewAsync(acquired, token, DateTime.Now)
                            || !IsCurrentRound(task, await operations.LoadConfigAsync(task.MallID))
                            || !MatchesSnapshot(acquired, await LoadCardAsync(detail), token, DateTime.Now))
                            return Failure("无需回滚的卡关系或轮次已变化");
                        return Skipped("本轮未发起远端升级，无需回滚");
                    }
                    var local = await operations.LoadLocalAsync(acquired);
                    if (local == null && CanSkipMissingLocal(task, acquired, detail))
                    {
                        var missingMigrationError = await CheckMigrationAsync(acquired, task);
                        if (missingMigrationError != null) return missingMigrationError;
                        if (beforeRemote != null)
                        {
                            try { await beforeRemote(); }
                            catch (Exception ex) { return new ResponseModel { Code = 2, Message = ex.Message }; }
                        }
                        if (!await operations.RenewAsync(acquired, token, DateTime.Now)
                            || !IsCurrentRound(task, await operations.LoadConfigAsync(task.MallID))
                            || !MatchesSnapshot(acquired, await LoadCardAsync(detail), token, DateTime.Now)
                            || await operations.LoadLocalAsync(acquired) != null)
                            return Failure("缺失会员卡、卡关系或回滚轮次已变化");
                        return Skipped("本地会员卡缺失且无升级迁移标记，无需回滚");
                    }
                    var localError = CheckLocal(local, acquired);
                    if (localError != null) return localError;
                    var targetError = await CheckMigrationAsync(acquired, task);
                    if (targetError != null) return targetError;
                    var template = await LoadGradeTemplateAsync(acquired, local);
                    if (template == null) return Failure("当前等级的3.0卡模板缺失或无效");
                    detail.RollbackTargetTemplateID = template.RefID;

                    if (beforeRemote != null)
                    {
                        try { await beforeRemote(); }
                        catch (Exception ex) { return new ResponseModel { Code = 2, Message = ex.Message }; }
                    }
                    if (!await operations.RenewAsync(acquired, token, DateTime.Now))
                        return Failure("卡关系租约已失效");
                    if (!IsCurrentRound(task, await operations.LoadConfigAsync(task.MallID)))
                        return Failure("商场版本或当前回滚轮次已变化");
                    var live = await LoadCardAsync(detail);
                    if (!MatchesIdentity(live, detail)) return Failure("卡关系身份无法确认");
                    if (live.Status == Status.Deleted) return Skipped("原支付宝卡关系已失效");
                    if (!MatchesSnapshot(acquired, live, token, DateTime.Now))
                        return Failure("卡关系身份、模板或迁移快照已变化");
                    local = await operations.LoadLocalAsync(acquired);
                    localError = CheckLocal(local, acquired);
                    if (localError != null) return localError;
                    template = await LoadGradeTemplateAsync(acquired, local);
                    if (template == null) return Failure("当前等级的3.0卡模板缺失或无效");
                    detail.RollbackTargetTemplateID = template.RefID;

                    var payload = AlipayHelper.BuildExactCardUpdate(acquired.RefID, template.RefID,
                        local.CardNo, local.Bonus, local.CardTitle, local.CreateTime, 0);
                    try
                    {
                        if (!await operations.SendAsync(task.MallID, payload)) return Failure("支付宝回滚改卡失败");
                    }
                    catch (AliPayCardNotFoundException)
                    {
                        if (!IsCurrentRound(task, await operations.LoadConfigAsync(task.MallID))
                            || !await operations.ConfirmMissingAsync(acquired, token, task.ID, DateTime.Now))
                            return Failure("支付宝卡不存在，但卡关系确认失败");
                        return Skipped("支付宝确认卡不存在，无需回滚（40004_CARD_NOT_EXIT）");
                    }
                    if (!await operations.ConfirmAsync(acquired, token, template.RefID, task.ID, DateTime.Now))
                        return Failure("支付宝回滚改卡成功但卡关系确认失败");
                    return new ResponseModel();
                }
                finally
                {
                    stop.Cancel();
                    try { await renewal; }
                    catch (Exception ex) { LogManager.GetCurrentClassLogger().Warn(ex, "支付宝回滚卡租约续租失败"); }
                    try { await operations.ReleaseAsync(acquired, token); }
                    catch (Exception ex) { LogManager.GetCurrentClassLogger().Warn(ex, "支付宝回滚卡租约释放失败"); }
                }
            }
            catch (AliPayCardUpdateDeferredException ex)
            {
                return new ResponseModel { Code = 2, Message = ex.Message };
            }
            catch (Exception ex)
            {
                LogManager.GetCurrentClassLogger().Error(ex, "支付宝逐卡回滚失败；TaskID={0}；SNSID={1}",
                    task.ID, detail.MallCardSNSID);
                return Failure(ex.Message);
            }
        }

        private Task<MallCardSNS> LoadCardAsync(AliPayCardUpgradeDetail detail)
            => operations.LoadCardAsync(detail.MallID, detail.UserID, detail.MallCardSNSID, detail.RefID);

        private static bool IsCurrentRound(AliPayCardUpgradeTask task, AliPayCRMConfig config)
            => config != null && config.MallID == task.MallID && config.CardVersion == 30
                && config.UpgradeTaskID == task.ID && config.UpgradeStatus == 40;

        private static bool MatchesIdentity(MallCardSNS card, AliPayCardUpgradeDetail detail)
            => card != null && card.MallID == detail.MallID && card.UserID == detail.UserID
                && card.ID == detail.MallCardSNSID && card.RefID == detail.RefID && card.SNSType == SNSType.AliPay;

        private static bool MatchesSnapshot(MallCardSNS acquired, MallCardSNS live, string token, DateTime now)
            => live != null && live.MallID == acquired.MallID && live.UserID == acquired.UserID
                && live.ID == acquired.ID && live.RefID == acquired.RefID && live.SNSType == acquired.SNSType
                && live.Status == Status.Normal && live.AliPayCardUpdateToken == token
                && live.AliPayCardUpdateExpiresAt > now
                && live.AliPayCardUpdateVersion == acquired.AliPayCardUpdateVersion
                && live.AliPayAppliedTemplateID == acquired.AliPayAppliedTemplateID
                && live.AliPayMigrationTaskID == acquired.AliPayMigrationTaskID
                && live.AliPayRequiredTemplateID == acquired.AliPayRequiredTemplateID
                && live.AliPayMigrationPending == acquired.AliPayMigrationPending
                && live.AliPaySourceVersion == acquired.AliPaySourceVersion
                && live.AliPayNextCompensationTime == acquired.AliPayNextCompensationTime;

        private static bool CanSkipMissingLocal(AliPayCardUpgradeTask task, MallCardSNS card,
            AliPayCardUpgradeDetail detail)
            => AliPayCardUpgradeManualSkipRules.WasUpgradeFailed(detail) && !detail.IsRollbackOnly
                && detail.TargetTemplateID == task.TargetTemplateID
                && (!detail.RemoteAttemptCount.HasValue || detail.RemoteAttemptCount == 0)
                && (card.AliPaySourceVersion == 0 || card.AliPaySourceVersion == 30)
                && card.AliPayAppliedTemplateID != task.TargetTemplateID && !card.AliPayMigrationPending
                && card.AliPayMigrationTaskID == 0 && string.IsNullOrWhiteSpace(card.AliPayRequiredTemplateID)
                && card.AliPayNextCompensationTime == null;

        private static ResponseModel CheckLocal(MallCard local, MallCardSNS card)
        {
            if (local == null || local.MallID != card.MallID || local.UID != card.UserID)
                return Failure("本地会员卡缺失或身份不匹配");
            if (local.Status == Status.Deleted)
                return Skipped($"本地会员卡已删除；MallCardID={local.ID}");
            if (local.Status != Status.Normal && local.Status != Status.Freezed)
                return Failure("本地会员卡状态无法确认");
            if (local.IsLoginOff) return Skipped($"本地会员卡已注销；MallCardID={local.ID}");
            return string.IsNullOrWhiteSpace(local.CardNo) ? Failure("本地会员卡卡号缺失") : null;
        }

        private async Task<ResponseModel> CheckMigrationAsync(MallCardSNS card, AliPayCardUpgradeTask task)
        {
            if (card.AliPaySourceVersion != 0 && card.AliPaySourceVersion != 30)
                return Failure("卡来源不是已确认的3.0卡，禁止回滚原生3.1卡");
            if ((card.AliPayMigrationTaskID != 0 && card.AliPayMigrationTaskID != task.ID)
                || (!string.IsNullOrWhiteSpace(card.AliPayRequiredTemplateID)
                    && card.AliPayRequiredTemplateID != task.TargetTemplateID))
                return Failure("卡关系升级轮次或目标已变化");
            if (string.IsNullOrWhiteSpace(card.AliPayAppliedTemplateID)
                || card.AliPayAppliedTemplateID == task.TargetTemplateID) return null;
            var applied = await operations.LoadTemplateAsync(card.MallID, card.AliPayAppliedTemplateID);
            return IsGradeTemplate(applied, card.MallID) && applied.RefID == card.AliPayAppliedTemplateID
                ? null : Failure("当前实际模板不是本轮目标或合法3.0模板");
        }

        private async Task<MemberCardConfigSNS> LoadGradeTemplateAsync(MallCardSNS card, MallCard local)
        {
            var cardTypeId = local.CardTypeID ?? 0;
            if (cardTypeId <= 0) return null;
            var template = await operations.LoadGradeTemplateAsync(card.MallID, cardTypeId);
            return IsGradeTemplate(template, card.MallID) && template.MemberCardConfigID == cardTypeId
                ? template : null;
        }

        private static bool IsGradeTemplate(MemberCardConfigSNS template, long mallId)
            => template != null && template.MallID == mallId && template.SNSType == SNSType.AliPay
                && !template.IsDeleted && (template.CardVersion == 0 || template.CardVersion == 30)
                && template.MemberCardConfigID > 0 && !string.IsNullOrWhiteSpace(template.RefID);

        private async Task RenewAsync(MallCardSNS card, string token, CancellationToken stop)
        {
            try
            {
                while (!stop.IsCancellationRequested)
                {
                    await Task.Delay(TimeSpan.FromSeconds(30), stop);
                    if (!await operations.RenewAsync(card, token, DateTime.Now)) break;
                }
            }
            catch (OperationCanceledException) when (stop.IsCancellationRequested) { }
        }

        private static ResponseModel Skipped(string reason)
            => new AliPayCardUpdateResult { IsSkipped = true, Message = reason };

        private static ResponseModel Failure(string message) => new ResponseModel { Code = -1, Message = message };
    }
}
