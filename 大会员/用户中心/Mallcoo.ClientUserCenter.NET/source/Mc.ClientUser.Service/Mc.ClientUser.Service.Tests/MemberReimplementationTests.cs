using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.TaskService;
using Mc.Mall.Entity;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Xunit;

namespace Mc.ClientUser.Service.Tests;

public class MemberReimplementationTests
{
    private static readonly DateTime TestTime = new(2026, 11, 6, 14, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Cleanup_filters_match_requested_collections_without_broadening_channel_or_status()
    {
        Assert.Equal(BsonDocument.Parse("{MallID:10435,Status:1,SNSEnum:3}"), Render(MemberReimplementationDataRepo.WechatUsersFilter(10435)));
        Assert.Equal(BsonDocument.Parse("{MallID:10435,Status:1}"), Render(MemberReimplementationDataRepo.WechatOpenidFilter(10435)));
        Assert.Equal(BsonDocument.Parse("{MallID:10435,SNSType:6}"), Render(MemberReimplementationDataRepo.AlipayConfigFilter(10435)));
        Assert.Equal(BsonDocument.Parse("{MallID:10435,SNSType:6}"), Render(MemberReimplementationDataRepo.AlipayCardsFilter(10435)));
        var config = Render(MemberReimplementationDataRepo.WechatConfigFilter(10435));
        Assert.Equal(10435, config["MallID"].ToInt64());
        Assert.Equal((int)Mc.Mall.Enum.Status.Deleted, config["Status"]["$ne"].ToInt32());
        var users = Render(MemberReimplementationDataRepo.UsersFilter(10435, 20, 100));
        Assert.Equal(BsonDocument.Parse("{MallID:10435,_id:{$gt:20,$lte:100}}"), users);
        Assert.False(users.Contains("Status"));
    }

    [Fact]
    public void Cleanup_lease_fences_task_token_state_and_lease_deadline()
    {
        var task = NewTask();
        var filter = Render(MemberReimplementationTaskRepo.LeaseFilter(task, TestTime));
        Assert.Equal(task.ID, filter["_id"].AsString);
        Assert.Equal(task.LeaseToken, filter["LeaseToken"].AsString);
        Assert.True(filter["Active"].AsBoolean);
        Assert.Equal((int)MemberReimplementationState.Running, filter["State"].ToInt32());
        Assert.Equal(TestTime, filter["LeaseUntilUtc"]["$gt"].ToUniversalTime());
        Assert.False(filter.Contains("RunUntilUtc"));
    }

    [Fact]
    public async Task Invalid_batch_sizes_do_not_claim_tasks()
    {
        var store = new Store();
        var executor = new MemberReimplementationExecutor(store, _ => throw new Exception(), () => TestTime);
        Assert.Equal(-1, (await executor.ExecuteAsync(101)).Code);
        Assert.Equal(-1, (await executor.ExecuteAsync(0)).Code);
        Assert.Equal(0, store.Claims);
    }

    [Fact]
    public async Task Execution_can_start_at_any_time()
    {
        var store = new Store();
        var executor = new MemberReimplementationExecutor(store, _ => throw new Exception(),
            () => new DateTime(2026, 11, 6, 3, 0, 0, DateTimeKind.Utc));
        Assert.Equal(1, (await executor.ExecuteAsync(100)).Code);
        Assert.Equal(1, store.Claims);
        Assert.Equal(1, store.Cleans);
    }

    [Fact]
    public async Task Lost_lease_prevents_cleaning_and_logout()
    {
        var store = new Store { Renew = false };
        Assert.Equal(-1, (await new MemberReimplementationExecutor(store, _ => throw new Exception(), () => TestTime).ExecuteAsync(100)).Code);
        Assert.Equal(0, store.Cleans);
        Assert.Equal(0, store.UserReads);
    }

    [Fact]
    public async Task Clean_phase_executes_only_one_bounded_batch_and_releases_the_lease()
    {
        var store = new Store();
        var calls = 0;
        await new MemberReimplementationExecutor(store, _ => { calls++; return Task.FromResult(new ResponseModel()); }, () => TestTime).ExecuteAsync(25);
        Assert.Equal(1, store.Cleans);
        Assert.Equal(25, store.LastLimit);
        Assert.Equal(0, calls);
        Assert.True(store.Released);
    }

    [Fact]
    public async Task Logout_counts_return_errors_exceptions_empty_tokens_and_continues_to_later_users()
    {
        var store = new Store { Task = NewTask(2), Users = new()
        {
            new() { ID = 1, Token = "ok" }, new() { ID = 2, Token = "bad" },
            new() { ID = 3, Token = "throw" }, new() { ID = 4 }, new() { ID = 5, Token = "ok" }
        } };
        var calls = new List<string>();
        var executor = new MemberReimplementationExecutor(store, token =>
        {
            calls.Add(token);
            if (token == "throw") throw new InvalidOperationException("sensitive token must not be persisted");
            return Task.FromResult(new ResponseModel { Code = token == "ok" ? 1 : -1 });
        }, () => TestTime);
        await executor.ExecuteAsync(100);
        Assert.Equal(5, store.Task.UserCursor);
        Assert.Equal(5, store.Task.UsersProcessed);
        Assert.Equal(2, store.Task.LogoutSucceeded);
        Assert.Equal(2, store.Task.LogoutFailed);
        Assert.Equal(1, store.Task.EmptyTokens);
        Assert.Equal(new long[] { 2, 3 }, store.Task.FailedUserSamples);
        Assert.Equal(4, calls.Count);
        Assert.Null(store.Task.LastError);
        store.Users.Clear();
        await executor.ExecuteAsync(100);
        Assert.Equal(MemberReimplementationState.CompletedWithErrors, store.Task.State);
        Assert.False(store.Task.Active);
    }

    [Fact]
    public async Task Execution_continues_across_midnight_without_time_window()
    {
        var now = new DateTime(2026, 11, 6, 15, 59, 59, DateTimeKind.Utc);
        var store = new Store { Task = NewTask(2), Users = new() { new() { ID = 1, Token = "a" }, new() { ID = 2, Token = "b" } } };
        var calls = 0;
        await new MemberReimplementationExecutor(store, _ =>
        {
            calls++; now = now.AddSeconds(2); return Task.FromResult(new ResponseModel { Code = 1 });
        }, () => now).ExecuteAsync(100);
        Assert.Equal(2, calls);
        Assert.Equal(2, store.Task.UserCursor);
        Assert.True(store.Task.Active);
        Assert.True(store.Released);
    }

    [Fact]
    public async Task Failed_checkpoint_stops_before_next_logout()
    {
        var store = new Store { Task = NewTask(2), SaveResult = false, Users = new() { new() { ID = 1, Token = "a" }, new() { ID = 2, Token = "b" } } };
        var calls = 0;
        await new MemberReimplementationExecutor(store, _ => { calls++; return Task.FromResult(new ResponseModel { Code = 1 }); }, () => TestTime).ExecuteAsync(100);
        Assert.Equal(1, calls);
        Assert.False(store.Released);
    }

    [Fact]
    public async Task Ambiguous_cleanup_failure_records_failure_without_overwriting_committed_checkpoint()
    {
        var store = new Store { ThrowClean = true };
        await new MemberReimplementationExecutor(store, _ => throw new Exception(), () => TestTime).ExecuteAsync(100);
        Assert.Equal(1, store.Failures);
        Assert.Equal(0, store.Saves);
    }

    private static BsonDocument Render<T>(FilterDefinition<T> filter) => filter.Render(BsonSerializer.SerializerRegistry.GetSerializer<T>(), BsonSerializer.SerializerRegistry);
    private static MemberReimplementationTask NewTask(int phase = 0) => new()
    {
        ID = "task", MallID = 10435, Operation = MemberReimplementationOperation.WechatUsers,
        State = MemberReimplementationState.Running, Active = true, LeaseToken = "lease", Phase = phase,
        LeaseUntilUtc = TestTime.AddMinutes(2), UpperIDs = new long[] { 100, 100, 100 }
    };

    private sealed class Store : IMemberReimplementationStore
    {
        public MemberReimplementationTask Task = NewTask();
        public List<User> Users = new();
        public bool Renew = true, SaveResult = true, Released, ThrowClean;
        public int Claims, Cleans, UserReads, LastLimit, Saves, Failures;
        public Task<MemberReimplementationTask> ClaimAsync(DateTime now) { Claims++; return System.Threading.Tasks.Task.FromResult(Task); }
        public Task<bool> RenewAsync(MemberReimplementationTask task, DateTime now) => System.Threading.Tasks.Task.FromResult(Renew);
        public Task<MemberReimplementationTask> CleanBatchAsync(MemberReimplementationTask task, int limit, CancellationToken cancellation)
        {
            Cleans++; LastLimit = limit;
            if (ThrowClean) throw new InvalidOperationException();
            return System.Threading.Tasks.Task.FromResult(task);
        }
        public Task<List<User>> GetUsersAsync(MemberReimplementationTask task, int limit) { UserReads++; return System.Threading.Tasks.Task.FromResult(Users); }
        public Task<bool> SaveAsync(MemberReimplementationTask task, DateTime now, bool release)
        {
            Saves++; Released = release; return System.Threading.Tasks.Task.FromResult(SaveResult);
        }
        public Task FailAsync(MemberReimplementationTask task, DateTime now) { Failures++; return System.Threading.Tasks.Task.CompletedTask; }
    }
}
