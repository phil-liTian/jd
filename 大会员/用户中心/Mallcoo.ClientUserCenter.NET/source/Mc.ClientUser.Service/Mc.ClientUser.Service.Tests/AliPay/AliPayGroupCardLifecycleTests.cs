using Mc.ClientUser.Entity;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Enum;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayGroupCardLifecycleTests
{
    [Fact]
    public async Task Old_task_after_another_mall_reopens_card_cleans_old_owner_only()
    {
        var f = new Fixture { NewAcceptance = true };
        Assert.Equal(1, (await f.Delete()).Code);
        Assert.Equal(new long[] { 1 }, f.Retired);
        Assert.Equal(0, f.RemoteDeletes);
    }

    [Fact]
    public async Task Old_task_keeps_relation_reused_by_same_owner_on_new_acceptance()
    {
        var f = new Fixture { NewAcceptance = true };
        f.Operations.HasCurrentOwnerAcceptance = _ => Task.FromResult(true);
        Assert.Equal(1, (await f.Delete()).Code);
        Assert.Empty(f.Retired);
        Assert.Equal(0, f.RemoteDeletes);
    }

    [Fact]
    public async Task Real_delete_created_after_reopen_deletes_remote_and_retires_shared_references()
    {
        var f = new Fixture();
        Assert.Equal(1, (await f.Delete()).Code);
        Assert.Equal(1, f.RemoteDeletes);
        Assert.Equal(new long[] { 1, 2 }, f.Retired);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Invalid_target_or_missing_task_time_cannot_delete_remote(bool missingTime)
    {
        var f = new Fixture();
        if (missingTime) f.TaskTime = null; else f.Current = null;
        await f.Delete();
        Assert.Equal(0, f.RemoteDeletes);
        Assert.Empty(f.Retired);
    }

    [Fact]
    public async Task Relationship_created_at_task_time_is_conservatively_kept()
    {
        var f = new Fixture(); f.Current.CreateTime = f.TaskTime.Value;
        Assert.Equal(1, (await f.Delete()).Code);
        Assert.Equal(0, f.RemoteDeletes);
        Assert.Empty(f.Retired);
    }

    [Theory]
    [InlineData(AliPayCardScope.RemoteCardState.Missing, true)]
    [InlineData(AliPayCardScope.RemoteCardState.Unknown, false)]
    [InlineData(AliPayCardScope.RemoteCardState.Present, false)]
    [InlineData(AliPayCardScope.RemoteCardState.CardNumberOnly, false)]
    public async Task Uncertain_delete_only_converges_when_query_explicitly_confirms_missing(
        AliPayCardScope.RemoteCardState remote, bool success)
    {
        var f = new Fixture { RemoteDeleteSuccess = false, Remote = remote };
        Assert.Equal(success, (await f.Delete()).Code == 1);
        Assert.Equal(success ? 2 : 0, f.Retired.Count);
    }

    [Fact]
    public async Task Late_unbound_after_reopen_preserves_all_current_relations_and_binding()
    {
        var f = new Fixture { NewAcceptance = true, Remote = AliPayCardScope.RemoteCardState.Present };
        Assert.Equal(1, (await f.Unbound()).Code);
        Assert.Empty(f.Retired);
        Assert.Equal(0, f.BindingCleanups);
    }

    [Theory]
    [InlineData(AliPayCardScope.RemoteCardState.Missing)]
    [InlineData(AliPayCardScope.RemoteCardState.Unknown)]
    [InlineData(AliPayCardScope.RemoteCardState.CardNumberOnly)]
    public async Task Reopen_in_progress_and_remote_uncertainty_requests_notification_retry(AliPayCardScope.RemoteCardState remote)
    {
        var f = new Fixture { NewAcceptance = true, Remote = remote };
        Assert.NotEqual(1, (await f.Unbound()).Code);
        Assert.Empty(f.Retired);
        Assert.Equal(0, f.BindingCleanups);
    }

    [Theory]
    [InlineData(AliPayCardScope.RemoteCardState.Unknown)]
    [InlineData(AliPayCardScope.RemoteCardState.Present)]
    public async Task Unbound_without_remote_missing_evidence_cannot_clean_local_data(AliPayCardScope.RemoteCardState remote)
    {
        var f = new Fixture { Remote = remote };
        Assert.NotEqual(1, (await f.Unbound()).Code);
        Assert.Empty(f.Retired);
        Assert.Equal(0, f.BindingCleanups);
    }

    [Theory]
    [InlineData(AliPayCardScope.RemoteCardState.Missing)]
    [InlineData(AliPayCardScope.RemoteCardState.CardNumberOnly)]
    public async Task Confirmed_real_unbound_retires_all_shared_refs_before_binding_cleanup(AliPayCardScope.RemoteCardState remote)
    {
        var f = new Fixture { Remote = remote };
        Assert.Equal(1, (await f.Unbound()).Code);
        Assert.Equal(new long[] { 1, 2 }, f.Retired);
        Assert.Equal(1, f.BindingCleanups);
    }

    [Fact]
    public async Task Retirement_conflict_keeps_binding_and_requests_retry()
    {
        var f = new Fixture { Remote = AliPayCardScope.RemoteCardState.Missing };
        f.Operations.Retire = _ => Task.FromResult(false);
        Assert.NotEqual(1, (await f.Unbound()).Code);
        Assert.Equal(0, f.BindingCleanups);
    }

    [Theory]
    [InlineData("mall")]
    [InlineData("group")]
    [InlineData("merchant")]
    [InlineData("missing-merchant")]
    [InlineData("isv")]
    [InlineData("template")]
    [InlineData("missing-template")]
    [InlineData("uid")]
    [InlineData("biz")]
    [InlineData("event")]
    [InlineData("status")]
    [InlineData("time")]
    [InlineData("future")]
    public async Task Unverified_or_undated_unbound_cannot_use_number_only_query_to_clean_data(string reason)
    {
        var f = new Fixture { Remote = AliPayCardScope.RemoteCardState.CardNumberOnly };
        switch (reason)
        {
            case "mall": f.Request.MallID = 999; break;
            case "group": f.Scope.IsGroup = false; break;
            case "merchant": f.Request.AuthAppID = "other"; break;
            case "missing-merchant": f.Request.AuthAppID = null; break;
            case "isv": f.Request.ISVAppID = "other"; break;
            case "template": f.Request.TemplateID = "other"; break;
            case "missing-template": f.Request.TemplateID = null; break;
            case "uid": f.Request.AlipyUID = null; break;
            case "biz": f.Request.Biz_Card_No = null; break;
            case "event": f.Request.Event_Code = "OTHER"; break;
            case "status": f.Request.Card_Status = "NORMAL"; break;
            case "time": f.Request.Process_Time = default; break;
            case "future": f.Request.Process_Time = DateTime.Now.AddMinutes(5); break;
        }
        Assert.NotEqual(1, (await f.Unbound()).Code);
        Assert.Empty(f.Retired);
        Assert.Equal(0, f.BindingCleanups);
        Assert.Equal(0, f.Queries);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public async Task Relation_created_at_or_after_unbound_is_kept_even_without_an_acceptance_record(int milliseconds)
    {
        var f = new Fixture { Remote = AliPayCardScope.RemoteCardState.CardNumberOnly };
        f.Current.CreateTime = f.Request.Process_Time.AddMilliseconds(milliseconds);
        Assert.NotEqual(1, (await f.Unbound()).Code);
        Assert.Empty(f.Retired);
        Assert.Equal(0, f.BindingCleanups);
    }

    [Fact]
    public async Task Acceptance_during_query_is_rechecked_before_cleaning_number_only_card()
    {
        var f = new Fixture();
        f.Operations.Query = () =>
        {
            f.NewAcceptance = true;
            return Task.FromResult(AliPayCardScope.RemoteCardState.CardNumberOnly);
        };
        Assert.NotEqual(1, (await f.Unbound()).Code);
        Assert.Empty(f.Retired);
        Assert.Equal(0, f.BindingCleanups);
    }

    [Fact]
    public async Task Acceptance_check_uses_original_event_time_instead_of_retry_time()
    {
        var f = new Fixture { Remote = AliPayCardScope.RemoteCardState.Present };
        f.Request.Process_Time = DateTime.Now.AddHours(-1);
        f.Operations.HasNewAcceptance = since =>
        {
            Assert.Equal(f.Request.Process_Time, since);
            return Task.FromResult(true);
        };
        Assert.Equal(1, (await f.Unbound()).Code);
        Assert.Empty(f.Retired);
        Assert.Equal(0, f.BindingCleanups);
    }

    [Fact]
    public async Task Query_exception_does_not_clean_local_relations_or_bindings()
    {
        var f = new Fixture();
        f.Operations.Query = () => throw new TimeoutException();
        await Assert.ThrowsAsync<TimeoutException>(() => f.Unbound());
        Assert.Empty(f.Retired);
        Assert.Equal(0, f.BindingCleanups);
    }

    [Theory]
    [InlineData(AliPayCardScope.RemoteCardState.CardNumberOnly, false)]
    [InlineData(AliPayCardScope.RemoteCardState.Missing, true)]
    public async Task Old_op_without_signature_evidence_still_requires_explicit_remote_missing(
        AliPayCardScope.RemoteCardState remote, bool success)
    {
        var f = new Fixture { Remote = remote };
        f.Request.SignatureVerified = false;
        Assert.Equal(success, (await f.Unbound()).Code == 1);
        Assert.Equal(success ? 2 : 0, f.Retired.Count);
        Assert.Equal(success ? 1 : 0, f.BindingCleanups);
    }

    private sealed class Fixture
    {
        public AliPayCardScope Scope = AliPayGroupCardTests.Scope();
        public ApliUserCardNotifyRequest Request;
        public MallCardSNS Snapshot = new() { ID = 1, MallID = 10276, UserID = 7, RefID = "biz", OpenID = "uid",
            SNSType = SNSType.AliPay, CreateTime = DateTime.Now.AddMinutes(-5) };
        public MallCardSNS Current;
        public DateTime? TaskTime = DateTime.Now.AddMinutes(-1);
        public bool NewAcceptance, RemoteDeleteSuccess = true;
        public int RemoteDeletes, BindingCleanups, Queries;
        public List<long> Retired = new();
        public AliPayCardScope.RemoteCardState Remote = AliPayCardScope.RemoteCardState.Present;
        public AliPayGroupCardCoordinator.LifecycleOperations Operations;
        public Fixture()
        {
            Request = new ApliUserCardNotifyRequest
            {
                MallID = Scope.MallID, AuthAppID = Scope.AuthAppID, ISVAppID = Scope.ISVAppID,
                TemplateID = Scope.TemplateID, Biz_Card_No = "biz", AlipyUID = "uid",
                Event_Code = "CARD_STATUS_CHANGE", Card_Status = "UNBUND", Process_Time = TaskTime.Value,
                SignatureVerified = true
            };
            Current = Snapshot;
            Operations = new()
            {
                LoadCurrent = () => Task.FromResult(Current),
                LoadReferences = () => Task.FromResult(new List<MallCardSNS> { Snapshot,
                    new MallCardSNS { ID = 2, MallID = 11358, RefID = "biz", OpenID = "uid", CreateTime = Snapshot.CreateTime } }),
                HasNewAcceptance = _ => Task.FromResult(NewAcceptance),
                Query = () => { Queries++; return Task.FromResult(Remote); },
                Delete = () => { RemoteDeletes++; return Task.FromResult(new ResponseModel { Code = RemoteDeleteSuccess ? 1 : -1 }); },
                Retire = card => { Retired.Add(card.ID); return Task.FromResult(true); },
                ClearBindings = () => { Assert.Equal(2, Retired.Count); BindingCleanups++; return Task.CompletedTask; }
            };
        }
        public Task<ResponseModel> Delete() => AliPayGroupCardCoordinator.DeleteAsync(Snapshot, TaskTime, Operations);
        public Task<ResponseModel> Unbound() => AliPayGroupCardCoordinator.UnboundAsync(Scope, Request, Operations);
    }
}
