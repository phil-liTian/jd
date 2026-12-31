using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.MP.Business.AliPay;
using Shouldly;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayCardUpgradeControlRulesTests
{
    [Theory]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(20)]
    [InlineData(21)]
    [InlineData(22)]
    [InlineData(90)]
    public void Readding_makes_old_round_read_only_and_keeps_new_round_controllable(int status)
    {
        var oldTask = new AliPayCardUpgradeTask { ID = 81, MallID = 10008, TaskModelVersion = 2, Status = status };
        var config = new AliPayCRMConfig { MallID = 10008, UpgradeTaskID = oldTask.ID };
        AliPayCardUpgradeLifecycle.CanControl(oldTask, config.UpgradeTaskID).ShouldBeTrue();

        var newTask = new AliPayCardUpgradeTask { ID = 82, MallID = 10008, TaskModelVersion = 2, Status = 10, IsActive = true };
        config.UpgradeTaskID = newTask.ID;

        AliPayCardUpgradeLifecycle.CanControl(oldTask, config.UpgradeTaskID).ShouldBeFalse();
        AliPayCardUpgradeLifecycle.CanControl(newTask, config.UpgradeTaskID).ShouldBeTrue();
        oldTask.Status.ShouldBe(status);
    }

    [Fact]
    public void Current_canceled_round_can_retry_cancel_sync_or_readd_while_inactive()
    {
        var task = new AliPayCardUpgradeTask { ID = 81, TaskModelVersion = 2, Status = 90, IsActive = false };

        AliPayCardUpgradeLifecycle.CanControl(task, task.ID).ShouldBeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(82)]
    public void Unassociated_or_replaced_round_rejects_control(long currentTaskId)
    {
        var task = new AliPayCardUpgradeTask { ID = 81, TaskModelVersion = 2, Status = 12 };

        AliPayCardUpgradeLifecycle.CanControl(task, currentTaskId).ShouldBeFalse();
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 5)]
    public void Current_task_keeps_legacy_and_version_switch_restrictions(int modelVersion, int step)
    {
        var task = new AliPayCardUpgradeTask { ID = 81, TaskModelVersion = modelVersion, CurrentStep = step };

        AliPayCardUpgradeLifecycle.CanControl(task, task.ID).ShouldBeFalse();
    }

    [Theory]
    [InlineData(10, true)]
    [InlineData(90, false)]
    public async Task Stale_readd_rejects_old_task_even_after_new_round_is_canceled(int status, bool active)
    {
        var config = new AliPayCRMConfig { MallID = 10008, UpgradeTaskID = 82, UpgradeStatus = status };
        var reads = new List<long>();

        var error = await AliPayCardUpgradeAddMallRules.ValidateAsync(config, active, id =>
        {
            reads.Add(id);
            return Task.FromResult(new AliPayCardUpgradeTask { ID = id, MallID = 10008, TaskModelVersion = 2, Status = 90 });
        }, sourceTaskId: 81);

        error.ShouldContain("仅可查看");
        reads.ShouldBeEmpty();
        config.UpgradeTaskID.ShouldBe(82);
        config.UpgradeStatus.ShouldBe(status);
    }

    [Theory]
    [InlineData(20)]
    [InlineData(90)]
    public async Task Current_canceled_round_can_readd_with_unsynchronized_config(int status)
    {
        var config = new AliPayCRMConfig { MallID = 10008, UpgradeTaskID = 81, UpgradeStatus = status };
        var canceled = new AliPayCardUpgradeTask { ID = 81, MallID = 10008, TaskModelVersion = 2, Status = 90, IsActive = false };

        (await AliPayCardUpgradeAddMallRules.ValidateAsync(config, false, _ => Task.FromResult(canceled), sourceTaskId: canceled.ID))
            .ShouldBeNull();
    }
}
