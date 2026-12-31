using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.MP.Business.AliPay;
using Mc.ClientUser.Enum;
using Shouldly;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayCardUpgradeStartTests
{
    [Fact]
    public async Task Start_records_target_and_waits_for_periodic_initialization()
    {
        var task = NewTask(12);
        var calls = new List<string>();
        var operations = new FakeOperations(task, calls) { TemplateID = "31-ref" };

        var result = await new AliPayCardUpgradeLifecycle(operations).StartAsync(task.ID);

        result.ShouldBeNull();
        task.Status.ShouldBe(20);
        task.TargetTemplateID.ShouldBe("31-ref");
        task.Initialized.ShouldBeFalse();
        task.CurrentStep.ShouldBe(4);
        task.SourceUpperID.ShouldBe(0);
        task.ScanCursor.ShouldBe(0);
        calls.ShouldBe(new[] { "check", "start", "config" });
    }

    [Theory]
    [InlineData(21)]
    [InlineData(22)]
    public async Task Resume_preserves_source_and_target(int status)
    {
        var task = NewTask(status);
        task.SourceUpperID = 900;
        task.ScanCursor = 120;
        task.TargetTemplateID = "old-ref";
        var operations = new FakeOperations(task, new List<string>()) { TemplateID = "new-ref" };

        (await new AliPayCardUpgradeLifecycle(operations).StartAsync(task.ID)).ShouldBeNull();

        task.Status.ShouldBe(20);
        task.SourceUpperID.ShouldBe(900);
        task.ScanCursor.ShouldBe(120);
        task.TargetTemplateID.ShouldBe("old-ref");
        operations.Calls.ShouldBe(new[] { "resume", "config" });
    }

    [Theory]
    [InlineData(20)]
    [InlineData(21)]
    [InlineData(22)]
    public void Version_switch_step_rejects_control(int status)
    {
        var task = NewTask(status);
        task.CurrentStep = 5;
        AliPayCardUpgradeLifecycle.CanControl(task).ShouldBeFalse();
    }

    [Fact]
    public void Failure_repush_keeps_pause_or_resumes_failure()
    {
        AliPayCardUpgradeLifecycle.StatusAfterRetry(21).ShouldBe(21);
        AliPayCardUpgradeLifecycle.StatusAfterRetry(22).ShouldBe(20);
        AliPayCardUpgradeLifecycle.StatusAfterRetry(20).ShouldBe(20);
    }

    [Fact]
    public async Task Repeated_start_resynchronizes_config_without_replacing_target()
    {
        var task = NewTask(20);
        task.TargetTemplateID = "fixed-ref";
        task.SourceUpperID = 421;
        var operations = new FakeOperations(task, new List<string>()) { TemplateID = "changed-ref" };

        (await new AliPayCardUpgradeLifecycle(operations).StartAsync(task.ID)).ShouldBeNull();

        operations.Calls.ShouldBe(new[] { "config" });
        task.TargetTemplateID.ShouldBe("fixed-ref");
        task.SourceUpperID.ShouldBe(421);
    }

    [Fact]
    public async Task Legacy_task_requires_migration()
    {
        var task = NewTask(12);
        task.TaskModelVersion = 1;
        var operations = new FakeOperations(task, new List<string>()) { TemplateID = "new-ref" };

        (await new AliPayCardUpgradeLifecycle(operations).StartAsync(task.ID)).ShouldContain("迁移");
        operations.Calls.ShouldBeEmpty();
    }

    [Fact]
    public async Task Failed_config_sync_can_be_retried_after_task_is_running()
    {
        var task = NewTask(12);
        var operations = new FakeOperations(task, new List<string>()) { TemplateID = "31-ref", ConfigReady = false };
        var lifecycle = new AliPayCardUpgradeLifecycle(operations);

        (await lifecycle.StartAsync(task.ID)).ShouldContain("配置状态同步失败");
        task.Status.ShouldBe(20);
        operations.ConfigReady = true;

        (await lifecycle.StartAsync(task.ID)).ShouldBeNull();
        operations.Calls.ShouldBe(new[] { "check", "start", "config", "config" });
    }

    [Fact]
    public void Manual_retry_creates_next_sequence_with_negative_outstanding_counts()
    {
        var detail = new AliPayCardUpgradeDetail { ID = 71, ProcessState = ProcessState.Fail, ReceiptSequence = 4, RetryCount = 3, AttemptCount = 4 };

        var receipt = AliPayCardUpgradeLifecycle.RetryReceipt(detail);

        receipt.ID.ShouldBe("71:5");
        receipt.Sequence.ShouldBe(5);
        receipt.Fail.ShouldBe(-1);
        receipt.Retry.ShouldBe(0);
        detail.RetryCount.ShouldBe(3);
        detail.AttemptCount.ShouldBe(4);
    }

    private static AliPayCardUpgradeTask NewTask(int status) => new() { ID = 5, MallID = 7, TaskModelVersion = 2, Status = status };

    private sealed class FakeOperations : IAliPayCardUpgradeLifecycleOperations
    {
        private readonly AliPayCardUpgradeTask task;
        public List<string> Calls { get; }
        public string TemplateID { get; set; }
        public bool ConfigReady { get; set; } = true;

        public FakeOperations(AliPayCardUpgradeTask task, List<string> calls) { this.task = task; Calls = calls; }
        public Task<AliPayCardUpgradeTask> GetAsync(long id) => Task.FromResult(task);
        public Task<string> CheckAndGetTargetAsync(AliPayCardUpgradeTask current)
        {
            Calls.Add("check");
            return Task.FromResult(TemplateID);
        }
        public Task<bool> ChangeStatusAsync(AliPayCardUpgradeTask current, int nextStatus, string target)
        {
            Calls.Add(target == null ? "resume" : "start");
            task.Status = nextStatus;
            if (target != null) { task.TargetTemplateID = target; task.CurrentStep = 4; task.Initialized = false; }
            return Task.FromResult(true);
        }
        public Task<bool> SyncConfigAsync(AliPayCardUpgradeTask current, int from, int to)
        {
            Calls.Add("config");
            return Task.FromResult(ConfigReady);
        }
    }
}
