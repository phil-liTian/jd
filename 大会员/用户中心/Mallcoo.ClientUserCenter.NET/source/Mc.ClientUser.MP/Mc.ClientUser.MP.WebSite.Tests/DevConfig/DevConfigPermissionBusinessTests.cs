using Mc.ClientUser.Entity.DevConfig;
using Mc.ClientUser.MP.Business.DevConfig;
using Newtonsoft.Json;
using Shouldly;

namespace Mc.ClientUser.MP.WebSite.Tests.DevConfig;

public class DevConfigPermissionBusinessTests
{
    [Fact]
    public async Task Configured_administrator_can_manage_and_use_all_tools_without_database_access()
    {
        var store = new MemoryStore { FailReads = true };
        var access = await Business(store).GetAccessAsync(new() { ID = 1, Account = " ADMIN " }, true);
        access.IsAdministrator.ShouldBeTrue();
        access.HasTool(DevConfigPermissionBusiness.AliPayCardUpgrade).ShouldBeTrue();
        access.HasTool(DevConfigPermissionBusiness.MemberReimplementation).ShouldBeTrue();
    }

    [Fact]
    public async Task Reimplementation_can_be_granted_alone_and_revoked_without_granting_upgrade()
    {
        var store = new MemoryStore();
        var business = Business(store);
        var tools = new[] { DevConfigPermissionBusiness.MemberReimplementation };
        var user = new DevConfigUser { ID = 2, Account = "member" };
        (await business.AddAsync(Admin, user, tools)).ShouldBeNull();
        var access = await business.GetAccessAsync(user, true);
        access.HasTool(DevConfigPermissionBusiness.MemberReimplementation).ShouldBeTrue();
        access.HasTool(DevConfigPermissionBusiness.AliPayCardUpgrade).ShouldBeFalse();
        (await business.GetAccessAsync(user, false)).CanEnter.ShouldBeFalse();
        (await business.UpdateAsync(Admin, 2, 1, tools, false)).ShouldBeNull();
        (await business.GetAccessAsync(user, true)).CanEnter.ShouldBeFalse();
    }

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(false, true, false)]
    [InlineData(true, false, false)]
    public async Task Ordinary_account_needs_both_enabled_grant_and_MP_permission(bool enabled, bool mpPermission, bool allowed)
    {
        var store = new MemoryStore();
        store.Accounts[2] = Account(enabled);
        var access = await Business(store).GetAccessAsync(new() { ID = 2, Account = "member" }, mpPermission);
        access.CanEnter.ShouldBe(allowed);
        access.IsAdministrator.ShouldBeFalse();
        access.HasTool(DevConfigPermissionBusiness.AliPayCardUpgrade).ShouldBe(allowed);
    }

    [Fact]
    public async Task Administrator_without_MP_permission_and_missing_login_are_denied_without_reading_grants()
    {
        var business = Business(new MemoryStore { FailReads = true });
        (await business.GetAccessAsync(new() { ID = 1, Account = "admin" }, false)).CanEnter.ShouldBeFalse();
        (await business.GetAccessAsync(null, true)).CanEnter.ShouldBeFalse();
        (await business.GetAccessAsync(new() { ID = 0, Account = "admin" }, true)).CanEnter.ShouldBeFalse();
    }

    [Fact]
    public async Task Renaming_or_reusing_an_account_name_does_not_transfer_user_ID_authorization()
    {
        var store = new MemoryStore();
        store.Accounts[2] = Account();
        var business = Business(store);
        (await business.GetAccessAsync(new() { ID = 2, Account = "renamed" }, true)).CanEnter.ShouldBeTrue();
        (await business.GetAccessAsync(new() { ID = 3, Account = "member" }, true)).CanEnter.ShouldBeFalse();
    }

    [Fact]
    public async Task Add_binds_existing_MP_ID_and_saves_actor_and_initial_history()
    {
        var store = new MemoryStore();
        (await Business(store).AddAsync(Admin, new() { ID = 2, Account = "Member" }, Tools)).ShouldBeNull();
        var account = store.Accounts[2];
        account.Account.ShouldBe("Member");
        account.AccountKey.ShouldBe("member");
        account.Revision.ShouldBe(1);
        account.Enabled.ShouldBeTrue();
        account.CreatedBy.ShouldBe("admin");
        account.Changes.Single().BeforeTools.ShouldBeEmpty();
        account.Changes.Single().AfterTools.ShouldBe(Tools);
        account.Changes.Single().OperatorID.ShouldBe(1);
        account.Changes.Single().Time.ShouldBe(account.CreateTime);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Administrator")]
    [InlineData("FutureTool")]
    public async Task Invalid_or_empty_tools_are_rejected_without_writing(string tool)
    {
        var store = new MemoryStore();
        (await Business(store).AddAsync(Admin, new() { ID = 2, Account = "member" }, tool == null ? null : new[] { tool })).ShouldNotBeNull();
        store.Accounts.ShouldBeEmpty();
    }

    [Fact]
    public async Task Nonadministrator_and_unknown_target_cannot_add_accounts()
    {
        var store = new MemoryStore();
        var business = Business(store);
        (await business.AddAsync(new() { ID = 2, Account = "member" }, new() { ID = 3, Account = "other" }, Tools)).ShouldContain("管理员");
        (await business.AddAsync(Admin, null, Tools)).ShouldNotBeNull();
        store.Accounts.ShouldBeEmpty();
    }

    [Fact]
    public async Task Duplicate_user_ID_and_configured_administrator_are_rejected()
    {
        var store = new MemoryStore();
        store.Accounts[2] = Account();
        var business = Business(store);
        (await business.AddAsync(Admin, new() { ID = 2, Account = "member" }, Tools)).ShouldContain("已存在");
        (await business.AddAsync(Admin, new() { ID = 1, Account = "ADMIN" }, Tools)).ShouldContain("配置管理员");
        store.Accounts.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Disable_changes_permission_and_appends_before_after_history_atomically()
    {
        var store = new MemoryStore();
        store.Accounts[2] = Account();
        var business = Business(store);
        (await business.UpdateAsync(Admin, 2, 1, Tools, false)).ShouldBeNull();
        var account = store.Accounts[2];
        account.Enabled.ShouldBeFalse();
        account.Revision.ShouldBe(2);
        account.Changes.Single().BeforeEnabled.ShouldBeTrue();
        account.Changes.Single().AfterEnabled.ShouldBeFalse();
        account.Changes.Single().Operator.ShouldBe("admin");
        (await business.GetAccessAsync(new() { ID = 2, Account = "member" }, true)).CanEnter.ShouldBeFalse();
    }

    [Fact]
    public async Task Both_stale_revision_and_write_race_preserve_state_and_history()
    {
        var store = new MemoryStore();
        store.Accounts[2] = Account();
        var business = Business(store);
        (await business.UpdateAsync(Admin, 2, 99, Tools, false)).ShouldContain("刷新");
        store.RejectUpdate = true;
        (await business.UpdateAsync(Admin, 2, 1, Tools, false)).ShouldContain("刷新");
        store.Accounts[2].Enabled.ShouldBeTrue();
        store.Accounts[2].Changes.ShouldBeEmpty();
    }

    [Fact]
    public async Task Grant_promoted_to_configuration_administrator_cannot_be_modified()
    {
        var store = new MemoryStore();
        store.Accounts[1] = new() { ID = 1, Account = "ADMIN", Revision = 1, Tools = Tools.ToList(), Enabled = true };
        (await Business(store).UpdateAsync(Admin, 1, 1, Tools, false)).ShouldContain("配置管理员");
        store.Accounts[1].Enabled.ShouldBeTrue();
    }

    [Fact]
    public async Task Permission_read_failure_is_not_treated_as_an_allow_or_an_empty_list()
    {
        await Should.ThrowAsync<InvalidOperationException>(() => Business(new MemoryStore { FailReads = true })
            .GetAccessAsync(new() { ID = 2, Account = "member" }, true));
    }

    [Fact]
    public async Task Query_reads_one_extra_row_for_pagination_and_excludes_configured_administrators()
    {
        var store = new MemoryStore();
        for (var id = 2; id < 24; id++) store.Accounts[id] = new() { ID = id, Account = "member" + id };
        var page = await Business(store).QueryAsync("member", true, 1);
        page.Items.Count.ShouldBe(20);
        page.HasNextPage.ShouldBeTrue();
        store.QuerySize.ShouldBe(20);
        store.QueryAdministrators.ShouldContain("admin");
    }

    private static readonly DevConfigUser Admin = new() { ID = 1, Account = "admin" };
    private static readonly string[] Tools = { DevConfigPermissionBusiness.AliPayCardUpgrade };
    private static DevConfigPermissionBusiness Business(MemoryStore store) => new(store, () => " admin ;root|ADMIN ");
    private static DevConfigAccount Account(bool enabled = true) => new()
    {
        ID = 2, Account = "member", AccountKey = "member", Tools = Tools.ToList(), Enabled = enabled, Revision = 1
    };

    private sealed class MemoryStore : IDevConfigAccountStore
    {
        public Dictionary<long, DevConfigAccount> Accounts { get; } = new();
        public bool FailReads { get; set; }
        public bool RejectUpdate { get; set; }
        public int QuerySize { get; private set; }
        public IReadOnlyCollection<string> QueryAdministrators { get; private set; }

        public Task<DevConfigAccount> GetAsync(long userId)
        {
            if (FailReads) throw new InvalidOperationException("database unavailable");
            return Task.FromResult(Accounts.TryGetValue(userId, out var account) ? Clone(account) : null);
        }

        public Task<List<DevConfigAccount>> QueryAsync(string keyword, bool? enabled, IReadOnlyCollection<string> administratorKeys, int pageIndex, int pageSize)
        {
            QuerySize = pageSize;
            QueryAdministrators = administratorKeys;
            return Task.FromResult(Accounts.Values.Take(pageSize + 1).Select(Clone).ToList());
        }

        public Task<bool> TryInsertAsync(DevConfigAccount account) => Task.FromResult(Accounts.TryAdd(account.ID, Clone(account)));

        public Task<bool> TryUpdateAsync(long userId, long revision, List<string> tools, bool enabled, DevConfigPermissionChange change)
        {
            if (RejectUpdate || !Accounts.TryGetValue(userId, out var current) || current.Revision != revision) return Task.FromResult(false);
            current.Tools = tools.ToList();
            current.Enabled = enabled;
            current.Revision++;
            current.UpdateTime = change.Time;
            current.Changes.Add(change);
            return Task.FromResult(true);
        }

        private static DevConfigAccount Clone(DevConfigAccount account) => JsonConvert.DeserializeObject<DevConfigAccount>(JsonConvert.SerializeObject(account));
    }
}
