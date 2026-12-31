using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Repository;
using Shouldly;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayProjectTemplateEditRulesTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(30)]
    [InlineData(31)]
    public void NormalConfigurationAllowsLocalTemplateEditing(int version)
    {
        Validate(new() { ID = 1, MallID = 100, CardVersion = version }).ShouldBeNull();
    }

    [Theory]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    public void PreparationAllowsEditingOnlyBeforeTargetLock(int status)
    {
        var task = new AliPayCardUpgradeTask { ID = 7, MallID = 100, TaskModelVersion = 2, IsActive = true, Status = status };
        var config = new AliPayCRMConfig { ID = 1, MallID = 100, CardVersion = 30, UpgradeTaskID = 7, UpgradeStatus = status };
        Validate(config, task).ShouldBeNull();
        task.TargetTemplateID = "locked";
        Validate(config, task).ShouldNotBeNull();
    }

    [Theory]
    [InlineData(20)]
    [InlineData(21)]
    [InlineData(22)]
    [InlineData(40)]
    [InlineData(41)]
    [InlineData(42)]
    [InlineData(90)]
    public void ExecutionAndUnresolvedControlContextsCannotEdit(int status)
    {
        Validate(new() { ID = 1, MallID = 100, CardVersion = 30, UpgradeStatus = status }).ShouldNotBeNull();
    }

    [Fact]
    public void CompletedUpgradeAllowsEditingTheEffective31Mapping()
    {
        var config = new AliPayCRMConfig { ID = 1, MallID = 100, CardVersion = 31, UpgradeStatus = 30, UpgradeTaskID = 7 };
        var task = new AliPayCardUpgradeTask { ID = 7, MallID = 100, TaskModelVersion = 2, Status = 30, IsActive = false, CurrentStep = 5 };
        Validate(config, task).ShouldBeNull();
        task.DispatchLease = "finishing";
        task.LeaseExpiresAt = DateTime.Now.AddMinutes(5);
        Validate(config, task).ShouldNotBeNull();
    }

    [Fact]
    public void InvalidVersionMissingConfigurationAndForeignTaskAreRejected()
    {
        Validate(null).ShouldNotBeNull();
        Validate(new() { ID = 1, MallID = 100, CardVersion = 99 }).ShouldNotBeNull();
        Validate(new() { ID = 1, MallID = 100, CardVersion = 30, UpgradeStatus = 11, UpgradeTaskID = 7 },
            new() { ID = 7, MallID = 101, TaskModelVersion = 2, Status = 11, IsActive = true }).ShouldNotBeNull();
    }

    private static string Validate(AliPayCRMConfig config, AliPayCardUpgradeTask task = null)
    {
        var type = typeof(MemberCardConfigSNSRepo).Assembly.GetType("Mc.ClientUser.Repository.AliPay.AliPayProjectTemplateEditRules");
        type.ShouldNotBeNull("3.1 模板 ID 编辑需要独立的版本和升级目标校验");
        return (string)type.GetMethod("ValidateState").Invoke(null, new object[] { config, task, DateTime.Now });
    }
}
