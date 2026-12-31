using System.Reflection;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business.AliPay;
using Mc.ClientUser.Repository.AliPay;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.TaskService;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Xunit;

namespace Mc.ClientUser.Integration.Tests.AliPay;

public class AliPayUpgradeManualSkipFlowTests
{
    [Theory]
    [InlineData(21)]
    [InlineData(22)]
    public async Task SkipFromMpSettlesOneReceiptAndRetainsStatusUntilExplicitResume(int status)
    {
        var flow = new Flow(status);
        Assert.Null(await flow.SkipAsync("  人工确认不再升级此卡  "));
        var operation = Assert.Single(flow.Detail.ManualOperations);
        Assert.Equal("人工确认不再升级此卡", operation.Reason);
        Assert.Equal("原改卡失败", operation.Error);
        Assert.Equal(9, operation.OperatorID);
        Assert.Null(flow.Detail.RemoteAttemptCount);
        Assert.Equal(30, flow.Config.CardVersion);
        Assert.Equal(status, flow.Parent.Status);
        Assert.Empty(flow.Logs);
        Assert.Equal(1, flow.Parent.FailCount);

        Assert.Contains("已人工跳过", await flow.SkipAsync("再次提交"));
        await flow.Service.MaintainAsync();
        await flow.Service.MaintainAsync();
        Assert.Equal(status, flow.Parent.Status);
        Assert.Equal(30, flow.Config.CardVersion);
        AssertSettled(flow);
        Assert.Equal(operation.LogID, Assert.Single(flow.Logs).Key);
        Assert.Equal(operation.Time, flow.Logs[operation.LogID].CreateTime);
        Assert.Equal("operator", flow.Logs[operation.LogID].Operator);
        Assert.Equal(0, flow.Remote.Preparations);

        flow.Parent.Status = 20;
        flow.Config.UpgradeStatus = 20;
        await flow.Service.MaintainAsync();
        Assert.Equal(30, flow.Parent.Status);
        Assert.Equal(31, flow.Config.CardVersion);
        Assert.Equal(1, flow.Remote.Preparations);
        Assert.Equal(0, flow.Remote.Executions);
        Assert.Single(flow.Detail.ManualOperations);
        AssertSettled(flow);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task InterruptedLogOrAcknowledgmentRetainsReceiptAndReplaysWithoutDoubleCounts(bool afterLog)
    {
        var flow = new Flow(20) { FailLogOnce = !afterLog, FailPullOnce = afterLog };
        Assert.Null(await flow.SkipAsync("确认跳过"));
        var operation = Assert.Single(flow.Detail.ManualOperations);
        await flow.Service.MaintainAsync();
        Assert.Equal(20, flow.Parent.Status);
        Assert.Equal(30, flow.Config.CardVersion);
        Assert.Equal(0, flow.Parent.FailCount);
        Assert.Equal(1, flow.Parent.SkippedCount);
        Assert.True(flow.Parent.StatisticsBatch.Applied);
        Assert.True(flow.Detail.StatisticsPending);
        Assert.Single(flow.Detail.PendingStatistics);
        Assert.Equal(afterLog ? 1 : 0, flow.Logs.Count);
        Assert.Equal(0, flow.Remote.Preparations);

        await flow.Service.MaintainAsync();
        await flow.Service.MaintainAsync();
        AssertSettled(flow);
        Assert.Single(flow.Logs);
        Assert.Equal(operation.ID, flow.Logs[operation.LogID].ManualOperationID);
        Assert.Equal(31, flow.Config.CardVersion);
        Assert.Equal(30, flow.Parent.Status);
        Assert.Equal(1, flow.Remote.Preparations);
        Assert.Equal(0, flow.Remote.Executions);
    }

    private static void AssertSettled(Flow flow)
    {
        Assert.Equal(0, flow.Parent.FailCount);
        Assert.Equal(1, flow.Parent.SkippedCount);
        Assert.Equal(0, flow.Parent.SuccessCount);
        Assert.Equal(1, flow.Parent.ProcessedCount);
        Assert.Equal(1, flow.Parent.GeneratedCount);
        Assert.Equal(1, flow.Parent.PushedCount);
        Assert.Equal(4, flow.Parent.FailureAttemptCount);
        Assert.Equal(1, flow.Applications);
        Assert.Null(flow.Parent.StatisticsBatch);
        Assert.False(flow.Detail.StatisticsPending);
        Assert.Empty(flow.Detail.PendingStatistics);
    }

    private sealed class Flow
    {
        public readonly DateTime Now = new(2026, 11, 2, 12, 0, 0, DateTimeKind.Local);
        public AliPayCardUpgradeTask Parent;
        public AliPayCRMConfig Config;
        public AliPayCardUpgradeDetail Detail = new()
        {
            ID = 11, TaskID = 7, MallID = 10008, UserID = 123, RefID = "card-ref",
            TargetTemplateID = "target-31", ProcessState = ProcessState.Fail, Outcome = "Failed",
            ReceiptSequence = 2, LastError = "原改卡失败", RemoteAttemptCount = null
        };
        public readonly Dictionary<long, AliPayCardUpgradeLog> Logs = new();
        public readonly RemoteStub Remote = new();
        public readonly AliPayCardUpgradeTspService Service;
        private readonly AliPayCardUpgradeManualSkipBusiness business;
        public bool FailLogOnce, FailPullOnce;
        public int Applications;

        public Flow(int status)
        {
            Parent = new()
            {
                ID = 7, MallID = 10008, TaskModelVersion = 2, IsActive = true, Status = status,
                CurrentStep = 4, Initialized = true, ScanCompleted = true, GeneratedCount = 1,
                TotalCount = 1, ProcessedCount = 1, PushedCount = 1, FailCount = 1, FailureAttemptCount = 4
            };
            Config = new() { MallID = 10008, UpgradeTaskID = 7, CardVersion = 30, UpgradeStatus = status };
            var manual = DispatchProxy.Create<IAliPayCardUpgradeManualSkipStore, StoreProxy>();
            ((StoreProxy)(object)manual).Handler = Handle;
            var maintenance = DispatchProxy.Create<IAliPayCardUpgradeStore, StoreProxy>();
            ((StoreProxy)(object)maintenance).Handler = Handle;
            business = new(manual, () => Now);
            Service = new(maintenance, new DispatcherStub(), Remote, () => Now);
        }

        public Task<string> SkipAsync(string reason) => business.SkipAsync(7, 11, reason, 9, "operator");
        private bool Held(string token) => Parent.DispatchLease == token && Parent.LeaseExpiresAt > Now;

        private object Handle(MethodInfo method, object[] args)
        {
            switch (method.Name)
            {
                case "GetTaskAsync": return Clone(Parent);
                case "GetDetailAsync": return Clone(Detail);
                case "GetManualSkipConfigAsync": return Clone(Config);
                case "GetMaintenanceAsync": return Parent.IsActive ? new List<AliPayCardUpgradeTask> { Clone(Parent) } : new();
                case "AcquireTaskAsync":
                    if (Parent.DispatchLease != null && Parent.LeaseExpiresAt > Now) return null;
                    Parent.DispatchLease = (string)args[1];
                    Parent.LeaseExpiresAt = (DateTime)args[3];
                    Parent.LeaseVersion++;
                    return Clone(Parent);
                case "RenewTaskAsync":
                    if (!Held((string)args[1])) return false;
                    Parent.LeaseExpiresAt = (DateTime)args[3];
                    return true;
                case "ReleaseTaskAsync":
                    if (Parent.DispatchLease == (string)args[1]) Parent.DispatchLease = null;
                    return null;
                case "AllocateManualLogIdAsync": return 101L;
                case "SkipFailedDetailAsync":
                    var snapshot = (AliPayCardUpgradeDetail)args[1];
                    if (!Held((string)args[3]) || !AliPayCardUpgradeManualSkipRules.CanSkip(Parent, Detail, Now)
                        || Detail.ReceiptSequence != snapshot.ReceiptSequence) return false;
                    Detail = Apply(Detail, AliPayCardUpgradeStore.ManualSkipUpdate(snapshot,
                        (AliPayCardUpgradeManualOperation)args[2], Now));
                    return true;
                case "RecoverAsync": return 0;
                case "GetStatisticsAsync": return Detail.StatisticsPending ? new List<AliPayCardUpgradeDetail> { Clone(Detail) } : new();
                case "PrepareStatisticsAsync":
                    if (!Held((string)args[1]) || Parent.StatisticsBatch != null) return false;
                    Parent.StatisticsBatch = Clone((AliPayCardUpgradeStatisticsBatch)args[2]);
                    return true;
                case "ApplyStatisticsAsync":
                    if (!AliPayCardUpgradeStore.ApplyBatchFilter(Parent.ID, (string)args[1], (string)args[2], Now).Compile()(Parent)) return false;
                    Parent = Apply(Parent, AliPayCardUpgradeStore.ApplyBatchUpdate(Parent.StatisticsBatch, Now));
                    Applications++;
                    return true;
                case "AcknowledgeStatisticsAsync": return AcknowledgeAsync((AliPayCardUpgradeStatisticsBatch)args[0], (string)args[1]);
                case "ClearStatisticsAsync":
                    if (!Held((string)args[1]) || Detail.PendingStatistics.Count != 0) return false;
                    Parent.StatisticsBatch = null;
                    return true;
                case "AdvancePushCursorAsync": return true;
                case "FinalizeTotalAsync": return !Detail.StatisticsPending && Parent.StatisticsBatch == null;
                case "HasPendingAsync": return Detail.StatisticsPending || Detail.PendingStatistics.Count != 0;
                case "SetTaskStatusAsync":
                    if (!Held((string)args[1])) return false;
                    Parent.Status = (int)args[2];
                    Parent.CurrentStep = (int)args[3];
                    Parent.IsActive = Parent.Status != 30;
                    return true;
                case "SynchronizeConfigAsync":
                    if (!Held(((AliPayCardUpgradeTask)args[0]).DispatchLease)) return false;
                    Config.UpgradeStatus = (int)args[1];
                    if ((bool)args[2]) Config.CardVersion = 31;
                    return true;
                default: throw new NotSupportedException(method.Name);
            }
        }

        private async Task<bool> AcknowledgeAsync(AliPayCardUpgradeStatisticsBatch batch, string token)
        {
            foreach (var receipt in batch.Receipts)
            {
                await AliPayCardUpgradeStore.AcknowledgeReceiptAsync(Clone(Detail), receipt.ID,
                    () => Task.FromResult(Held(token)),
                    () =>
                    {
                        if (FailPullOnce) { FailPullOnce = false; throw new IOException("ack interrupted"); }
                        var pulled = Detail.PendingStatistics.RemoveAll(r => r.ID == receipt.ID) == 1;
                        return Task.FromResult(pulled);
                    },
                    () => { if (Detail.PendingStatistics.Count == 0) Detail.StatisticsPending = false; return Task.CompletedTask; },
                    () =>
                    {
                        if (FailLogOnce) { FailLogOnce = false; throw new IOException("log unavailable"); }
                        var operation = Detail.ManualOperations.Single(o => o.ReceiptID == receipt.ID);
                        Logs.TryAdd(operation.LogID, AliPayCardUpgradeStore.ManualOperationLog(Parent, Detail, operation));
                        return Task.CompletedTask;
                    });
            }
            return true;
        }

        private static T Clone<T>(T entity) => BsonSerializer.Deserialize<T>(entity.ToBson());

        private static T Apply<T>(T entity, UpdateDefinition<T> update)
        {
            var document = entity.ToBsonDocument();
            var changes = update.Render(BsonSerializer.SerializerRegistry.GetSerializer<T>(), BsonSerializer.SerializerRegistry);
            foreach (var op in changes.AsBsonDocument)
                foreach (var field in op.Value.AsBsonDocument)
                {
                    var parts = field.Name.Split('.');
                    var owner = document;
                    foreach (var part in parts.Take(parts.Length - 1)) owner = owner[part].AsBsonDocument;
                    var name = parts[^1];
                    owner[name] = op.Name == "$inc" ? new BsonInt64(owner[name].ToInt64() + field.Value.ToInt64()) : field.Value;
                }
            return BsonSerializer.Deserialize<T>(document);
        }
    }

    public class StoreProxy : DispatchProxy
    {
        public Func<MethodInfo, object[], object> Handler;
        protected override object Invoke(MethodInfo method, object[] args)
        {
            var value = Handler(method, args);
            if (value is Task task) return task;
            if (method.ReturnType == typeof(Task)) return Task.CompletedTask;
            return typeof(Task).GetMethod(nameof(Task.FromResult)).MakeGenericMethod(method.ReturnType.GetGenericArguments()[0])
                .Invoke(null, new[] { value });
        }
    }

    private sealed class DispatcherStub : IAliPayCardUpgradeDispatcher
    {
        public Task<AliPayCardUpgradeDeliveryResult> SendAsync(IReadOnlyList<AliPayCardUpgradeDetail> details) =>
            throw new InvalidOperationException("人工跳过不应投递改卡任务");
    }

    private sealed class RemoteStub : IAliPayCardUpgradeOperations
    {
        public int Preparations, Executions;
        public async Task<ResponseModel> PrepareAsync(AliPayCardUpgradeTask task, Func<Task> beforeRemote)
        {
            await beforeRemote();
            Preparations++;
            return new() { Code = 1 };
        }
        public Task<ResponseModel> ExecuteAsync(AliPayCardUpgradeDetail detail, Func<Task> beforeRemote)
        {
            Executions++;
            throw new InvalidOperationException("人工跳过不应调用OP改卡");
        }
        public Task<bool> IsVersionAppliedAsync(AliPayCardUpgradeTask task) => Task.FromResult(false);
        public Task WriteLogAsync(AliPayCardUpgradeTask task, int level, string message) => Task.CompletedTask;
        public Task<ResponseModel> CompensateAsync(int limit) => throw new NotSupportedException();
    }
}
