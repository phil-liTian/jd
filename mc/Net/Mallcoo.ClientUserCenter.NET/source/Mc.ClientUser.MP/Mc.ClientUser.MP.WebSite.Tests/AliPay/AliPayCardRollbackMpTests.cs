using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.MP.Business.AliPay;
using Mc.ClientUser.MP.Business.DevConfig;
using Mc.ClientUser.MP.WebSite.Controllers;
using Mc.ClientUser.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using Shouldly;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayCardRollbackMpTests
{
    [Theory]
    [InlineData(21, 30, 81, 2, 4, true)]
    [InlineData(22, 30, 81, 2, 4, true)]
    [InlineData(90, 30, 81, 2, 4, true)]
    [InlineData(40, 30, 81, 2, 4, true)]
    [InlineData(41, 30, 81, 2, 4, true)]
    [InlineData(42, 30, 81, 2, 4, false)]
    [InlineData(30, 30, 81, 2, 4, false)]
    [InlineData(20, 30, 81, 2, 4, false)]
    [InlineData(12, 30, 81, 2, 4, false)]
    [InlineData(21, 31, 81, 2, 4, false)]
    [InlineData(40, 31, 81, 2, 4, false)]
    [InlineData(41, 31, 81, 2, 4, false)]
    [InlineData(21, 30, 82, 2, 4, false)]
    [InlineData(40, 30, 82, 2, 4, false)]
    [InlineData(21, 30, 81, 1, 4, false)]
    [InlineData(21, 30, 81, 2, 5, false)]
    public void Rollback_actions_require_the_current_v30_round_outside_version_switch(
        int status, int version, long currentTaskId, int model, int step, bool expected)
    {
        var task = new AliPayCardUpgradeTask { ID = 81, TaskModelVersion = model, Status = status, CurrentStep = step };
        AliPayCardUpgradeLifecycle.CanRollback(task, currentTaskId, version).ShouldBe(expected);
    }

    [Theory]
    [InlineData(40)]
    [InlineData(41)]
    [InlineData(42)]
    public async Task Rollback_states_reject_original_upgrade_control_and_start_without_side_effects(int status)
    {
        var task = new AliPayCardUpgradeTask { ID = 81, TaskModelVersion = 2, Status = status };
        AliPayCardUpgradeLifecycle.CanControl(task, task.ID).ShouldBeFalse();
        var operations = new LifecycleOperations(task);
        (await new AliPayCardUpgradeLifecycle(operations).StartAsync(task.ID)).ShouldNotBeNull();
        operations.Writes.ShouldBe(0);
        task.Status.ShouldBe(status);
    }

    [Theory]
    [InlineData(42, false, null, false, true)]
    [InlineData(42, false, "rollback", true, false)]
    [InlineData(42, false, "rollback", false, true)]
    [InlineData(42, true, null, false, false)]
    [InlineData(40, false, null, false, false)]
    [InlineData(41, false, null, false, false)]
    public async Task Readd_requires_a_terminal_inactive_round_without_a_live_lease(
        int status, bool active, string lease, bool live, bool allowed)
    {
        var config = new AliPayCRMConfig { ID = 7, MallID = 10008, CardVersion = 30, UpgradeTaskID = 81, UpgradeStatus = status };
        var task = new AliPayCardUpgradeTask { ID = 81, MallID = config.MallID, TaskModelVersion = 2,
            Status = status, IsActive = active, DispatchLease = lease, TargetTemplateID = "template31",
            LeaseExpiresAt = live ? DateTime.Now.AddMinutes(10) : DateTime.Now.AddMinutes(-10) };
        var error = await AliPayCardUpgradeAddMallRules.ValidateAsync(config, false, _ => Task.FromResult(task), task.ID,
            _ => Task.FromResult(false));
        (error == null).ShouldBe(allowed);
        AliPayCardUpgradeLifecycle.CanReadd(task, task.ID, 30).ShouldBe(allowed);
        task.Status.ShouldBe(status);
    }

    [Theory]
    [InlineData(40)]
    [InlineData(41)]
    [InlineData(42)]
    public async Task Rollback_config_without_its_round_cannot_be_reclaimed(int status)
    {
        var config = new AliPayCRMConfig { MallID = 10008, CardVersion = 30, UpgradeStatus = status, UpgradeTaskID = 81 };
        (await AliPayCardUpgradeAddMallRules.ValidateAsync(config, false, _ => Task.FromResult<AliPayCardUpgradeTask>(null)))
            .ShouldNotBeNull();
    }

    [Fact]
    public async Task Completed_rollback_with_a_lease_without_expiry_cannot_be_readded()
    {
        var config = new AliPayCRMConfig { MallID = 10008, CardVersion = 30, UpgradeStatus = 42, UpgradeTaskID = 81 };
        var task = new AliPayCardUpgradeTask { ID = 81, MallID = config.MallID, TaskModelVersion = 2,
            Status = 42, DispatchLease = "rollback", LeaseExpiresAt = null };
        (await AliPayCardUpgradeAddMallRules.ValidateAsync(config, false, _ => Task.FromResult(task))).ShouldNotBeNull();
        AliPayCardUpgradeLifecycle.CanReadd(task, task.ID, 30).ShouldBeFalse();
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(0, true)]
    [InlineData(20, false)]
    [InlineData(20, true)]
    [InlineData(90, false)]
    [InlineData(90, true)]
    [InlineData(42, false)]
    [InlineData(42, true)]
    public async Task Completed_rollback_checks_late_copied_cards_before_readding(int configStatus, bool residual)
    {
        var config = new AliPayCRMConfig { MallID = 10008, CardVersion = 30, UpgradeStatus = configStatus, UpgradeTaskID = 81 };
        var task = new AliPayCardUpgradeTask { ID = 81, MallID = config.MallID, TaskModelVersion = 2,
            Status = 42, TargetTemplateID = "template31" };
        var checkedTasks = new List<long>();
        var error = await AliPayCardUpgradeAddMallRules.ValidateAsync(config, false, _ => Task.FromResult(task), task.ID,
            linked => { checkedTasks.Add(linked.ID); return Task.FromResult(residual); });
        checkedTasks.ShouldBe(new long[] { 81 });
        (error == null).ShouldBe(!residual);
        if (residual) error.ShouldContain("残留");
    }

    [Theory]
    [InlineData(40, false, null)]
    [InlineData(41, false, null)]
    [InlineData(42, true, null)]
    [InlineData(42, false, "lease")]
    public async Task Reopened_or_leased_rollback_during_residual_lookup_cannot_be_readded(int status, bool active, string lease)
    {
        var config = new AliPayCRMConfig { MallID = 10008, CardVersion = 30, UpgradeStatus = 42, UpgradeTaskID = 81 };
        var task = new AliPayCardUpgradeTask { ID = 81, MallID = config.MallID, TaskModelVersion = 2,
            Status = 42, TargetTemplateID = "template31" };
        var error = await AliPayCardUpgradeAddMallRules.ValidateAsync(config, false, _ => Task.FromResult(task), task.ID,
            linked =>
            {
                task.Status = status;
                task.IsActive = active;
                task.DispatchLease = lease;
                task.LeaseExpiresAt = DateTime.Now.AddMinutes(10);
                return Task.FromResult(false);
            });
        error.ShouldNotBeNull();
    }

    [Fact]
    public async Task Completed_rollback_without_a_residual_checker_fails_closed()
    {
        var config = new AliPayCRMConfig { MallID = 10008, CardVersion = 30, UpgradeStatus = 42, UpgradeTaskID = 81 };
        var task = new AliPayCardUpgradeTask { ID = 81, MallID = config.MallID, TaskModelVersion = 2,
            Status = 42, TargetTemplateID = "template31" };
        (await AliPayCardUpgradeAddMallRules.ValidateAsync(config, false, _ => Task.FromResult(task))).ShouldNotBeNull();
    }

    [Fact]
    public void Residual_filter_is_scoped_to_normal_alipay_cards_and_the_completed_round()
    {
        var task = new AliPayCardUpgradeTask { ID = 81, MallID = 10008, TargetTemplateID = "template31" };
        var query = AliPayCardUpgradeAddMallRules.RollbackResidualFilter(task).Render(
            BsonSerializer.LookupSerializer<Mc.ClientUser.Entity.MallCardSNS>(), BsonSerializer.SerializerRegistry);
        query["MallID"].AsInt64.ShouldBe(10008);
        query["SNSType"].AsInt32.ShouldBe(6);
        query["Status"].AsInt32.ShouldBe(1);
        var targets = query["$or"].AsBsonArray;
        targets.ShouldContain(new BsonDocument("AliPayAppliedTemplateID", "template31"));
        targets.ShouldContain(new BsonDocument { { "AliPayMigrationTaskID", 81L }, { "AliPayRequiredTemplateID", "template31" } });
    }

    [Theory]
    [InlineData("none", 0)]
    [InlineData("pending", 1)]
    [InlineData("success", 2)]
    [InlineData("skipped", 3)]
    [InlineData("failed", 4)]
    public void Rollback_filter_is_independent_and_keeps_the_task_user_and_upgrade_filters(string status, int state)
    {
        var filter = AliPayCardUpgradeDetailQuery.CreateFilter(81, true, 9007199254740993L, "failed", status)
            .Render(BsonSerializer.LookupSerializer<AliPayCardUpgradeDetail>(), BsonSerializer.SerializerRegistry);
        filter["TaskID"].AsInt64.ShouldBe(81);
        filter["UserID"].AsInt64.ShouldBe(9007199254740993L);
        filter["ProcessState"].AsInt32.ShouldBe(3);
        if (state == 0)
        {
            filter["$or"].AsBsonArray.ShouldContain(new BsonDocument("RollbackState", 0));
            filter["$or"].AsBsonArray.ShouldContain(new BsonDocument("RollbackState", new BsonDocument("$exists", false)));
        }
        else filter["RollbackState"].AsInt32.ShouldBe(state);
    }

    [Fact]
    public void Unknown_rollback_filter_is_rejected()
    {
        AliPayCardUpgradeDetailQuery.IsValidRollbackStatus("processing").ShouldBeFalse();
        Should.Throw<ArgumentOutOfRangeException>(() => AliPayCardUpgradeDetailQuery.CreateFilter(81, true, null, null, "bad"));
    }

    [Fact]
    public void Original_success_filter_excludes_rollback_only_rows_but_all_details_include_them()
    {
        var filter = AliPayCardUpgradeDetailQuery.CreateFilter(81, true, null, "success").Render(
            BsonSerializer.LookupSerializer<AliPayCardUpgradeDetail>(), BsonSerializer.SerializerRegistry);
        filter["IsRollbackOnly"]["$ne"].AsBoolean.ShouldBeTrue();
        var outcome = filter["Outcome"];
        outcome["$nin"].AsBsonArray.ShouldContain("RollbackOnly");
        outcome["$nin"].AsBsonArray.ShouldContain("Skipped");
        var all = AliPayCardUpgradeDetailQuery.CreateFilter(81, true, null, null).Render(
            BsonSerializer.LookupSerializer<AliPayCardUpgradeDetail>(), BsonSerializer.SerializerRegistry);
        all.Contains("IsRollbackOnly").ShouldBeFalse();
    }

    [Theory]
    [InlineData(40, "回滚中")]
    [InlineData(41, "回滚失败")]
    [InlineData(42, "回滚完成")]
    public void Rollback_task_status_has_a_readable_name(int status, string name) => DevConfigController.StatusName(status).ShouldBe(name);

    [Fact]
    public void Rollback_endpoint_keeps_the_existing_post_login_and_tool_authorization_contract()
    {
        var controller = typeof(DevConfigController);
        var method = controller.GetMethod("Rollback");
        method.ShouldNotBeNull();
        method.GetCustomAttributes(typeof(HttpPostAttribute), true).Length.ShouldBe(1);
        controller.GetCustomAttributes(typeof(CheckDevConfigAttribute), true).Cast<CheckDevConfigAttribute>()
            .Single().Tool.ShouldBe(DevConfigPermissionBusiness.AliPayCardUpgrade);
        controller.BaseType.GetCustomAttributes(true).Any(a => a.GetType().Name == "CheckLoginAttribute").ShouldBeTrue();
        method.GetCustomAttributes(typeof(ValidateAntiForgeryTokenAttribute), true).Length
            .ShouldBe(controller.GetMethod(nameof(DevConfigController.Cancel))
                .GetCustomAttributes(typeof(ValidateAntiForgeryTokenAttribute), true).Length);
    }

    private sealed class LifecycleOperations : IAliPayCardUpgradeLifecycleOperations
    {
        private readonly AliPayCardUpgradeTask task;
        public int Writes { get; private set; }
        public LifecycleOperations(AliPayCardUpgradeTask task) => this.task = task;
        public Task<AliPayCardUpgradeTask> GetAsync(long id) => Task.FromResult(task);
        public Task<string> CheckAndGetTargetAsync(AliPayCardUpgradeTask value) { Writes++; return Task.FromResult("template31"); }
        public Task<bool> ChangeStatusAsync(AliPayCardUpgradeTask value, int nextStatus, string target) { Writes++; return Task.FromResult(true); }
        public Task<bool> SyncConfigAsync(AliPayCardUpgradeTask value, int from, int to) { Writes++; return Task.FromResult(true); }
    }
}
