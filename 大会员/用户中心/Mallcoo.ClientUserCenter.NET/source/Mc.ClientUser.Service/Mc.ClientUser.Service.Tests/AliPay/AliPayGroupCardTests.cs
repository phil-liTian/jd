using Mc.ClientUser.Entity;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Enum;
using Mc.OPService.ContractModel.Ali;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayGroupCardTests
{
    internal static AliPayCardScope Scope(long mall = 10276) => new()
    {
        MallID = mall, MallIDs = new() { 10276, 11358 }, IsGroup = true,
        AuthAppID = "merchant", ISVAppID = "isv", TemplateID = "template"
    };

    [Fact]
    public void Group_lock_is_shared_between_malls_but_not_between_merchants_or_uids()
    {
        var a = Scope(); var b = Scope(11358);
        Assert.Equal(AliPayGroupCardCoordinator.LockKey(a, "uid"), AliPayGroupCardCoordinator.LockKey(b, "uid"));
        b.AuthAppID = "other";
        Assert.NotEqual(AliPayGroupCardCoordinator.LockKey(a, "uid"), AliPayGroupCardCoordinator.LockKey(b, "uid"));
        Assert.NotEqual(AliPayGroupCardCoordinator.LockKey(a, "uid"), AliPayGroupCardCoordinator.LockKey(a, "uid2"));
    }

    [Fact]
    public void Ambiguous_authorizations_are_rejected_instead_of_choosing_first()
    {
        AppAuthDTO App(string id) => new() { AuthAppId = id, ISVAppID = "isv", Actived = true,
            Status = Mc.OPService.Enum.Status.Normal, AppType = Mc.OPService.Enum.AliAppBizType.MallGroupMemberCard };
        Assert.Throws<InvalidOperationException>(() => AliPayCardScope.SelectAuthorization(new[] { App("one"), App("two") }));
    }

    [Theory]
    [InlineData("{\"alipay_marketing_card_query_response\":{\"code\":\"40004\",\"sub_code\":\"CARD_NOT_EXIT\"}}", true)]
    [InlineData("{\"alipay_marketing_card_query_response\":{\"code\":\"40004\",\"sub_msg\":\"CARD_NOT_EXIT\"}}", false)]
    [InlineData("{\"alipay_marketing_card_query_response\":{\"code\":\"20000\",\"sub_code\":\"CARD_NOT_EXIT\"}}", false)]
    [InlineData("CARD_NOT_EXIT", false)]
    [InlineData(null, false)]
    public void Only_explicit_remote_missing_card_response_confirms_deletion(string body, bool missing)
        => Assert.Equal(missing, AliPayCardScope.IsMissingQueryResponse(body));

    [Fact]
    public async Task Existing_binding_without_local_sns_restores_confirmed_shared_card_once()
    {
        var f = new RestoreFixture();
        var saved = await f.Restore();
        Assert.Equal(10276, saved.MallID);
        Assert.Equal("biz", saved.RefID);
        Assert.True(f.Scope.Matches(saved));
        Assert.Same(saved, await f.Restore());
        Assert.Equal(1, f.Saves);
        Assert.Equal(1, f.Queries);
    }

    [Fact]
    public async Task Interactive_restore_defers_while_card_is_busy_and_succeeds_on_next_poll()
    {
        var f = new RestoreFixture();
        using var held = new SemaphoreSlim(0, 1);
        f.Operations.WithLock = async action =>
        {
            if (!await held.WaitAsync(0)) throw new AliPayGroupCardBusyException();
            try { return await action(); }
            finally { held.Release(); }
        };

        Assert.Null(await AliPayGroupCardCoordinator.RestoreWithLockAsync(f.Scope, 7, "uid", f.Operations, true));
        Assert.Equal(0, f.Saves);
        Assert.Equal(0, f.Queries);

        held.Release();
        var card = await AliPayGroupCardCoordinator.RestoreWithLockAsync(f.Scope, 7, "uid", f.Operations, true);
        Assert.Equal("biz", card.RefID);
        Assert.Equal(1, f.Saves);
        Assert.Equal(1, f.Queries);
        Assert.Equal(1, held.CurrentCount);
    }

    [Fact]
    public async Task Busy_card_with_existing_relation_does_not_fail_interactive_restore()
    {
        var f = new RestoreFixture();
        f.Current = await f.Restore();
        f.Operations.WithLock = _ => throw new AliPayGroupCardBusyException();

        Assert.Null(await AliPayGroupCardCoordinator.RestoreWithLockAsync(f.Scope, 7, "uid", f.Operations, true));
        f.Operations.WithLock = action => action();
        Assert.Same(f.Current, await AliPayGroupCardCoordinator.RestoreWithLockAsync(f.Scope, 7, "uid", f.Operations, true));
        Assert.Equal(1, f.Saves);
        Assert.Equal(1, f.Queries);
    }

    [Fact]
    public async Task Write_path_restore_still_rejects_busy_card_by_default()
    {
        var f = new RestoreFixture();
        f.Operations.WithLock = _ => throw new AliPayGroupCardBusyException();

        await Assert.ThrowsAsync<AliPayGroupCardBusyException>(() =>
            AliPayGroupCardCoordinator.RestoreWithLockAsync(f.Scope, 7, "uid", f.Operations));
        Assert.Equal(0, f.Saves);
        Assert.Equal(0, f.Queries);
    }

    [Theory]
    [InlineData("redis")]
    [InlineData("lost")]
    [InlineData("same-message")]
    public async Task Interactive_restore_does_not_hide_infrastructure_or_other_errors(string reason)
    {
        var f = new RestoreFixture();
        Exception error = reason == "redis" ? new TimeoutException("Redis timeout")
            : new InvalidOperationException(reason == "lost" ? "支付宝集团卡处理锁已失效，请重试" : "支付宝集团卡正在处理，请重试");
        f.Operations.WithLock = _ => throw error;

        var actual = await Record.ExceptionAsync(() =>
            AliPayGroupCardCoordinator.RestoreWithLockAsync(f.Scope, 7, "uid", f.Operations, true));
        Assert.Same(error, actual);
        Assert.Equal(0, f.Saves);
    }

    [Theory]
    [InlineData("uid")]
    [InlineData("template")]
    public async Task Interactive_restore_still_rejects_relation_conflicts(string reason)
    {
        var f = new RestoreFixture();
        f.Operations.WithLock = action => action();
        if (reason == "uid") f.Sources[0].OpenID = "other";
        else f.Sources[0].AliPayAppliedTemplateID = "other";

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            AliPayGroupCardCoordinator.RestoreWithLockAsync(f.Scope, 7, "uid", f.Operations, true));
        Assert.Equal(0, f.Saves);
    }

    [Theory]
    [InlineData(AliPayCardScope.RemoteCardState.Missing)]
    [InlineData(AliPayCardScope.RemoteCardState.Unknown)]
    [InlineData(AliPayCardScope.RemoteCardState.CardNumberOnly)]
    public async Task Missing_or_unknown_remote_card_is_never_copied(AliPayCardScope.RemoteCardState state)
    {
        var f = new RestoreFixture { Remote = state };
        Assert.Null(await f.Restore());
        Assert.Equal(0, f.Saves);
    }

    [Theory]
    [InlineData("mall")]
    [InlineData("user")]
    [InlineData("uid")]
    [InlineData("merchant")]
    [InlineData("isv")]
    [InlineData("template")]
    [InlineData("migration")]
    [InlineData("lease")]
    [InlineData("multiple")]
    public async Task Restore_rejects_foreign_or_ambiguous_sources(string reason)
    {
        var f = new RestoreFixture();
        var card = f.Sources[0];
        switch (reason)
        {
            case "mall": card.MallID = 999; break;
            case "user": card.UserID++; break;
            case "uid": card.OpenID = "other"; break;
            case "merchant": card.AliPayAuthAppID = "other"; break;
            case "isv": card.AliPayISVAppID = "other"; break;
            case "template": card.AliPayAppliedTemplateID = "other"; break;
            case "migration": card.AliPayMigrationPending = true; break;
            case "lease": card.AliPayCardUpdateExpiresAt = DateTime.Now.AddMinutes(1); break;
            case "multiple": f.Sources.Add(new MallCardSNS { RefID = "other" }); break;
        }
        await Assert.ThrowsAsync<InvalidOperationException>(() => f.Restore());
        Assert.Equal(0, f.Saves);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Binding_or_retirement_change_during_query_blocks_restore(bool bindingChanged)
    {
        var f = new RestoreFixture();
        f.Operations.Query = _ =>
        {
            if (bindingChanged) f.Bound = false; else f.Restorable = false;
            return Task.FromResult(AliPayCardScope.RemoteCardState.Present);
        };
        Assert.Null(await f.Restore());
        Assert.Equal(0, f.Saves);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", "")]
    [InlineData("merchant", null)]
    [InlineData(null, "isv")]
    public async Task Existing_legacy_relation_repairs_missing_authorization_once(string merchant, string isv)
    {
        var f = new RestoreFixture();
        f.Current = new MallCardSNS { ID = 123, MallID = 10276, UserID = 7, OpenID = "uid",
            RefID = "biz", SNSType = SNSType.AliPay, AliPayAppliedTemplateID = "template",
            AliPayAuthAppID = merchant, AliPayISVAppID = isv, AliPaySourceVersion = 30,
            AliPayMigrationTaskID = 456 };

        var restored = await f.Restore();

        Assert.True(f.Scope.Matches(restored));
        Assert.Equal(123, restored.ID);
        Assert.Equal("biz", restored.RefID);
        Assert.Equal(30, restored.AliPaySourceVersion);
        Assert.Equal(456, restored.AliPayMigrationTaskID);
        Assert.Same(restored, await f.Restore());
        Assert.Equal(1, f.Queries);
        Assert.Equal(1, f.Repairs);
        Assert.Equal(0, f.Saves);
    }

    [Theory]
    [InlineData("mall")]
    [InlineData("user")]
    [InlineData("uid")]
    [InlineData("merchant")]
    [InlineData("isv")]
    [InlineData("template")]
    [InlineData("missing-template")]
    [InlineData("status")]
    [InlineData("channel")]
    public async Task Existing_relation_with_conflicting_identity_is_never_repaired(string reason)
    {
        var f = LegacyFixture();
        switch (reason)
        {
            case "mall": f.Current.MallID = 11358; break;
            case "user": f.Current.UserID++; break;
            case "uid": f.Current.OpenID = "other"; break;
            case "merchant": f.Current.AliPayAuthAppID = "other"; break;
            case "isv": f.Current.AliPayISVAppID = "other"; break;
            case "template": f.Current.AliPayAppliedTemplateID = "other"; break;
            case "missing-template": f.Current.AliPayAppliedTemplateID = null; break;
            case "status": f.Current.Status = Status.Deleted; break;
            case "channel": f.Current.SNSType = (SNSType)999; break;
        }
        await Assert.ThrowsAsync<InvalidOperationException>(() => f.Restore());
        Assert.Equal(0, f.Queries);
        Assert.Equal(0, f.Repairs);
        Assert.Equal(0, f.Saves);
    }

    [Theory]
    [InlineData("migration")]
    [InlineData("required-template")]
    [InlineData("lease")]
    [InlineData("card-number")]
    [InlineData("binding")]
    [InlineData("retired")]
    public async Task Legacy_repair_defers_when_relation_is_not_ready(string reason)
    {
        var f = LegacyFixture();
        switch (reason)
        {
            case "migration": f.Current.AliPayMigrationPending = true; break;
            case "required-template": f.Current.AliPayRequiredTemplateID = "next"; break;
            case "lease": f.Current.AliPayCardUpdateExpiresAt = DateTime.Now.AddMinutes(1); break;
            case "card-number": f.Current.RefID = ""; break;
            case "binding": f.Bound = false; break;
            case "retired": f.Restorable = false; break;
        }
        Assert.Null(await f.Restore());
        Assert.Equal(0, f.Queries);
        Assert.Equal(0, f.Repairs);
        Assert.Equal(0, f.Saves);
    }

    [Theory]
    [InlineData(AliPayCardScope.RemoteCardState.Missing)]
    [InlineData(AliPayCardScope.RemoteCardState.Unknown)]
    [InlineData(AliPayCardScope.RemoteCardState.CardNumberOnly)]
    public async Task Legacy_repair_requires_remote_confirmation(AliPayCardScope.RemoteCardState state)
    {
        var f = LegacyFixture();
        f.Remote = state;
        Assert.Null(await f.Restore());
        Assert.Equal(1, f.Queries);
        Assert.Equal(0, f.Repairs);
        Assert.Equal(0, f.Saves);
        Assert.Null(f.Current.AliPayAuthAppID);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Legacy_repair_rechecks_binding_and_relation_after_remote_query(bool bindingChanged)
    {
        var f = LegacyFixture();
        f.Operations.Query = _ =>
        {
            if (bindingChanged) f.Bound = false; else f.Restorable = false;
            return Task.FromResult(AliPayCardScope.RemoteCardState.Present);
        };
        Assert.Null(await f.Restore());
        Assert.Equal(0, f.Repairs);
        Assert.Equal(0, f.Saves);
    }

    [Fact]
    public async Task Concurrent_change_at_repair_write_does_not_create_another_relation()
    {
        var f = LegacyFixture();
        f.Operations.RepairAuthorization = _ => Task.FromResult<MallCardSNS>(null);
        Assert.Null(await f.Restore());
        Assert.Equal(0, f.Saves);
        Assert.Null(f.Current.AliPayAuthAppID);
    }

    [Fact]
    public async Task Repair_result_must_still_belong_to_the_verified_card()
    {
        var f = LegacyFixture();
        f.Operations.RepairAuthorization = card =>
        {
            var changed = BsonSerializer.Deserialize<MallCardSNS>(card.ToBson());
            f.Scope.Stamp(changed);
            changed.OpenID = "other";
            return Task.FromResult(changed);
        };
        await Assert.ThrowsAsync<InvalidOperationException>(() => f.Restore());
        Assert.Equal(0, f.Saves);
    }

    [Theory]
    [InlineData("merchant", null)]
    [InlineData(null, "isv")]
    public async Task Shared_legacy_source_with_partial_authorization_can_restore_after_confirmation(string merchant, string isv)
    {
        var f = new RestoreFixture();
        f.Sources[0].AliPayAuthAppID = merchant;
        f.Sources[0].AliPayISVAppID = isv;
        Assert.True(f.Scope.Matches(await f.Restore()));
        Assert.Equal(1, f.Saves);
        Assert.Equal(1, f.Queries);
    }

    private static RestoreFixture LegacyFixture() => new()
    {
        Current = new MallCardSNS { ID = 123, MallID = 10276, UserID = 7, OpenID = "uid",
            RefID = "biz", SNSType = SNSType.AliPay, AliPayAppliedTemplateID = "template" }
    };

    private sealed class RestoreFixture
    {
        public AliPayCardScope Scope = AliPayGroupCardTests.Scope();
        public List<MallCardSNS> Sources = new() { new MallCardSNS { MallID = 11358, UserID = 7, OpenID = "uid",
            RefID = "biz", SNSType = SNSType.AliPay, AliPayAppliedTemplateID = "template", AliPaySourceVersion = 31 } };
        public bool Bound = true, Restorable = true;
        public int Saves, Queries, Repairs;
        public MallCardSNS Current;
        public AliPayCardScope.RemoteCardState Remote = AliPayCardScope.RemoteCardState.Present;
        public AliPayGroupCardCoordinator.RestoreOperations Operations;
        public RestoreFixture()
        {
            Operations = new()
            {
                LoadCurrent = () => Task.FromResult(Current), LoadSources = () => Task.FromResult(Sources),
                HasBinding = _ => Task.FromResult(Bound), CanRestore = _ => Task.FromResult(Restorable),
                Query = _ => { Queries++; return Task.FromResult(Remote); },
                RepairAuthorization = card =>
                {
                    Repairs++;
                    Current = BsonSerializer.Deserialize<MallCardSNS>(card.ToBson());
                    Scope.Stamp(Current);
                    return Task.FromResult(Current);
                },
                Save = card => { Saves++; Current = card; return Task.FromResult(card); }
            };
        }
        public Task<MallCardSNS> Restore() => AliPayGroupCardCoordinator.RestoreAsync(Scope, 7, "uid", Operations);
    }
}
