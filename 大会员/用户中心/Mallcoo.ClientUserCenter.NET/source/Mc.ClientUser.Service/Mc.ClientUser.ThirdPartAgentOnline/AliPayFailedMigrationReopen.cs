using System;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.ClientUser.ThirdPartAgentOnline;

public static class AliPayFailedMigrationReopen
{
    public static async Task<MallCardSNS> TryReplaceAsync(AliPayCardScope scope, MallCardDistributeRecord record,
        MallCardSNS old, MallCardSNS candidate, Func<MallCardSNS, Task<bool>> hasFailedRound = null,
        Func<string, bool, AliPayCardScope.RemoteCardState> query = null,
        Func<MallCardDistributeRecord, Task<bool>> authorizationCurrent = null,
        Func<MallCardSNS, MallCardSNS, MallCardDistributeRecord, Task<MallCardSNS>> replace = null)
    {
        if (scope == null || scope.IsGroup || string.IsNullOrWhiteSpace(scope.AuthAppID)
            || string.IsNullOrWhiteSpace(scope.ISVAppID) || string.IsNullOrWhiteSpace(scope.TemplateID)
            || !scope.Matches(record) || !scope.Matches(candidate) || scope.MallID != record.MallID
            || record.Status != Status.Normal || record.SNSType != SNSType.AliPay || record.UserID <= 0
            || string.IsNullOrWhiteSpace(record.OpenID) || string.IsNullOrWhiteSpace(record.MsgID)
            || !SameHolder(candidate, record) || candidate.RefID != record.MsgID
            || !IsEarlierMigration(scope, record, old))
            return null;

        hasFailedRound ??= HasFailedRoundAsync;
        query ??= scope.Query;
        authorizationCurrent ??= async receipt =>
        {
            var currentScope = await AliPayCardScope.LoadAsync(receipt.MallID);
            return currentScope?.IsGroup == false && currentScope.Matches(receipt);
        };
        if (!await hasFailedRound(old)) return null;
        var prior = query(old.RefID, false);
        var current = prior == AliPayCardScope.RemoteCardState.Missing ? query(candidate.RefID, true)
            : (AliPayCardScope.RemoteCardState?)null;
        if (current != AliPayCardScope.RemoteCardState.Present)
        {
            NLog.LogManager.GetCurrentClassLogger().Info("支付宝重开卡未确认替换 MallID={0} TaskID={1} OldSNSID={2} OldState={3} NewState={4}",
                old.MallID, old.AliPayMigrationTaskID, old.ID, prior, current);
            return null;
        }
        if (!await authorizationCurrent(record)) return null;

        replace ??= (previous, next, receipt) => RepositoryContainer.Resolve<MallCardSNSRepo>()
            .ReplaceFailedAliPayMigrationAsync(previous, next, receipt, async () =>
            {
                // 领卡记录使用 Consume 连接，事务每次尝试提交前都从其 Primary 复核。
                if (!await StillAcceptedAsync(scope, receipt, previous.AliPayMigrationTaskID))
                    throw new InvalidOperationException("支付宝领卡受理记录、轮次或绑定已变化，请重试");
                await AliPayGroupCardCoordinator.CheckLockAsync();
            });
        return await replace(old, candidate, record);
    }

    private static bool SameHolder(MallCardSNS card, MallCardDistributeRecord record)
        => card != null && card.Status == Status.Normal && card.SNSType == SNSType.AliPay
            && card.MallID == record.MallID && card.UserID == record.UserID && card.OpenID == record.OpenID;

    private static bool IsEarlierMigration(AliPayCardScope scope, MallCardDistributeRecord record, MallCardSNS old)
        => SameHolder(old, record) && !string.IsNullOrWhiteSpace(old.RefID) && old.RefID != record.MsgID
            && old.CreateTime < record.AliPayLastOpenAcceptedAt && old.AliPayMigrationPending
            && old.AliPayMigrationTaskID > 0 && old.AliPayRequiredTemplateID == scope.TemplateID
            && (old.AliPaySourceVersion == 0 || old.AliPaySourceVersion == 30)
            && (string.IsNullOrEmpty(old.AliPayAuthAppID) || old.AliPayAuthAppID == scope.AuthAppID)
            && (string.IsNullOrEmpty(old.AliPayISVAppID) || old.AliPayISVAppID == scope.ISVAppID)
            && string.IsNullOrEmpty(old.AliPayCardUpdateToken) && !(old.AliPayCardUpdateExpiresAt > DateTime.Now);

