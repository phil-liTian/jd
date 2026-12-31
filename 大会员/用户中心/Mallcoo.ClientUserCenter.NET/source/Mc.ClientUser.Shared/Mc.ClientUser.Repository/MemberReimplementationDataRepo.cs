using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.WinXin;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using Repository.IEntity;

namespace Mc.ClientUser.Repository
{
    public class MemberReimplementationDataRepo : IMemberReimplementationStore
    {
        private readonly MemberReimplementationTaskRepo tasks;
        private IMongoCollection<MemberReimplementationTask> Jobs => tasks.Collection;
        public MemberReimplementationDataRepo() : this(new MemberReimplementationTaskRepo()) { }
        public MemberReimplementationDataRepo(MemberReimplementationTaskRepo tasks) { this.tasks = tasks; }
        private IMongoCollection<T> Collection<T>() => typeof(T) == typeof(User)
            ? (IMongoCollection<T>)(object)RepositoryContainer.Resolve<UserRepo>().GetCollection(ReadPreference.Primary)
            : Jobs.Database.GetCollection<T>(typeof(T).Name).WithReadPreference(ReadPreference.Primary);

        public static FilterDefinition<WxMemberCardConfig> WechatConfigFilter(long mallId) =>
            Builders<WxMemberCardConfig>.Filter.Where(t => t.MallID == mallId && t.Status != Status.Deleted);
        public static FilterDefinition<UserSNSInfo> WechatUsersFilter(long mallId) =>
            Builders<UserSNSInfo>.Filter.Where(t => t.MallID == mallId && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);
        public static FilterDefinition<WXOpenidAndMimi> WechatOpenidFilter(long mallId) =>
            Builders<WXOpenidAndMimi>.Filter.Where(t => t.MallID == mallId && t.Status == Status.Normal);
        public static FilterDefinition<MemberCardConfigSNS> AlipayConfigFilter(long mallId) =>
            Builders<MemberCardConfigSNS>.Filter.Where(t => t.MallID == mallId && t.SNSType == SNSType.AliPay);
        public static FilterDefinition<MallCardSNS> AlipayCardsFilter(long mallId) =>
            Builders<MallCardSNS>.Filter.Where(t => t.MallID == mallId && t.SNSType == SNSType.AliPay);
        public static FilterDefinition<User> UsersFilter(long mallId, long afterId, long upperId) =>
            Builders<User>.Filter.Where(t => t.MallID == mallId && t.ID > afterId && t.ID <= upperId);

        public async Task CaptureAsync(MemberReimplementationTask task)
        {
            if (task.Operation == MemberReimplementationOperation.WechatConfig)
                await CaptureAsync(task, 0, WechatConfigFilter(task.MallID));
            else if (task.Operation == MemberReimplementationOperation.WechatUsers)
            {
                await CaptureAsync(task, 0, WechatUsersFilter(task.MallID));
                await CaptureAsync(task, 1, WechatOpenidFilter(task.MallID));
            }
            else if (task.Operation == MemberReimplementationOperation.Alipay)
            {
                await CaptureAsync(task, 0, AlipayConfigFilter(task.MallID));
                await CaptureAsync(task, 1, AlipayCardsFilter(task.MallID));
            }
            else throw new ArgumentOutOfRangeException(nameof(task.Operation));
            await CaptureAsync(task, 2, Builders<User>.Filter.Eq(t => t.MallID, task.MallID));
        }

        private async Task CaptureAsync<T>(MemberReimplementationTask task, int phase, FilterDefinition<T> filter) where T : IEntity<long>
        {
            var collection = Collection<T>();
            var upper = await collection.Find(filter, new FindOptions { MaxTime = TimeSpan.FromSeconds(10) })
                .SortByDescending(t => t.ID).Limit(1).Project(t => t.ID).FirstOrDefaultAsync();
            task.UpperIDs[phase] = upper;
            task.EstimatedCounts[phase] = upper == 0 ? 0 : await collection.CountDocumentsAsync(filter & Builders<T>.Filter.Lte(t => t.ID, upper),
                new CountOptions { MaxTime = TimeSpan.FromSeconds(10) });
        }

        public Task<MemberReimplementationTask> ClaimAsync(DateTime utcNow)
        {
            var filter = Builders<MemberReimplementationTask>.Filter.Where(t => t.Active
                && (t.State == MemberReimplementationState.Pending || t.State == MemberReimplementationState.Running)
                && t.LeaseUntilUtc <= utcNow);
            var update = Builders<MemberReimplementationTask>.Update.Set(t => t.State, MemberReimplementationState.Running)
                .Set(t => t.LeaseToken, Guid.NewGuid().ToString("N")).Set(t => t.LeaseUntilUtc, utcNow.AddMinutes(2))
                .Set(t => t.UpdateTimeUtc, utcNow);
            return Jobs.FindOneAndUpdateAsync(filter, update, new FindOneAndUpdateOptions<MemberReimplementationTask>
            {
                ReturnDocument = ReturnDocument.After, Sort = Builders<MemberReimplementationTask>.Sort.Ascending(t => t.UpdateTimeUtc)
            });
        }

        public async Task<bool> RenewAsync(MemberReimplementationTask task, DateTime utcNow) =>
            (await Jobs.UpdateOneAsync(MemberReimplementationTaskRepo.LeaseFilter(task, utcNow),
                Builders<MemberReimplementationTask>.Update.Set(t => t.LeaseUntilUtc, utcNow.AddMinutes(2)))).MatchedCount == 1;

