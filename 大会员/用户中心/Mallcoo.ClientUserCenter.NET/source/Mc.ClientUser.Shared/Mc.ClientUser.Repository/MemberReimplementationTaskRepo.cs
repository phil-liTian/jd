using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.Mall.Entity;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    public interface IMemberReimplementationStore
    {
        Task<MemberReimplementationTask> ClaimAsync(DateTime utcNow);
        Task<bool> RenewAsync(MemberReimplementationTask task, DateTime utcNow);
        Task<MemberReimplementationTask> CleanBatchAsync(MemberReimplementationTask task, int limit, CancellationToken cancellation);
        Task<List<User>> GetUsersAsync(MemberReimplementationTask task, int limit);
        Task<bool> SaveAsync(MemberReimplementationTask task, DateTime utcNow, bool release);
        Task FailAsync(MemberReimplementationTask task, DateTime utcNow);
    }

    public class MemberReimplementationTaskRepo : ClientUserBaseRepository_Mongo<MemberReimplementationTask, string>
    {
        public IMongoCollection<MemberReimplementationTask> Collection => GetCollection(ReadPreference.Primary).WithWriteConcern(WriteConcern.WMajority);

        public async Task EnsureIndexesAsync()
        {
            await Collection.Indexes.CreateManyAsync(new[]
            {
                new CreateIndexModel<MemberReimplementationTask>(Builders<MemberReimplementationTask>.IndexKeys.Ascending(t => t.MallID),
                    new CreateIndexOptions<MemberReimplementationTask> { Name = "OneActiveTaskPerMall", Unique = true,
                        PartialFilterExpression = Filter.Eq(t => t.Active, true) }),
                new CreateIndexModel<MemberReimplementationTask>(Builders<MemberReimplementationTask>.IndexKeys
                    .Ascending(t => t.Active).Ascending(t => t.UpdateTimeUtc), new CreateIndexOptions { Name = "PendingTasks" }),
                new CreateIndexModel<MemberReimplementationTask>(Builders<MemberReimplementationTask>.IndexKeys
                    .Ascending(t => t.MallID).Descending(t => t.CreateTimeUtc), new CreateIndexOptions { Name = "MallHistory" })
            });
        }

        public async Task<string> CreateAsync(MemberReimplementationTask task)
        {
            await EnsureIndexesAsync();
            try
            {
                await Collection.InsertOneAsync(task);
                return null;
            }
            catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
            {
                var existing = await Collection.Find(t => t.ID == task.ID).FirstOrDefaultAsync();
                return existing != null ? null : "该项目已有未结束的重新实施任务，请先查看任务进度";
            }
        }

        public Task<List<MemberReimplementationTask>> QueryAsync(long mallId, int page) => Collection
            .Find(t => t.MallID == mallId).SortByDescending(t => t.CreateTimeUtc).Skip((page - 1) * 20).Limit(21).ToListAsync();

        public static FilterDefinition<MemberReimplementationTask> LeaseFilter(MemberReimplementationTask task, DateTime utcNow) =>
            Builders<MemberReimplementationTask>.Filter.Where(t => t.ID == task.ID && t.Active
                && t.State == MemberReimplementationState.Running && t.LeaseToken == task.LeaseToken
                && t.LeaseUntilUtc > utcNow);

        public async Task<bool> ControlAsync(MemberReimplementationTask task, bool cancel, MemberReimplementationAction action)
        {
            var now = action.TimeUtc;
            var filter = Filter.Where(t => t.ID == task.ID && t.Active && t.LeaseUntilUtc <= now);
            if (!cancel) filter &= Filter.Where(t => t.State == MemberReimplementationState.Failed || t.State == MemberReimplementationState.Running);
            var update = Update.Set(t => t.State, cancel ? MemberReimplementationState.Cancelled : MemberReimplementationState.Pending)
                .Set(t => t.Active, !cancel).Set(t => t.UpdateTimeUtc, now).Set(t => t.LeaseToken, null)
                .Set(t => t.LeaseUntilUtc, now).Push(t => t.Actions, action);
            return (await Collection.UpdateOneAsync(filter, update)).ModifiedCount == 1;
        }
    }
}
