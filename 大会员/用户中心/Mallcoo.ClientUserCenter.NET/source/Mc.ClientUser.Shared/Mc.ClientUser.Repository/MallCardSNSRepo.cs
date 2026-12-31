using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using MallCoo.Framework.MongoDB;
using Mallcoo.BzLog.RMQ;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    public partial class MallCardSNSRepo : ClientUserBaseRepository_Mongo<MallCardSNS, long>
    {
        public async Task<MallCardSNS> GetAsync(long mallId, long userId, SNSType snsType)
        {
            return await base.GetAsync(t => t.MallID == mallId && t.Status == Mall.Enum.Status.Normal && t.UserID == userId && t.SNSType == snsType, readPreference: MongoDB.Driver.ReadPreference.Primary);
        }

        public static FilterDefinition<MallCardSNS> BuildAliPayIdentityFilter(long mallId, long userId, long snsId, string refId)
            => Builders<MallCardSNS>.Filter.Where(t => t.MallID == mallId && t.UserID == userId
                && t.ID == snsId && t.SNSType == SNSType.AliPay && t.RefID == refId && t.Status == Status.Normal);

        public static FilterDefinition<MallCardSNS> BuildAliPayPendingFilter(long mallId, long afterId)
            => Builders<MallCardSNS>.Filter.Where(t => t.MallID == mallId && t.SNSType == SNSType.AliPay
                && t.Status == Status.Normal && t.AliPayMigrationPending && t.ID > afterId);

        public Task<List<MallCardSNS>> GetAliPayPendingPageAsync(long mallId, long afterId, DateTime now, int limit,
            long taskId)
            => GetListAsync(PendingCandidate(mallId, afterId, now, taskId),
                null, t => t.ID, SortType.Ascending, limit, 0, readPreference: ReadPreference.Primary);

        public static Expression<Func<MallCardSNS, bool>> PendingCandidate(long mallId, long afterId,
            DateTime now, long taskId)
            => t => t.MallID == mallId && t.SNSType == SNSType.AliPay
                && t.Status == Status.Normal && t.AliPayMigrationPending && t.ID > afterId
                && (t.AliPaySourceVersion == 0 || t.AliPaySourceVersion == 30
                    || (taskId > 0 && t.AliPayMigrationTaskID == taskId
                        && t.AliPayRequiredTemplateID != null && t.AliPayRequiredTemplateID != ""))
                && (t.AliPayMigrationTaskID == 0 || t.AliPayMigrationTaskID == taskId)
                && (t.AliPayNextCompensationTime == null || t.AliPayNextCompensationTime <= now);

        public Task<List<MallCardSNS>> GetAliPayCanceledPageAsync(long mallId, long taskId, string templateId,
            DateTime now, int limit)
            => GetListAsync(t => t.MallID == mallId && t.SNSType == SNSType.AliPay
                && t.Status == Status.Normal && t.AliPayMigrationPending
                && t.AliPayMigrationTaskID == taskId && t.AliPayRequiredTemplateID == templateId
                && (t.AliPayNextCompensationTime == null || t.AliPayNextCompensationTime <= now),
                null, t => t.ID, SortType.Ascending, limit, 0, readPreference: ReadPreference.Primary);

        public Task<List<MallCardSNS>> GetAliPayForeignPendingPageAsync(long mallId, long taskId,
            DateTime now, int limit)
            => GetListAsync(ForeignPendingCandidate(mallId, taskId, now),
                null, t => t.ID, SortType.Ascending, limit, 0, readPreference: ReadPreference.Primary);

        public static Expression<Func<MallCardSNS, bool>> ForeignPendingCandidate(long mallId, long taskId,
            DateTime now)
            => t => t.MallID == mallId && t.SNSType == SNSType.AliPay
                && t.Status == Status.Normal && t.AliPayMigrationPending
                && (t.AliPaySourceVersion == 0 || t.AliPaySourceVersion == 30)
                && t.AliPayMigrationTaskID != 0 && t.AliPayMigrationTaskID != taskId
                && (t.AliPayNextCompensationTime == null || t.AliPayNextCompensationTime <= now);

        public Task<MallCardSNS> GetAliPayIdentityAsync(long mallId, long userId, long snsId, string refId)
            => base.GetAsync(BuildAliPayIdentityFilter(mallId, userId, snsId, refId), readPreference: ReadPreference.Primary);

        public static FilterDefinition<MallCardSNS> BuildAliPayH5RetireFilter(MallCardSNS card, DateTime now)
            => BuildAliPayIdentityFilter(card.MallID, card.UserID, card.ID, card.RefID)
                & Filter.Eq(t => t.OpenID, card.OpenID) & Filter.Eq(t => t.CreateTime, card.CreateTime)
                & Filter.Eq(t => t.UpdateTime, card.UpdateTime)
                & Filter.Or(Filter.Eq(t => t.AliPayCardUpdateExpiresAt, null), Filter.Lte(t => t.AliPayCardUpdateExpiresAt, now));

        public Task<bool> RetireAliPayH5Async(MallCardSNS card) => RetireAliPayH5Async(card, false);

        public async Task<bool> RetireAliPayH5Async(MallCardSNS card, bool requireNoMigration)
        {
            var filter = BuildAliPayH5RetireFilter(card, DateTime.Now);
            if (requireNoMigration)
                filter &= Filter.Ne(t => t.AliPayMigrationPending, true)
                    & (Filter.Eq(t => t.AliPayRequiredTemplateID, null) | Filter.Eq(t => t.AliPayRequiredTemplateID, ""));
            var result = await UpdateOneAsync(filter,
                Update.Set(t => t.Status, Status.Deleted).Set(t => t.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.WMajority);
            if (result.ModifiedCount == 1) return true;
            var current = await base.GetAsync(t => t.ID == card.ID, readPreference: ReadPreference.Primary);
            return current == null || (current.Status == Status.Deleted && current.MallID == card.MallID
                && current.UserID == card.UserID && current.SNSType == SNSType.AliPay
                && current.RefID == card.RefID && current.OpenID == card.OpenID);
        }

        public static Expression<Func<MallCardSNS, bool>> AliPayRestoreBlocker(MallCardDistributeRecord record)
        {
            var hasAcceptedAt = record.AliPayLastOpenAcceptedAt.HasValue;
            var acceptedAt = record.AliPayLastOpenAcceptedAt.GetValueOrDefault();
            return t => t.MallID == record.MallID && t.UserID == record.UserID && t.SNSType == SNSType.AliPay
                && ((t.Status == Status.Deleted && t.RefID == record.MsgID
                        && (!hasAcceptedAt || t.UpdateTime >= acceptedAt))
                    || (t.Status == Status.Normal && t.RefID != record.MsgID
                        && (!hasAcceptedAt || t.CreateTime >= acceptedAt)));
        }

        public async Task<bool> CanRestoreAliPayAsync(MallCardDistributeRecord record)
            => record != null && record.Status == Status.Normal && !string.IsNullOrWhiteSpace(record.MsgID)
                && await base.GetAsync(AliPayRestoreBlocker(record), readPreference: ReadPreference.Primary) == null;

        public async Task<bool> ReserveAliPayCompensationAsync(long mallId, long userId, long snsId,
            string refId, DateTime now, DateTime nextTime)
        {
            var result = await UpdateOneAsync(BuildAliPayIdentityFilter(mallId, userId, snsId, refId)
                & Filter.Eq(t => t.AliPayMigrationPending, true)
                & Filter.Or(Filter.Eq(t => t.AliPayNextCompensationTime, null), Filter.Lte(t => t.AliPayNextCompensationTime, now)),
                Update.Set(t => t.AliPayNextCompensationTime, nextTime));
            return result.ModifiedCount == 1;
        }

        public async Task<bool> SetAliPayRequiredTemplateAsync(long mallId, long userId, long snsId,
            string refId, long taskId, string templateId)
        {
            var result = await UpdateOneAsync(BuildAliPayRequiredTemplateFilter(mallId, userId, snsId, refId,
                    taskId, templateId) & Filter.Eq(t => t.AliPayMigrationPending, true),
                Update.Set(t => t.AliPayMigrationTaskID, taskId).Set(t => t.AliPayRequiredTemplateID, templateId));
            return result.MatchedCount == 1;
        }

        public static FilterDefinition<MallCardSNS> BuildAliPayRequiredTemplateFilter(long mallId, long userId,
            long snsId, string refId, long taskId, string templateId)
            => BuildAliPayIdentityFilter(mallId, userId, snsId, refId)
                & Filter.Or(Filter.Exists(t => t.AliPayMigrationTaskID, false),
                    Filter.Eq(t => t.AliPayMigrationTaskID, 0), Filter.Eq(t => t.AliPayMigrationTaskID, taskId))
                & Filter.Or(Filter.Eq(t => t.AliPayRequiredTemplateID, null),
                    Filter.Eq(t => t.AliPayRequiredTemplateID, templateId));

        public static FilterDefinition<MallCardSNS> BuildAliPayMigrationPreserveFilter(MallCardSNS card,
            string token, string templateId, long taskId, DateTime now)
            => BuildAliPayRequiredTemplateFilter(card.MallID, card.UserID, card.ID, card.RefID, taskId, templateId)
                & Filter.Eq(t => t.AliPayCardUpdateToken, token)
                & Filter.Gt(t => t.AliPayCardUpdateExpiresAt, now)
                & Filter.Eq(t => t.AliPayCardUpdateVersion, card.AliPayCardUpdateVersion)
                & Filter.Eq(t => t.AliPayAppliedTemplateID, card.AliPayAppliedTemplateID)
                & (card.AliPayMigrationTaskID == 0
                    ? Filter.Or(Filter.Exists(t => t.AliPayMigrationTaskID, false), Filter.Eq(t => t.AliPayMigrationTaskID, 0))
                    : Filter.Eq(t => t.AliPayMigrationTaskID, card.AliPayMigrationTaskID));

        public async Task<bool> PreserveAliPayMigrationAsync(MallCardSNS card, string token, string templateId,
            long taskId, DateTime now)
        {
            if (taskId < 0 || string.IsNullOrWhiteSpace(templateId)) return false;
            var result = await UpdateOneAsync(BuildAliPayMigrationPreserveFilter(card, token, templateId, taskId, now),
                Update.Set(t => t.AliPayMigrationPending, true)
                    .Set(t => t.AliPayMigrationTaskID, taskId)
                    .Set(t => t.AliPayRequiredTemplateID, templateId)
                    .Set(t => t.AliPaySourceVersion, card.AliPaySourceVersion)
                    .Set(t => t.AliPayNextCompensationTime, now.AddMinutes(5)));
            return result.MatchedCount == 1;
        }

        public async Task<bool> DeferAliPayForeignRoundAsync(long mallId, long userId, long snsId,
            string refId, long oldTaskId, string oldTemplateId, DateTime nextTime)
        {
            var result = await UpdateOneAsync(BuildForeignRoundDeferFilter(mallId, userId, snsId,
                    refId, oldTaskId, oldTemplateId),
                Update.Set(t => t.AliPayNextCompensationTime, nextTime));
            return result.MatchedCount == 1;
        }

        public static FilterDefinition<MallCardSNS> BuildForeignRoundDeferFilter(long mallId, long userId,
            long snsId, string refId, long oldTaskId, string oldTemplateId)
            => BuildAliPayIdentityFilter(mallId, userId, snsId, refId)
                    & Filter.Eq(t => t.AliPayMigrationTaskID, oldTaskId)
                    & Filter.Eq(t => t.AliPayRequiredTemplateID, oldTemplateId)
                    & Filter.Eq(t => t.AliPayMigrationPending, true);

        public async Task<bool> ResetAliPayForeignRoundAsync(long mallId, long userId, long snsId,
            string refId, long oldTaskId, string oldTemplateId, DateTime now)
        {
            var result = await UpdateOneAsync(BuildAliPayIdentityFilter(mallId, userId, snsId, refId)
                    & Filter.Eq(t => t.AliPayMigrationTaskID, oldTaskId)
                    & Filter.Eq(t => t.AliPayRequiredTemplateID, oldTemplateId)
                    & Filter.Eq(t => t.AliPayMigrationPending, true)
                    & Filter.Or(Filter.Eq(t => t.AliPayCardUpdateToken, null),
                        Filter.Eq(t => t.AliPayCardUpdateToken, ""),
                        Filter.Lte(t => t.AliPayCardUpdateExpiresAt, now)),
                Update.Set(t => t.AliPayMigrationTaskID, 0L)
                    .Set(t => t.AliPayRequiredTemplateID, (string)null)
                    .Set(t => t.AliPayNextCompensationTime, (DateTime?)null));
            return result.MatchedCount == 1;
        }

        public Task<bool> ClearAliPayPendingAsync(long mallId, long userId, long snsId,
            string refId, long taskId, string templateId)
            => UpdatePendingAsync(BuildAliPayPendingClearFilter(mallId, userId, snsId, refId, taskId, templateId),
                Update.Set(t => t.AliPayMigrationPending, false).Set(t => t.AliPayRequiredTemplateID, (string)null));

        public Task<bool> ClearUnboundAppliedPendingAsync(long mallId, long userId, long snsId,
            string refId, long oldTaskId, string templateId)
            => UpdatePendingAsync(BuildUnboundAppliedPendingClearFilter(mallId, userId, snsId, refId, oldTaskId, templateId),
                Update.Set(t => t.AliPayMigrationPending, false));

        public static FilterDefinition<MallCardSNS> BuildUnboundAppliedPendingClearFilter(long mallId,
            long userId, long snsId, string refId, long oldTaskId, string templateId)
            => BuildAliPayIdentityFilter(mallId, userId, snsId, refId)
                & Builders<MallCardSNS>.Filter.Eq(t => t.AliPayMigrationTaskID, oldTaskId)
                & Builders<MallCardSNS>.Filter.Eq(t => t.AliPayRequiredTemplateID, null)
                & Builders<MallCardSNS>.Filter.Eq(t => t.AliPayAppliedTemplateID, templateId)
                & Builders<MallCardSNS>.Filter.Eq(t => t.AliPayMigrationPending, true);

        public static FilterDefinition<MallCardSNS> BuildAliPayPendingClearFilter(long mallId, long userId,
            long snsId, string refId, long taskId, string templateId)
            => BuildAliPayIdentityFilter(mallId, userId, snsId, refId)
                & Builders<MallCardSNS>.Filter.Eq(t => t.AliPayAppliedTemplateID, templateId)
                & Builders<MallCardSNS>.Filter.Eq(t => t.AliPayMigrationTaskID, taskId)
                & Builders<MallCardSNS>.Filter.Eq(t => t.AliPayRequiredTemplateID, templateId);

        public Task<bool> CancelAliPayPendingAsync(long mallId, long userId, long snsId,
            string refId, long taskId, string templateId, DateTime now)
            => UpdatePendingAsync(BuildAliPayIdentityFilter(mallId, userId, snsId, refId)
                & Filter.Eq(t => t.AliPayMigrationTaskID, taskId)
                & Filter.Eq(t => t.AliPayRequiredTemplateID, templateId)
                & Filter.Eq(t => t.AliPayMigrationPending, true)
                & Filter.Ne(t => t.AliPayAppliedTemplateID, templateId)
                & Filter.Or(Filter.Eq(t => t.AliPayCardUpdateToken, null),
                    Filter.Eq(t => t.AliPayCardUpdateToken, ""),
                    Filter.Lte(t => t.AliPayCardUpdateExpiresAt, now)),
                Update.Set(t => t.AliPayMigrationPending, false)
                    .Set(t => t.AliPayRequiredTemplateID, (string)null)
                    .Set(t => t.AliPayMigrationTaskID, 0L));

        private async Task<bool> UpdatePendingAsync(FilterDefinition<MallCardSNS> filter, UpdateDefinition<MallCardSNS> update)
        {
            var result = await UpdateOneAsync(filter, update);
            return result.ModifiedCount == 1;
        }

        public Task<MallCardSNS> AcquireAliPayUpdateAsync(long mallId, long userId, long snsId, string refId, string token, DateTime now)
            => FindOneAndUpdateAsync(BuildAliPayIdentityFilter(mallId, userId, snsId, refId)
                    & Filter.Or(Filter.Eq(t => t.AliPayCardUpdateToken, null), Filter.Eq(t => t.AliPayCardUpdateToken, ""), Filter.Lt(t => t.AliPayCardUpdateExpiresAt, now)),
                Update.Set(t => t.AliPayCardUpdateToken, token)
                    .Set(t => t.AliPayCardUpdateExpiresAt, now.AddMinutes(15))
                    .Inc(t => t.AliPayCardUpdateVersion, 1));

        public Task<bool> RenewAliPayUpdateAsync(long mallId, long userId, long snsId, string refId, string token, DateTime now)
            => UpdateAliPayLeaseAsync(mallId, userId, snsId, refId, token, now,
                Update.Set(t => t.AliPayCardUpdateExpiresAt, now.AddMinutes(15)));

        public static FilterDefinition<MallCardSNS> BuildAliPayRoutineConfirmFilter(long mallId, long userId,
            long snsId, string refId, string token, string expectedTemplateId, DateTime now)
            => BuildAliPayIdentityFilter(mallId, userId, snsId, refId)
                & Builders<MallCardSNS>.Filter.Eq(t => t.AliPayCardUpdateToken, token)
                & Builders<MallCardSNS>.Filter.Gt(t => t.AliPayCardUpdateExpiresAt, now)
                & Builders<MallCardSNS>.Filter.Eq(t => t.AliPayAppliedTemplateID, expectedTemplateId);

        public async Task<bool> ConfirmAliPayRoutineUpdateAsync(long mallId, long userId, long snsId, string refId,
            string token, string expectedTemplateId, string templateId, DateTime now)
        {
            var result = await UpdateOneAsync(BuildAliPayRoutineConfirmFilter(mallId, userId, snsId,
                    refId, token, expectedTemplateId, now),
                Update.Set(t => t.AliPayAppliedTemplateID, templateId));
            return result.MatchedCount == 1;
        }

        public async Task<bool> ConfirmAliPayUpdateAsync(long mallId, long userId, long snsId, string refId,
            string token, string templateId, long taskId, DateTime now)
        {
            var lease = BuildAliPayIdentityFilter(mallId, userId, snsId, refId)
                & Filter.Eq(t => t.AliPayCardUpdateToken, token)
                & Filter.Gt(t => t.AliPayCardUpdateExpiresAt, now);
            var matched = await UpdateOneAsync(lease
                    & Filter.Eq(t => t.AliPayMigrationTaskID, taskId)
                    & Filter.Eq(t => t.AliPayRequiredTemplateID, templateId),
                Update.Set(t => t.AliPayAppliedTemplateID, templateId)
                    .Set(t => t.AliPayMigrationPending, false)
                    .Set(t => t.AliPayRequiredTemplateID, (string)null)
                    .Set(t => t.AliPayCardUpdateToken, (string)null)
                    .Set(t => t.AliPayCardUpdateExpiresAt, (DateTime?)null));
            if (matched.MatchedCount == 1) return true;
            var preserved = await UpdateOneAsync(lease,
                Update.Set(t => t.AliPayAppliedTemplateID, templateId)
                    .Set(t => t.AliPayCardUpdateToken, (string)null)
                    .Set(t => t.AliPayCardUpdateExpiresAt, (DateTime?)null));
            return preserved.MatchedCount == 1;
        }

        public Task<bool> ReleaseAliPayUpdateAsync(long mallId, long userId, long snsId, string refId, string token)
            => UpdateAliPayLeaseAsync(mallId, userId, snsId, refId, token, null,
                Update.Set(t => t.AliPayCardUpdateToken, (string)null).Set(t => t.AliPayCardUpdateExpiresAt, (DateTime?)null));

        private async Task<bool> UpdateAliPayLeaseAsync(long mallId, long userId, long snsId, string refId,
            string token, DateTime? now, UpdateDefinition<MallCardSNS> update)
        {
            var result = await UpdateOneAsync(BuildAliPayIdentityFilter(mallId, userId, snsId, refId)
                & Filter.Eq(t => t.AliPayCardUpdateToken, token)
                & (now.HasValue ? Filter.Gt(t => t.AliPayCardUpdateExpiresAt, now.Value) : Filter.Empty), update);
            return result.ModifiedCount == 1;
        }

        public async Task<List<MallCardSNS>> GetAliPayNormalPageAsync(long mallId, long afterId, int limit)
        {
            return await GetListAsync(
                t => t.MallID == mallId && t.SNSType == SNSType.AliPay && t.Status == Status.Normal && t.ID > afterId,
                null,
                t => t.ID,
                SortType.Ascending,
                limit,
                0,
                readPreference: ReadPreference.Primary);
        }

        private static readonly ConcurrentDictionary<string, SemaphoreSlim> EnsureLocks = new ConcurrentDictionary<string, SemaphoreSlim>();

        public async Task<MallCardSNS> EnsureAliPayAsync(MallCardSNS candidate)
        {
            if (candidate == null)
            {
                return null;
            }

            // 进程内锁只减少竞争；跨实例唯一性由 uq_mall_alipay_normal_card_ref 索引保证。
            var key = candidate.MallID + ":" + candidate.RefID;
            var gate = EnsureLocks.GetOrAdd(key, _ => new SemaphoreSlim(1, 1));
            await gate.WaitAsync();
            try
            {
                var existing = await GetAliPayByRefAsync(candidate.MallID, candidate.RefID);
                if (existing != null)
                {
                    return existing;
                }

                try
                {
                    await InsertAsync(candidate, writeConcern: WriteConcern.WMajority);
                    return candidate;
                }
                catch (Exception ex)
                {
                    RabbitMQClient.RecordLocalLog(
                        "MallCardSNS 写入支付宝会员卡关系失败，重读主库。MallID=" + candidate.MallID + " RefID=" + candidate.RefID,
                        ex,
                        candidate);
                    return await GetAliPayByRefAsync(candidate.MallID, candidate.RefID);
                }
            }
            finally
            {
                gate.Release();
            }
        }

        private async Task<MallCardSNS> GetAliPayByRefAsync(long mallId, string refId)
        {
            var list = await GetListAsync(
                t => t.MallID == mallId && t.SNSType == SNSType.AliPay && t.Status == Status.Normal && t.RefID == refId,
                null,
                t => t.ID,
                SortType.Ascending,
                2,
                0,
                readPreference: ReadPreference.Primary);
            if (list == null || list.Count == 0)
            {
                return null;
            }
            if (list.Count > 1)
            {
                RabbitMQClient.RecordLocalLog(
                    "MallCardSNS 存在重复支付宝会员卡关系，使用最小ID。MallID=" + mallId
                        + " RefID=" + refId
                        + " IDs=" + string.Join(",", list.Select(t => t.ID)),
                    null,
                    null);
            }
            return list[0];
        }
    }
}