        public async Task<MemberReimplementationTask> CleanBatchAsync(MemberReimplementationTask task, int limit, CancellationToken cancellation)
        {
            if (limit < 1 || limit > 100) throw new ArgumentOutOfRangeException(nameof(limit));
            using var session = await Jobs.Database.Client.StartSessionAsync(cancellationToken: cancellation);
            return await session.WithTransactionAsync(async (transaction, token) =>
            {
                var current = await Jobs.Find(transaction, MemberReimplementationTaskRepo.LeaseFilter(task, DateTime.UtcNow)).FirstOrDefaultAsync(token);
                if (current == null) throw new InvalidOperationException("任务租约已失效");
                var phase = current.Phase;
                long changed;
                if (current.Operation == MemberReimplementationOperation.WechatConfig && phase == 0)
                    changed = await CleanAsync(transaction, current, WechatConfigFilter(current.MallID), limit, token,
                        Builders<WxMemberCardConfig>.Update.Set(t => t.Status, Status.Deleted)
                            .Set(t => t.UpdatorID, current.OperatorID).Set(t => t.UpdateTime, DateTime.Now));
                else if (current.Operation == MemberReimplementationOperation.WechatUsers && phase == 0)
                    changed = await CleanAsync(transaction, current, WechatUsersFilter(current.MallID), limit, token);
                else if (current.Operation == MemberReimplementationOperation.WechatUsers && phase == 1)
                    changed = await CleanAsync(transaction, current, WechatOpenidFilter(current.MallID), limit, token);
                else if (current.Operation == MemberReimplementationOperation.Alipay && phase == 0)
                    changed = await CleanAsync(transaction, current, AlipayConfigFilter(current.MallID), limit, token);
                else if (current.Operation == MemberReimplementationOperation.Alipay && phase == 1)
                    changed = await CleanAsync(transaction, current, AlipayCardsFilter(current.MallID), limit, token);
                else throw new InvalidOperationException("清理阶段不正确");
                current.CleanedCounts[phase] += changed;
                if (changed == 0) current.Phase = current.Operation == MemberReimplementationOperation.WechatConfig ? 2 : phase + 1;
                current.UpdateTimeUtc = DateTime.UtcNow;
                current.LeaseUntilUtc = current.UpdateTimeUtc.AddMinutes(2);
                var saved = await Jobs.ReplaceOneAsync(transaction, MemberReimplementationTaskRepo.LeaseFilter(task, DateTime.UtcNow), current,
                    cancellationToken: token);
                if (saved.MatchedCount != 1) throw new InvalidOperationException("任务租约已改变，清理批次已回滚");
                return current;
            }, new TransactionOptions(ReadConcern.Snapshot, ReadPreference.Primary, WriteConcern.WMajority), cancellation);
        }

        private async Task<long> CleanAsync<T>(IClientSessionHandle session, MemberReimplementationTask task, FilterDefinition<T> filter,
            int limit, CancellationToken cancellation, UpdateDefinition<T> update = null) where T : IEntity<long>
        {
            var collection = Collection<T>();
            filter &= Builders<T>.Filter.Lte(t => t.ID, task.UpperIDs[task.Phase]);
            var rows = await collection.Find(session, filter).SortBy(t => t.ID).Limit(limit)
                .Project(t => t.ID).ToListAsync(cancellation);
            if (rows.Count == 0) return 0;
            filter &= Builders<T>.Filter.In(t => t.ID, rows);
            return update == null
                ? (await collection.DeleteManyAsync(session, filter, cancellationToken: cancellation)).DeletedCount
                : (await collection.UpdateManyAsync(session, filter, update, cancellationToken: cancellation)).ModifiedCount;
        }

        public Task<List<User>> GetUsersAsync(MemberReimplementationTask task, int limit) => Collection<User>()
            .Find(UsersFilter(task.MallID, task.UserCursor, task.UpperIDs[2])).SortBy(t => t.ID).Limit(limit)
            .Project(t => new User { ID = t.ID, Token = t.Token }).ToListAsync();

        public async Task<bool> SaveAsync(MemberReimplementationTask task, DateTime utcNow, bool release)
        {
            var filter = Builders<MemberReimplementationTask>.Filter.Where(t => t.ID == task.ID && t.Active
                && t.State == MemberReimplementationState.Running && t.LeaseToken == task.LeaseToken && t.LeaseUntilUtc > utcNow);
            task.UpdateTimeUtc = utcNow;
            task.LeaseUntilUtc = release ? utcNow : utcNow.AddMinutes(2);
            return (await Jobs.ReplaceOneAsync(filter, task)).MatchedCount == 1;
        }

        public async Task FailAsync(MemberReimplementationTask task, DateTime utcNow)
        {
            await Jobs.UpdateOneAsync(Builders<MemberReimplementationTask>.Filter.Where(t => t.ID == task.ID && t.Active
                && t.State == MemberReimplementationState.Running && t.LeaseToken == task.LeaseToken && t.LeaseUntilUtc > utcNow),
                Builders<MemberReimplementationTask>.Update.Set(t => t.State, MemberReimplementationState.Failed)
                    .Set(t => t.LastError, "批次执行失败，请联系研发按任务ID检查日志后继续；已完成批次保留")
                    .Set(t => t.UpdateTimeUtc, utcNow).Set(t => t.LeaseUntilUtc, utcNow));
        }
    }
}
