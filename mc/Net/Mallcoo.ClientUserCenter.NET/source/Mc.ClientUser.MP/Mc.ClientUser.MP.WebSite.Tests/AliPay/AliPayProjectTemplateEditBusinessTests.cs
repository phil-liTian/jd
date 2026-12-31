using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.MP.Business.AliPay;
using Mc.ClientUser.Repository.AliPay;
using Mc.Mall.Enum;
using Shouldly;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayProjectTemplateEditBusinessTests
{
    [Fact]
    public async Task TwoMallsCanAssociateTheSameTemplateWithoutSwitchingVersion()
    {
        foreach (var mallId in new long[] { 100, 200 })
        {
            var fake = new Store(mallId);
            (await Save(fake, Request(mallId))).ShouldBeNull();
            fake.SavedTemplate.ShouldBe("T31");
            fake.Config.CardVersion.ShouldBe(30);
            fake.Acquired.ShouldBe(0);
        }
    }

    [Theory]
    [InlineData(30)]
    [InlineData(31)]
    public async Task ExistingIdCanBeReplacedInNormalConfiguration(int version)
    {
        var fake = new Store(100) { Templates = new() { Template(100) } };
        fake.Config.CardVersion = version;
        (await Save(fake, Request(100, 9, "old"))).ShouldBeNull();
        fake.SavedTemplate.ShouldBe("T31");
        fake.Config.CardVersion.ShouldBe(version);
    }

    [Theory]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    public async Task PreparationHoldsLeaseForTheWriteAndReleasesIt(int status)
    {
        var fake = Preparation(status);
        (await Save(fake, Request(100, taskId: 7))).ShouldBeNull();
        fake.Acquired.ShouldBe(1);
        fake.Released.ShouldBe(1);
        fake.SavedToken.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task FailedWriteAlwaysReleasesLease()
    {
        var fake = Preparation(12);
        fake.ThrowWrite = true;
        await Should.ThrowAsync<InvalidOperationException>(() => Save(fake, Request(100, taskId: 7)));
        fake.Released.ShouldBe(1);
    }

    [Fact]
    public async Task LockedTargetBusyLeaseAndChangedStateRejectBeforeWriting()
    {
        var fake = Preparation(11);
        fake.Task.TargetTemplateID = "locked";
        (await Save(fake, Request(100, taskId: 7))).ShouldNotBeNull();
        fake.Writes.ShouldBe(0);
        fake = Preparation(11);
        fake.Busy = true;
        (await Save(fake, Request(100, taskId: 7))).ShouldNotBeNull();
        fake.Writes.ShouldBe(0);
        fake = Preparation(11);
        fake.ChangeOnAcquire = true;
        (await Save(fake, Request(100, taskId: 7))).ShouldNotBeNull();
        fake.Writes.ShouldBe(0);
        fake.Released.ShouldBe(1);
    }

    [Fact]
    public async Task StaleMappingDuplicateMappingAndForeignDimensionReject()
    {
        var fake = new Store(100) { Templates = new() { Template(100) } };
        (await Save(fake, Request(100, 9, "stale"))).ShouldNotBeNull();
        fake.Templates.Add(Template(100));
        (await Save(fake, Request(100, 9, "old"))).ShouldNotBeNull();
        fake.Templates.RemoveAt(1);
        fake.Templates[0].CardVersion = 30;
        (await Save(fake, Request(100, 9, "old"))).ShouldNotBeNull();
        fake.Writes.ShouldBe(0);
    }

    [Fact]
    public async Task EmptyIdMissingConfigAndStaleTaskReject()
    {
        var fake = new Store(100);
        var request = Request(100); request.TemplateID = " ";
        (await Save(fake, request)).ShouldNotBeNull();
        fake.Config = null;
        (await Save(fake, Request(100))).ShouldNotBeNull();
        fake = Preparation(11);
        (await Save(fake, Request(100))).ShouldNotBeNull();
        fake.Writes.ShouldBe(0);
    }

    [Fact]
    public async Task CasConflictDoesNotReportSuccess()
    {
        var fake = new Store(100) { WriteResult = false };
        (await Save(fake, Request(100))).ShouldNotBeNull();
    }

    private static Task<string> Save(Store store, AliPayProjectTemplateEditRequest request) =>
        new AliPayProjectTemplateEditBusiness(store).SaveAsync(request, 1, "管理员");
    private static AliPayProjectTemplateEditRequest Request(long mallId, long id = 0, string expected = "", long taskId = 0) =>
        new() { MallID = mallId, MemberCardConfigSNSID = id, ExpectedTemplateID = expected, TemplateID = "T31", UpgradeTaskID = taskId };
    private static MemberCardConfigSNS Template(long mallId) =>
        new() { ID = 9, MallID = mallId, CardVersion = 31, MemberCardConfigID = 0, SNSType = SNSType.AliPay, RefID = "old" };
    private static Store Preparation(int status)
    {
        var fake = new Store(100);
        fake.Config.UpgradeStatus = status; fake.Config.UpgradeTaskID = 7;
        fake.Task = new() { ID = 7, MallID = 100, TaskModelVersion = 2, Status = status, IsActive = true };
        return fake;
    }

    private sealed class Store : IAliPayProjectTemplateEditStore
    {
        public AliPayCRMConfig Config;
        public AliPayCardUpgradeTask Task;
        public List<MemberCardConfigSNS> Templates = new();
        public int Acquired, Released, Writes;
        public bool Busy, ThrowWrite, ChangeOnAcquire, WriteResult = true;
        public string SavedTemplate, SavedToken;
        public Store(long mallId) => Config = new() { ID = 1, MallID = mallId, CardVersion = 30 };
        public Task<AliPayCRMConfig> GetConfigAsync(long mallId) => System.Threading.Tasks.Task.FromResult(Config);
        public Task<AliPayCardUpgradeTask> GetTaskAsync(long taskId) => System.Threading.Tasks.Task.FromResult(Task);
        public Task<List<MemberCardConfigSNS>> GetTemplatesAsync(long mallId) => System.Threading.Tasks.Task.FromResult(Templates);
        public Task<AliPayCardUpgradeTask> AcquireControlAsync(long taskId, string token)
        {
            Acquired++;
            if (Busy) return System.Threading.Tasks.Task.FromResult<AliPayCardUpgradeTask>(null);
            Task.DispatchLease = token; Task.LeaseExpiresAt = DateTime.Now.AddMinutes(10);
            if (ChangeOnAcquire) Config.UpgradeStatus = 20;
            return System.Threading.Tasks.Task.FromResult(Task);
        }
        public Task ReleaseControlAsync(long taskId, string token) { Released++; return System.Threading.Tasks.Task.CompletedTask; }
        public Task<bool> SaveAsync(AliPayCRMConfig config, AliPayCardUpgradeTask task, MemberCardConfigSNS template,
            string templateId, string token, long operatorId, string operatorName)
        {
            Writes++; SavedTemplate = templateId; SavedToken = token;
            if (ThrowWrite) throw new InvalidOperationException("数据库失败");
            return System.Threading.Tasks.Task.FromResult(WriteResult);
        }
    }
}
