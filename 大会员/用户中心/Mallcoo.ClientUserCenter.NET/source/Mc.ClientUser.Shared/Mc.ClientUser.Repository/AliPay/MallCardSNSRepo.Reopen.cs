using System;
using System.Threading;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository;

public partial class MallCardSNSRepo
{
    public static FilterDefinition<MallCardSNS> FailedReopenSnapshot(MallCardSNS card, DateTime now)
        => BuildAliPayH5RetireFilter(card, now)
            & Filter.Eq(c => c.AliPayAuthAppID, card.AliPayAuthAppID)
            & Filter.Eq(c => c.AliPayISVAppID, card.AliPayISVAppID)
            & Filter.Eq(c => c.AliPayMigrationPending, true)
            & Filter.Eq(c => c.AliPayMigrationTaskID, card.AliPayMigrationTaskID)
            & Filter.Eq(c => c.AliPayRequiredTemplateID, card.AliPayRequiredTemplateID)
            & Filter.Eq(c => c.AliPayAppliedTemplateID, card.AliPayAppliedTemplateID)
            & (card.AliPaySourceVersion == 0
                ? Filter.Eq(c => c.AliPaySourceVersion, 0) | Filter.Exists(c => c.AliPaySourceVersion, false)
                : Filter.Eq(c => c.AliPaySourceVersion, card.AliPaySourceVersion))
            & Filter.Eq(c => c.AliPayCardUpdateToken, card.AliPayCardUpdateToken)
            & Filter.Eq(c => c.AliPayCardUpdateExpiresAt, card.AliPayCardUpdateExpiresAt)
            & (card.AliPayCardUpdateVersion == 0
                ? Filter.Eq(c => c.AliPayCardUpdateVersion, 0) | Filter.Exists(c => c.AliPayCardUpdateVersion, false)
                : Filter.Eq(c => c.AliPayCardUpdateVersion, card.AliPayCardUpdateVersion));

    public async Task<MallCardSNS> ReplaceFailedAliPayMigrationAsync(MallCardSNS old, MallCardSNS candidate,
        MallCardDistributeRecord receipt, Func<Task> confirmBeforeCommit)
    {
        var cards = GetCollection(ReadPreference.Primary);
        await CreateIncIDAsync(candidate);
        using var session = await cards.Database.Client.StartSessionAsync();
        var committed = await CommitReopenAsync(session, async (tx, ct) =>
        {
            if (await cards.Find(tx, AliPayRestoreBlocker(receipt)).AnyAsync(ct)) return false;
            var prior = await cards.Find(tx, t => t.MallID == old.MallID && t.UserID == old.UserID
                && t.SNSType == SNSType.AliPay && t.Status == Status.Normal && t.RefID != candidate.RefID)
                .Limit(2).Project(t => t.ID).ToListAsync(ct);
            if (prior.Count != 1 || prior[0] != old.ID) return false;
            // 新号已被占用时不修改任何关系；重复通知在没有旧关系时沿用 EnsureAliPayAsync。
            if (await cards.Find(tx, t => t.MallID == candidate.MallID && t.RefID == candidate.RefID
                && t.SNSType == SNSType.AliPay && t.Status == Status.Normal).AnyAsync(ct)) return false;
            var now = DateTime.Now;
            return (await cards.UpdateOneAsync(tx, FailedReopenSnapshot(old, now),
                Update.Set(t => t.Status, Status.Deleted).Set(t => t.UpdateTime, now), cancellationToken: ct)).ModifiedCount == 1;
        }, async (tx, ct) =>
        {
            await cards.InsertOneAsync(tx, candidate, cancellationToken: ct);
            await confirmBeforeCommit();
        });
        return committed ? candidate : null;
    }

    public static Task<bool> CommitReopenAsync(IClientSessionHandle session,
        Func<IClientSessionHandle, CancellationToken, Task<bool>> retire,
        Func<IClientSessionHandle, CancellationToken, Task> insert)
        => session.WithTransactionAsync(async (tx, ct) =>
        {
            if (!await retire(tx, ct)) return false;
            await insert(tx, ct); // 插入或持锁复核失败须抛出，回滚旧关系。
            return true;
        }, new TransactionOptions(ReadConcern.Snapshot, ReadPreference.Primary, WriteConcern.WMajority));
}
