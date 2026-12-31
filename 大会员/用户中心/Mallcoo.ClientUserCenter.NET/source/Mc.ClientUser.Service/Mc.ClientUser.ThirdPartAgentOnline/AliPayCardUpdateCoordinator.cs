using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    public interface IAliPayCardUpdateOperations
    {
        Task<MallCardSNS> AcquireAsync(MallCardSNS card, string token, DateTime now);
        Task<bool> RenewAsync(MallCardSNS card, string token, DateTime now);
        Task<MallCardSNS> LoadCardAsync(MallCardSNS card);
        Task<MallCard> LoadLocalAsync(MallCardSNS card);
        Task<string> LoadCardTitleAsync(long mallId, long? cardTypeId);
        Task<MallCard> LoadLocalStateAsync(MallCardSNS card);
        Task<string> LoadLocalChangeReasonAsync(MallCard local);
        Task<bool> PreserveMigrationAsync(MallCardSNS card, string token, string templateId, long taskId, DateTime now);
        Task<MemberCardConfigSNS> LoadTemplateAsync(long mallId, string templateId);
        Task<MemberCardConfigSNS> LoadGradeTemplateAsync(long mallId, long cardTypeId);
        Task<bool> SendAsync(long mallId, string payload);
        Task<bool> ConfirmAsync(MallCardSNS card, string token, string templateId, long taskId, DateTime now);
        Task<bool> ConfirmRoutineAsync(MallCardSNS card, string token, string expectedTemplateId,
            string templateId, DateTime now);
        Task ReleaseAsync(MallCardSNS card, string token);
    }

    public sealed class AliPayCardUpdateDeferredException : Exception
    {
        public AliPayCardUpdateDeferredException(string message) : base(message) { }
    }

    public sealed class AliPayCardNotFoundException : Exception
    {
        public AliPayCardNotFoundException(string message) : base(message) { }
    }

    internal sealed class AliPayCardUpdateOperations : IAliPayCardUpdateOperations
    {
        public AliPayCardScope Scope { get; set; }
        private static MallCardSNSRepo Cards => RepositoryContainer.Resolve<MallCardSNSRepo>();
        public Task<MallCardSNS> AcquireAsync(MallCardSNS card, string token, DateTime now)
            => Cards.AcquireAliPayUpdateAsync(card.MallID, card.UserID, card.ID, card.RefID, token, now);
        public Task<bool> RenewAsync(MallCardSNS card, string token, DateTime now)
            => Cards.RenewAliPayUpdateAsync(card.MallID, card.UserID, card.ID, card.RefID, token, now);
        public Task<MallCardSNS> LoadCardAsync(MallCardSNS card)
            => Cards.GetAliPayIdentityAsync(card.MallID, card.UserID, card.ID, card.RefID);
        public Task<MallCard> LoadLocalAsync(MallCardSNS card)
            => RepositoryContainer.Resolve<MallCardRepo>().GetAsync(t => t.MallID == card.MallID
                && t.UID == card.UserID && t.Status == Status.Normal && t.IsBindUser == true,
                readPreference: ReadPreference.Primary);
        public Task<string> LoadCardTitleAsync(long mallId, long? cardTypeId)
            => RepositoryContainer.Resolve<MemberCardConfigRepo>().GetNormalTitleAsync(mallId, cardTypeId);
        public async Task<MallCard> LoadLocalStateAsync(MallCardSNS card)
        {
            var cards = await RepositoryContainer.Resolve<MallCardRepo>().GetListAsync(
                Builders<MallCard>.Filter.Where(t => t.MallID == card.MallID && t.UID == card.UserID),
                null, Builders<MallCard>.Sort.Descending(t => t.UpdateTime).Descending(t => t.ID),
                1, 0, readPreference: ReadPreference.Primary);
            return cards?.FirstOrDefault();
        }
        public async Task<string> LoadLocalChangeReasonAsync(MallCard local)
        {
            var history = await RepositoryContainer.Resolve<ChangeUserStatusHistoryRepo>().GetListAsync(
                Builders<ChangeUserStatusHistory>.Filter.Where(t => t.MallID == local.MallID
                    && t.TableKeyID == local.ID && t.UserUpdateStatusType == UserUpdateStatusType.MallCard),
                null, Builders<ChangeUserStatusHistory>.Sort.Descending(t => t.CreateTime).Descending(t => t.ID),
                1, 0, readPreference: ReadPreference.Primary);
            var latest = history?.FirstOrDefault();
            if (latest == null || latest.UpdateStatus != local.Status) return null;
            return string.Join("；", new[] { latest.Desc, latest.Remark }.Where(t => !string.IsNullOrWhiteSpace(t)));
        }
        public Task<bool> PreserveMigrationAsync(MallCardSNS card, string token, string templateId,
            long taskId, DateTime now)
            => Cards.PreserveAliPayMigrationAsync(card, token, templateId, taskId, now);
        public Task<MemberCardConfigSNS> LoadTemplateAsync(long mallId, string templateId)
            => RepositoryContainer.Resolve<MemberCardConfigSNSRepo>().GetAliPayTemplateByRefAsync(mallId, templateId);
        public Task<MemberCardConfigSNS> LoadGradeTemplateAsync(long mallId, long cardTypeId)
            => RepositoryContainer.Resolve<MemberCardConfigSNSRepo>().GetAliPayGradeTemplate(mallId, cardTypeId);
        public async Task<bool> SendAsync(long mallId, string payload)
        {
            await AliPayGroupCardCoordinator.CheckLockAsync();
            var result = Mc.OPService.Client.APIClient.GetInstance.CardUpdate(new Mc.OPService.ContractModel.Ali.AliRequest
            { MallID = mallId, AppId = Scope?.AuthAppID, BizContent = payload });
            if (result == null) throw new InvalidOperationException("支付宝改卡无返回");
            if (result.Code != Mc.OPService.Code.CodeEnum.Success)
            {
                if (IsMissingCardResponse(result.Body))
                    throw new AliPayCardNotFoundException(result.Message ?? "支付宝会员卡不存在（40004_CARD_NOT_EXIT）");
                throw new InvalidOperationException(result.Message ?? "支付宝改卡失败");
            }
            return true;
        }

        private static bool IsMissingCardResponse(string body)
        {
            if (string.IsNullOrWhiteSpace(body)) return false;
            try
            {
                var response = JObject.Parse(body)["alipay_marketing_card_update_response"] as JObject;
                return (string)response?["code"] == "40004" && (string)response?["sub_code"] == "CARD_NOT_EXIT";
            }
            catch (JsonException) { return false; }
        }
        public Task<bool> ConfirmAsync(MallCardSNS card, string token, string templateId, long taskId, DateTime now)
            => Cards.ConfirmAliPayUpdateAsync(card.MallID, card.UserID, card.ID, card.RefID, token, templateId, taskId, now);
        public Task<bool> ConfirmRoutineAsync(MallCardSNS card, string token, string expectedTemplateId,
            string templateId, DateTime now)
            => Cards.ConfirmAliPayRoutineUpdateAsync(card.MallID, card.UserID, card.ID, card.RefID,
                token, expectedTemplateId, templateId, now);
        public async Task ReleaseAsync(MallCardSNS card, string token)
            => await Cards.ReleaseAliPayUpdateAsync(card.MallID, card.UserID, card.ID, card.RefID, token);
    }

    public static class AliPayCardUpdateCoordinator
    {
        private static MallCardSNSRepo Cards => RepositoryContainer.Resolve<MallCardSNSRepo>();
        private static MemberCardConfigSNSRepo Templates => RepositoryContainer.Resolve<MemberCardConfigSNSRepo>();

        public static async Task StampOpenedAsync(MallCardSNS card, string templateId)
        {
            var template = await Templates.GetAliPayTemplateByRefAsync(card.MallID, templateId);
            if (template == null) throw new InvalidOperationException("开卡模板无法确认");
            card.AliPayAppliedTemplateID = templateId;
            card.AliPaySourceVersion = template.CardVersion == 31 ? 31 : 30;
            card.AliPayMigrationPending = card.AliPaySourceVersion == 30;
            if (card.AliPayMigrationPending)
                await StampTargetAsync(card);
        }

        public static async Task StampCopiedAsync(MallCardSNS copy, MallCardSNS source)
        {
            ResetCopiedRound(copy, source);
            if (copy.AliPayMigrationPending)
                await StampTargetAsync(copy);
        }

        public static void ResetCopiedRound(MallCardSNS copy, MallCardSNS source)
        {
            copy.AliPayAppliedTemplateID = source.AliPayAppliedTemplateID;
            copy.AliPaySourceVersion = source.AliPaySourceVersion;
            copy.AliPayMigrationPending = source.AliPayMigrationPending || source.AliPaySourceVersion == 30;
            copy.AliPayRequiredTemplateID = null;
            copy.AliPayMigrationTaskID = 0;
            copy.AliPayNextCompensationTime = null;
        }

        private static async Task StampTargetAsync(MallCardSNS card)
        {
            var config = await RepositoryContainer.Resolve<AliPayCRMConfigRepo>().GetAsync(t => t.MallID == card.MallID,
                readPreference: ReadPreference.Primary);
            if (config == null || config.UpgradeTaskID <= 0 || (config.UpgradeStatus != 20
                && config.UpgradeStatus != 21 && config.UpgradeStatus != 22 && config.UpgradeStatus != 30)) return;
            var round = await RepositoryContainer.Resolve<AliPayCardUpgradeTaskRepo>().GetAsync(t => t.ID == config.UpgradeTaskID
                && t.MallID == card.MallID, readPreference: ReadPreference.Primary);
            if (round == null || string.IsNullOrWhiteSpace(round.TargetTemplateID)) return;
            var project = await Templates.GetAliPayTemplateByRefAsync(card.MallID, round.TargetTemplateID);
            if (project == null || project.CardVersion != 31 || project.MemberCardConfigID != 0) return;
            card.AliPayMigrationTaskID = config.UpgradeTaskID;
            card.AliPayRequiredTemplateID = project.RefID;
        }

        public static async Task<ResponseModel> UpdateRoutineAsync(long mallId, long userId, long snsId,
            string refId, double bonus, string tradeNo = null)
        {
            var card = await Cards.GetAliPayIdentityAsync(mallId, userId, snsId, refId);
            if (card == null) return Failure("卡关系身份不匹配");
            return await UpdateAsync(card, null, bonus, null, false, tradeNo: tradeNo);
        }

        public static async Task<ResponseModel> RewriteExternalCardNoAsync(long mallId, long userId,
            long snsId, string refId, IAliPayCardUpdateOperations operations = null)
        {
            var card = await Cards.GetAliPayIdentityAsync(mallId, userId, snsId, refId);
            if (card == null || string.IsNullOrWhiteSpace(card.AliPayAppliedTemplateID))
                return Failure("卡关系或实际模板缺失");
            return operations == null
                ? await UpdateWithScopeAsync(card, card.AliPayAppliedTemplateID, 0, null, false, 0, true)
                : await UpdateAsync(card, card.AliPayAppliedTemplateID, 0, null, false, operations, 0, true);
        }

        public static async Task<ResponseModel> UpdateAsync(MallCardSNS card, string templateId, double bonus,
            Func<Task> beforeRemote, bool migration, long taskId = 0, string tradeNo = null)
            => await UpdateWithScopeAsync(card, templateId, bonus, beforeRemote, migration, taskId, false, tradeNo);

        private static async Task<ResponseModel> UpdateWithScopeAsync(MallCardSNS card, string templateId, double bonus,
            Func<Task> beforeRemote, bool migration, long taskId, bool rewrite, string tradeNo = null)
        {
            var scope = await AliPayCardScope.LoadAsync(card.MallID);
            var operations = new AliPayCardUpdateOperations { Scope = scope };
            if (scope?.IsGroup != true)
                return await UpdateAsync(card, templateId, bonus, beforeRemote, migration, operations, taskId, rewrite, tradeNo);
            if (migration || card.AliPayMigrationPending || !string.IsNullOrEmpty(card.AliPayRequiredTemplateID)
                || card.AliPayAppliedTemplateID != scope.TemplateID
                || ((!string.IsNullOrEmpty(card.AliPayAuthAppID) || !string.IsNullOrEmpty(card.AliPayISVAppID)) && !scope.Matches(card)))
                return Failure("集团卡模板或授权不一致，本阶段不支持集团存量迁移");
            return await AliPayGroupCardCoordinator.WithLockAsync(scope, card.OpenID,
                () => UpdateAsync(card, templateId, bonus, beforeRemote, migration, operations, taskId, rewrite, tradeNo));
        }

        public static async Task<ResponseModel> UpdateAsync(MallCardSNS card, string templateId, double bonus,
            Func<Task> beforeRemote, bool migration, IAliPayCardUpdateOperations operations,
            long taskId = 0, bool rewriteExternalCardNo = false, string tradeNo = null)
        {
            var token = Guid.NewGuid().ToString("N");
            var acquired = await operations.AcquireAsync(card, token, DateTime.Now);
            if (acquired == null) return new ResponseModel { Code = 2, Message = "卡关系忙" };
            var expectedTemplateId = acquired.AliPayAppliedTemplateID;
            using var stop = new CancellationTokenSource();
            var renewal = RenewAsync(card, token, stop.Token, operations);
            try
            {
                if (migration && ((!string.IsNullOrWhiteSpace(acquired.AliPayRequiredTemplateID)
                        && acquired.AliPayRequiredTemplateID != templateId)
                    || (taskId > 0 && acquired.AliPayMigrationTaskID != 0
                        && acquired.AliPayMigrationTaskID != taskId)))
                    return Failure("卡关系升级轮次或目标已变化");
                if (migration && taskId == 0) taskId = acquired.AliPayMigrationTaskID;
                if (rewriteExternalCardNo && expectedTemplateId != templateId)
                    return new ResponseModel { Code = 2, Message = "卡模板已变化，请重试" };
                if (migration && acquired.AliPayAppliedTemplateID == templateId)
                {
                    return await operations.ConfirmAsync(card, token, templateId, taskId, DateTime.Now)
                        ? new ResponseModel() : Failure("卡关系确认失败");
                }
                var local = await operations.LoadLocalAsync(card);
                if (migration)
                {
                    local ??= await operations.LoadLocalStateAsync(card);
                    if (local == null || local.MallID != card.MallID || local.UID != card.UserID)
                        return PermanentFailure("本地会员卡缺失");
                    if (local.Status != Status.Normal && local.Status != Status.Freezed && local.Status != Status.Deleted)
                        return Failure("本地会员卡状态无法确认");
                    var state = local.Status == Status.Deleted ? "已删除"
                        : local.IsLoginOff ? "已注销"
                        : !local.IsBindUser ? "已解绑"
                        : local.Status == Status.Freezed ? "已冻结" : null;
                    if (state != null)
                    {
                        var reason = $"本地会员卡{state}，跳过升级；MallCardID={local.ID}；Status={local.Status}"
                            + $"；IsBindUser={local.IsBindUser}；IsLoginOff={local.IsLoginOff}；UpdateTime={local.UpdateTime:yyyy-MM-dd HH:mm:ss}";
                        if (!local.IsBindUser && local.UnBindTime != default)
                            reason += $"；UnBindTime={local.UnBindTime:yyyy-MM-dd HH:mm:ss}";
                        if (local.IsLoginOff && local.LoginOffTime != default)
                            reason += $"；LoginOffTime={local.LoginOffTime:yyyy-MM-dd HH:mm:ss}";
                        if (local.Status != Status.Normal)
                        {
                            var changeReason = await operations.LoadLocalChangeReasonAsync(local);
                            if (!string.IsNullOrWhiteSpace(changeReason)) reason += $"；状态变更备注：{changeReason}";
                        }
                        if (local.Status != Status.Deleted && !local.IsLoginOff
                            && !await operations.PreserveMigrationAsync(acquired, token, templateId, taskId, DateTime.Now))
                            return Failure("本地会员卡状态已变化，但升级补偿保存失败");
                        return new AliPayCardUpdateResult { IsSkipped = true, Message = reason };
                    }
                }
                if (local == null || string.IsNullOrWhiteSpace(local.CardNo))
                    return migration ? PermanentFailure("本地会员卡缺失") : Failure("本地会员卡缺失");
                MemberCardConfigSNS template = null;
                if (!migration && !rewriteExternalCardNo)
                {
                    if (string.IsNullOrWhiteSpace(expectedTemplateId) && acquired.AliPaySourceVersion == 31)
                        return Failure("实际3.1卡模板缺失");
                    if (!string.IsNullOrWhiteSpace(expectedTemplateId))
                    {
                        var applied = await operations.LoadTemplateAsync(card.MallID, expectedTemplateId);
                        if (applied == null) return Failure("当前卡模板缺失");
                        if (applied.CardVersion == 31) template = applied;
                    }
                    template ??= await operations.LoadGradeTemplateAsync(card.MallID, local.CardTypeID ?? 0);
                    templateId = template?.RefID;
                }
                else
                {
                    template = await operations.LoadTemplateAsync(card.MallID, templateId);
                }
                if (template == null || string.IsNullOrWhiteSpace(templateId)) return Failure("卡模板缺失");
                var cardTitle = template.CardVersion == 31
                    ? await operations.LoadCardTitleAsync(card.MallID, local.CardTypeID)
                    : local.CardTitle;
                if (template.CardVersion == 31 && string.IsNullOrWhiteSpace(cardTitle))
                    return Failure("会员卡等级配置不存在或名称为空");
                var payload = rewriteExternalCardNo
                    ? Mc.ClientUser.Util.AliPay.AliPayOpenCardRules.BuildRewriteBizContent(card.RefID,
                        local.CardNo, templateId, local.Bonus.ToString(System.Globalization.CultureInfo.InvariantCulture),
                        cardTitle)
                    : AlipayHelper.BuildExactCardUpdate(card.RefID, templateId, local.CardNo,
                        local.Bonus, cardTitle, local.CreateTime, bonus, migration ? null : tradeNo);
                if (migration)
                {
                    var now = DateTime.Now;
                    if (!await operations.PreserveMigrationAsync(acquired, token, templateId, taskId, now))
                        return Failure("远端升级前迁移意图保存失败");
                    acquired.AliPayMigrationPending = true;
                    acquired.AliPayMigrationTaskID = taskId;
                    acquired.AliPayRequiredTemplateID = templateId;
                    acquired.AliPayNextCompensationTime = now.AddMinutes(5);
                }
                if (beforeRemote != null) await beforeRemote();
                if (!await operations.RenewAsync(card, token, DateTime.Now))
                    return Failure("卡关系租约已失效");
                if (!migration)
                {
                    var live = await operations.LoadCardAsync(card);
                    if (live == null || live.AliPayAppliedTemplateID != expectedTemplateId)
                        return new ResponseModel { Code = 2, Message = "卡模板已变化，请重试" };
                }
                if (!await operations.SendAsync(card.MallID, payload)) return Failure("支付宝改卡失败");
                var confirmed = migration
                    ? await operations.ConfirmAsync(card, token, templateId, taskId, DateTime.Now)
                    : await operations.ConfirmRoutineAsync(card, token, expectedTemplateId, templateId, DateTime.Now);
                if (!confirmed)
                    return Failure("支付宝改卡成功但卡关系确认失败");
                return new ResponseModel();
            }
            catch (AliPayCardUpdateDeferredException ex)
            {
                return new ResponseModel { Code = 2, Message = ex.Message };
            }
            catch (AliPayCardNotFoundException ex)
            {
                return migration ? PermanentFailure(ex.Message) : Failure(ex.Message);
            }
            catch (Exception ex) { return Failure(ex.Message); }
            finally
            {
                stop.Cancel();
                try { await renewal; }
                catch (Exception) { }
                try { await operations.ReleaseAsync(card, token); }
                catch (Exception) { }
            }
        }

        private static async Task RenewAsync(MallCardSNS card, string token, CancellationToken stop, IAliPayCardUpdateOperations operations)
        {
            try
            {
                while (!stop.IsCancellationRequested)
                {
                    await Task.Delay(TimeSpan.FromSeconds(30), stop);
                    if (!await operations.RenewAsync(card, token, DateTime.Now)) break;
                }
            }
            catch (OperationCanceledException) { }
        }

        private static ResponseModel Failure(string message) => new ResponseModel { Code = -1, Message = message };
        private static ResponseModel PermanentFailure(string message)
            => new AliPayCardUpdateResult { Code = -1, Message = message, IsPermanentFailure = true };
    }
}