    private static async Task<bool> HasFailedRoundAsync(MallCardSNS old)
    {
        if (!await IsCurrentRoundAsync(old.MallID, old.AliPayMigrationTaskID)) return false;
        var task = await RepositoryContainer.Resolve<AliPayCardUpgradeTaskRepo>().GetAsync(t => t.ID == old.AliPayMigrationTaskID,
            readPreference: ReadPreference.Primary);
        var detail = await RepositoryContainer.Resolve<AliPayCardUpgradeDetailRepo>().GetAsync(t =>
            t.TaskID == old.AliPayMigrationTaskID && t.MallCardSNSID == old.ID, readPreference: ReadPreference.Primary);
        return MatchesFailedRound(old, task, detail);
    }

    public static bool MatchesFailedRound(MallCardSNS old, AliPayCardUpgradeTask task, AliPayCardUpgradeDetail detail)
        => task != null && task.MallID == old.MallID && task.ID == old.AliPayMigrationTaskID
            && task.TaskModelVersion == 2 && task.FromVersion == 30 && task.ToVersion == 31
            && task.Status == (int)AliPayCardUpgradeStatus.Completed && !task.IsActive && task.EndTime.HasValue
            && task.TargetTemplateID == old.AliPayRequiredTemplateID && detail != null
            && detail.TaskID == task.ID && detail.MallID == old.MallID && detail.MallCardSNSID == old.ID
            && detail.UserID == old.UserID && detail.OpenID == old.OpenID && detail.RefID == old.RefID
            && detail.TargetTemplateID == task.TargetTemplateID && detail.ProcessState == ProcessState.Fail
            && detail.Outcome == "Failed" && !detail.IsRollbackOnly && !detail.RollbackRequired
            && detail.RollbackState == 0 && !detail.StatisticsPending && detail.NextRetryTime == null
            && detail.ProcessLease == null && detail.PushLease == null;

    private static async Task<bool> StillAcceptedAsync(AliPayCardScope scope, MallCardDistributeRecord record, long taskId)
    {
        if (!await IsCurrentRoundAsync(scope.MallID, taskId)) return false;
        var template = await RepositoryContainer.Resolve<MemberCardConfigSNSRepo>().GetAliPayProjectTemplateAsync(scope.MallID);
        if (template?.RefID != scope.TemplateID) return false;
        var latest = await RepositoryContainer.Resolve<MallCardDistributeRecordRepo>().GetAsync(t => t.ID == record.ID,
            readPreference: ReadPreference.Primary);
        if (!scope.Matches(latest) || latest.MallID != record.MallID || latest.Status != Status.Normal
            || latest.SNSType != SNSType.AliPay || latest.UserID != record.UserID || latest.OpenID != record.OpenID
            || latest.MsgID != record.MsgID || latest.RefID != record.RefID
            || latest.AliPayLastOpenAcceptedAt != record.AliPayLastOpenAcceptedAt) return false;
        var bindings = await RepositoryContainer.Resolve<UserSNSInfoRepo>().GetListAsync(t => t.MallID == record.MallID
            && t.OauthID == record.OpenID && t.SNSEnum == SNSType.AliPay && t.Status == Status.Normal,
            includeFieldExp: t => new { t.UserID }, limit: 2, readPreference: ReadPreference.Primary);
        return bindings.Count == 1 && bindings[0].UserID == record.UserID;
    }

    private static async Task<bool> IsCurrentRoundAsync(long mallId, long taskId)
    {
        var config = await RepositoryContainer.Resolve<AliPayCRMConfigRepo>().GetAsync(t => t.MallID == mallId,
            readPreference: ReadPreference.Primary);
        return config?.CardVersion == 31 && config.UpgradeStatus == (int)AliPayCardUpgradeStatus.Completed
            && config.UpgradeTaskID == taskId;
    }
}
