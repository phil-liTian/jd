using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util.AliPay;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Xunit;
using MallEntity = Mc.Mall.Entity.Mall;
using MallConfig = Mc.Mall.Entity.MallConfig;
using User = Mc.Mall.Entity.User;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayOpenCardBindingTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Existing_card_uses_current_grade_title_on_every_open(bool retry)
    {
        var fixture = new Fixture();
        fixture.Card.CardTitle = "体验卡";
        fixture.CardConfig.Title = "金卡";
        fixture.CardConfig.IsDefault = false;
        fixture.Request.MallID = 999;
        fixture.Operations.LoadDefaultTitle = _ => throw new Exception("existing card must use its own grade");
        if (retry) fixture.Records.Add(fixture.Record());

        var result = await fixture.Open();
        Assert.Equal(1, result.Code);
        Assert.Equal("金卡", result.Data.CardInfo.Level);
        Assert.Equal(fixture.Card.CardNo, result.Data.CardInfo.ExternalCardNo);

        fixture.CardConfig.Title = "铂金卡";
        var replay = await fixture.Open();
        Assert.Equal(1, replay.Code);
        Assert.Equal("铂金卡", replay.Data.CardInfo.Level);
        Assert.Equal(2, fixture.TitleReads);
        Assert.Equal("体验卡", fixture.Card.CardTitle);
        Assert.Equal(0, fixture.PostCalls);
    }

    [Fact]
    public async Task Synchronously_created_card_uses_its_current_grade_title()
    {
        var fixture = new Fixture { Card = null };
        fixture.CardConfig.Title = "金卡";
        fixture.Operations.LoadDefaultTitle = _ => throw new Exception("real card must use its own grade");

        var result = await fixture.Open();

        Assert.Equal(1, result.Code);
        Assert.True(result.Data.OpenCardExtInfo.IsNewMember);
        Assert.Equal("金卡", result.Data.CardInfo.Level);
        Assert.Equal(1, fixture.TitleReads);
        Assert.Equal(1, fixture.PostCalls);
    }

    [Theory]
    [InlineData(false, "missing")]
    [InlineData(true, "missing")]
    [InlineData(false, "deleted")]
    [InlineData(true, "deleted")]
    [InlineData(false, "other-mall")]
    [InlineData(true, "other-mall")]
    [InlineData(false, "other-grade")]
    [InlineData(true, "other-grade")]
    [InlineData(false, "empty-title")]
    [InlineData(true, "empty-title")]
    [InlineData(false, "missing-grade-id")]
    [InlineData(true, "missing-grade-id")]
    public async Task Invalid_grade_does_not_return_redundant_or_default_title(bool retry, string invalid)
    {
        var fixture = new Fixture();
        if (retry) fixture.Records.Add(fixture.Record());
        switch (invalid)
        {
            case "missing": fixture.CardConfig = null; break;
            case "deleted": fixture.CardConfig.Status = Status.Deleted; break;
            case "other-mall": fixture.CardConfig.MallID++; break;
            case "other-grade": fixture.CardConfig.ID++; break;
            case "empty-title": fixture.CardConfig.Title = " "; break;
            case "missing-grade-id": fixture.Card.CardTypeID = null; break;
        }
        fixture.Operations.LoadDefaultTitle = _ => throw new Exception("must not fall back to default grade");

        var result = await fixture.Open();

        Assert.NotEqual(1, result.Code);
        Assert.Contains("等级配置", result.Message);
        Assert.Null(result.Data);
        Assert.Equal(0, fixture.AcceptCalls);
        Assert.Equal(0, fixture.PostCalls);
        Assert.Equal("银卡", fixture.Card.CardTitle);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Pending_card_uses_current_default_title(bool retry)
    {
        var fixture = new Fixture { Card = null, PendingOpen = true };
        if (retry) fixture.Records.Add(fixture.Record());
        fixture.Operations.PostCard = _ => Task.FromResult(new UserLoginCModelResponse
        { Code = CodeEnum.MallCardOpenProcessing.GetValue() });
        fixture.Operations.LoadDefaultTitle = _ => Task.FromResult("新默认等级");
        fixture.Operations.LoadCardTitle = (_, _) => throw new Exception("pending card has no real grade");

        var result = await fixture.Open();

        Assert.Equal(1, result.Code);
        Assert.Equal("新默认等级", result.Data.CardInfo.Level);
        Assert.StartsWith("ALI", result.Data.CardInfo.ExternalCardNo);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Missing_default_title_does_not_accept_pending_card(bool retry)
    {
        var fixture = new Fixture { Card = null, PendingOpen = true };
        if (retry) fixture.Records.Add(fixture.Record());
        fixture.Operations.PostCard = _ => Task.FromResult(new UserLoginCModelResponse
        { Code = CodeEnum.MallCardOpenProcessing.GetValue() });
        fixture.Operations.LoadDefaultTitle = _ => Task.FromResult<string>(null);

        var result = await fixture.Open();

        Assert.NotEqual(1, result.Code);
        Assert.Contains("等级配置", result.Message);
        Assert.Equal(0, fixture.AcceptCalls);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Retry_reopens_with_current_channels_and_rearms_rewrite_before_async_submission(bool alreadyRewritten)
    {
        var fixture = new Fixture { Card = null };
        var record = fixture.Record();
        record.ExternalCardRewritten = alreadyRewritten;
        record.AliPayLastOpenAcceptedAt = DateTime.Now.AddDays(-1);
        var previousAcceptedAt = record.AliPayLastOpenAcceptedAt;
        fixture.Records.Add(record);
        fixture.User.BusinessSourceID = 7;
        fixture.User.BusinessSourceData = "original-user-source";
        fixture.Request.OutString = "11358$12345$NFC-campaign$27";
        fixture.Operations.PostCard = request =>
        {
            fixture.AssertCurrentBinding();
            Assert.False(record.ExternalCardRewritten);
            Assert.Equal(previousAcceptedAt, record.AliPayLastOpenAcceptedAt);
            Assert.Equal(11358, request.MallCardPostCModel.MallID);
            Assert.Equal(fixture.User.ID, request.MallCardPostCModel.UID);
            Assert.Equal(Fixture.AlipayUid, request.MallCardPostCModel.OauthID);
            Assert.Equal(SNSType.AliPay, request.MallCardPostCModel.SNSType);
            Assert.Equal(DataSource.AliPayNFC, request.MallCardPostCModel.DataSource);
            Assert.Equal(12345, request.MallCardPostCModel.BusinessSourceID);
            Assert.Equal("NFC-campaign", request.MallCardPostCModel.BusinessSourceData);
            Assert.Null(request.MallCardPostCModel.Access_Token);
            fixture.PostCalls++;
            fixture.PendingOpen = true;
            return Task.FromResult(new UserLoginCModelResponse { Code = CodeEnum.MallCardOpenProcessing.GetValue() });
        };

        var result = await fixture.Open();
        fixture.Request.OutString = "11358$67890$other-campaign$21";
        var replay = await fixture.Open();

        Assert.Equal(1, result.Code);
        Assert.Equal(1, replay.Code);
        Assert.Equal(record.RefID, result.Data.CardInfo.ExternalCardNo);
        Assert.Equal(result.Data.CardInfo.ExternalCardNo, replay.Data.CardInfo.ExternalCardNo);
        Assert.Equal(record.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"), result.Data.CardInfo.OpenDate);
        Assert.Equal(record.IsNewMember, result.Data.OpenCardExtInfo.IsNewMember);
        Assert.Equal(alreadyRewritten ? 1 : 0, fixture.ResetRewriteCalls);
        Assert.Equal(1, fixture.PostCalls);
        Assert.Same(record, Assert.Single(fixture.Records));
        Assert.Equal(7, fixture.User.BusinessSourceID);
        Assert.Equal("original-user-source", fixture.User.BusinessSourceData);
        Assert.True(AliPayOpenCardRules.CanRewriteExternalCard(31, record.RefID, "restored-card", true, record.ExternalCardRewritten));

        fixture.Card = new MallCard { CardTypeID = 760, CardNo = "restored-card", Status = Status.Normal };
        Assert.Equal("restored-card", (await fixture.Open()).Data.CardInfo.ExternalCardNo);
        Assert.Equal(1, fixture.PostCalls);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Retry_does_not_succeed_when_rewrite_reset_loses_record_identity(bool pending)
    {
        var fixture = new Fixture { Card = null, PendingOpen = pending, PersistRewriteReset = false };
        var record = fixture.Record();
        record.ExternalCardRewritten = true;
        fixture.Records.Add(record);

        var result = await fixture.Open();

        Assert.NotEqual(1, result.Code);
        Assert.Contains("开卡记录已变化", result.Message);
        Assert.Null(result.Data);
        Assert.Equal(1, fixture.ResetRewriteCalls);
        Assert.True(record.ExternalCardRewritten);
        Assert.Equal(0, fixture.PostCalls);
        Assert.Equal(0, fixture.AcceptCalls);
    }

    [Fact]
    public async Task Retry_with_pending_membership_rearms_stale_rewrite_without_reposting()
    {
        var fixture = new Fixture { Card = null, PendingOpen = true };
        var record = fixture.Record();
        record.ExternalCardRewritten = true;
        fixture.Records.Add(record);

        var result = await fixture.Open();

        Assert.Equal(1, result.Code);
        Assert.Equal(record.RefID, result.Data.CardInfo.ExternalCardNo);
        Assert.False(record.ExternalCardRewritten);
        Assert.Equal(1, fixture.ResetRewriteCalls);
        Assert.Equal(0, fixture.PostCalls);
    }

    [Theory]
    [InlineData("deleted", true)]
    [InlineData("deleted", false)]
    [InlineData("missing", true)]
    [InlineData("missing", false)]
    [InlineData("empty-card-no", true)]
    public async Task Retry_without_local_card_submits_membership_again_and_keeps_open_record(string reason, bool isNewMember)
    {
        var fixture = new Fixture();
        if (reason == "deleted") fixture.Card.Status = Status.Deleted;
        if (reason == "missing") fixture.Card = null;
        if (reason == "empty-card-no") fixture.Card.CardNo = "";
        var record = fixture.Record();
        record.IsNewMember = isNewMember;
        if (!isNewMember) record.RefID = "previous-real-card";
        fixture.Records.Add(record);
        var originalRefId = record.RefID;
        var originalCreateTime = record.CreateTime;

        var result = await fixture.Open();

        Assert.Equal(1, result.Code);
        Assert.Equal(1, fixture.PostCalls);
        Assert.Equal("20260000001795", result.Data.CardInfo.ExternalCardNo);
        Assert.Equal(fixture.Request.BizCardNo, result.Data.CardInfo.BizCardNo);
        Assert.Equal(isNewMember, result.Data.OpenCardExtInfo.IsNewMember);
        Assert.Same(record, Assert.Single(fixture.Records));
        Assert.Equal(originalRefId, record.RefID);
        Assert.Equal(originalCreateTime, record.CreateTime);
        fixture.AssertCurrentBinding();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Retry_without_local_card_does_not_report_success_when_membership_submission_fails(bool noResponse)
    {
        var fixture = new Fixture { Card = null };
        fixture.Records.Add(fixture.Record());
        fixture.Operations.PostCard = _ => Task.FromResult(noResponse ? null : new UserLoginCModelResponse { Code = -7, Message = "开卡失败" });

        var result = await fixture.Open();

        Assert.Equal(noResponse ? CodeEnum.Fail.GetValue() : -7, result.Code);
        if (!noResponse) Assert.Equal("开卡失败", result.Message);
        Assert.Null(result.Data);
        Assert.Equal(0, fixture.AcceptCalls);
    }

    [Theory]
    [InlineData("required")]
    [InlineData("template")]
    [InlineData("blacklist")]
    public async Task Retry_without_local_card_validates_before_binding_and_submission(string reason)
    {
        var fixture = new Fixture { Card = null };
        fixture.Records.Add(fixture.Record());
        if (reason == "required") fixture.RequireBirthday();
        if (reason == "template") fixture.Operations.LoadTemplate = _ => Task.FromResult(new MemberCardConfigSNS { RefID = "changed-template" });
        if (reason == "blacklist") fixture.Operations.InterceptRegister = (_, _) => throw new AliPayOpenCardBlacklistException(20, "blocked");

        var result = await fixture.Open();

        Assert.NotEqual(1, result.Code);
        Assert.Equal(0, fixture.BindCalls);
        Assert.Equal(0, fixture.PostCalls);
        Assert.Equal(0, fixture.AcceptCalls);
    }

    [Theory]
    [InlineData(0, 21, false, false, false)]
    [InlineData(99999, 27, false, false, false)]
    [InlineData(11358, 27, true, false, true)]
    [InlineData(99999, 21, true, true, false)]
    [InlineData(0, 27, true, true, true)]
    [InlineData(11358, 27, false, true, true)]
    public async Task Out_string_supplies_mall_and_channels_to_member_request(long mappedMallId, int dataSource, bool encoded, bool newUser, bool processing)
    {
        var fixture = new Fixture { Card = null };
        var originalUser = fixture.User;
        originalUser.DataSource = DataSource.MiniAliPay;
        originalUser.BusinessSourceID = 7;
        originalUser.BusinessSourceData = "original";
        const string businessData = "NFC活动+A%24";
        fixture.Request.MallID = mappedMallId;
        fixture.Request.OutString = $"11358$12345${businessData}${dataSource}" + (encoded ? "$2$1$black+box$tail" : "");
        if (encoded) fixture.Request.OutString = System.Net.WebUtility.UrlEncode(fixture.Request.OutString);
        fixture.Operations.LoadConfig = mallId =>
        {
            Assert.Equal(11358, mallId);
            return Task.FromResult(new AliPayCRMConfig { MallID = mallId, CardVersion = 31 });
        };
        if (newUser)
        {
            fixture.User = null;
            fixture.Operations.NextUserId = () => Task.FromResult(originalUser.ID);
            fixture.Operations.AddUser = user =>
            {
                fixture.User = user;
                return Task.FromResult(new ResponseModel { Code = 1 });
            };
        }
        MallCardPostCModel posted = null;
        fixture.Operations.PostCard = request =>
        {
            fixture.AssertCurrentBinding();
            posted = request.MallCardPostCModel;
            if (!processing) fixture.Card = new MallCard { CardTypeID = 760, CardNo = "new-card", Status = Status.Normal };
            return Task.FromResult(new UserLoginCModelResponse { Code = processing ? CodeEnum.MallCardOpenProcessing.GetValue() : 1 });
        };

        var result = await fixture.Open();

        Assert.Equal(1, result.Code);
        Assert.NotNull(posted);
        Assert.Equal(11358, posted.MallID);
        Assert.Equal((DataSource)dataSource, posted.DataSource);
        Assert.Equal(12345, posted.BusinessSourceID);
        Assert.Equal(businessData, posted.BusinessSourceData);
        Assert.Equal(SNSType.AliPay, posted.SNSType);
        Assert.Equal(Fixture.AlipayUid, posted.OauthID);
        Assert.Null(posted.Access_Token);
        Assert.Equal(11358, Assert.Single(fixture.Records).MallID);
        var addMember = Mc.ClientUser.Util.ModelConverter.ConvertObject<MallCardPostCModel, Mc.ClientUser.Entity.CRMSync.AddMember>(posted);
        Assert.Equal(posted.MallID, addMember.MallID);
        Assert.Equal(posted.DataSource, addMember.DataSource);
        Assert.Equal(posted.BusinessSourceID, addMember.BusinessSourceID);
        Assert.Equal(posted.BusinessSourceData, addMember.BusinessSourceData);
        Assert.Equal(newUser ? (DataSource)dataSource : DataSource.MiniAliPay, fixture.User.DataSource);
        Assert.Equal(newUser ? 12345 : 7, fixture.User.BusinessSourceID);
        Assert.Equal(newUser ? businessData : "original", fixture.User.BusinessSourceData);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("11358")]
    [InlineData("11358$10004$activity")]
    [InlineData("11358$10004$activity$27$2")]
    [InlineData("11358$10004$activity$27$2$0")]
    [InlineData("0$10004$activity$27")]
    [InlineData("-1$10004$activity$27")]
    [InlineData("bad$10004$activity$27")]
    [InlineData("9223372036854775808$10004$activity$27")]
    [InlineData("11358$bad$activity$27")]
    [InlineData("11358$0$activity$27")]
    [InlineData("11358$-1$activity$27")]
    [InlineData("11358$2147483648$activity$27")]
    [InlineData("11358$10004$activity$bad")]
    [InlineData("11358$10004$activity$0")]
    [InlineData("11358$10004$activity$-1")]
    [InlineData("11358$10004$activity$2147483648")]
    [InlineData("11358$10004$activity$99999")]
    public async Task Invalid_out_string_rejects_before_any_business_operation(string outString)
    {
        var fixture = new Fixture();
        fixture.Request.OutString = outString;
        fixture.Operations.LoadConfig = _ => throw new Exception("Invalid channels must not query business data");

        var result = await fixture.Open();

        Assert.Equal(CodeEnum.ParamsError.GetValue(), result.Code);
        Assert.Contains("out_string", result.Message);
        Assert.Null(result.Data);
        Assert.Equal(0, fixture.BindCalls);
        Assert.Equal(0, fixture.PostCalls);
        Assert.Empty(fixture.Records);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Out_string_does_not_rewrite_existing_member_or_idempotent_channels(bool replay)
    {
        var fixture = new Fixture();
        fixture.Request.MallID = 99999;
        fixture.Request.OutString = "11358$12345$new-campaign$27";
        fixture.User.DataSource = DataSource.MiniAliPay;
        fixture.User.BusinessSourceID = 7;
        fixture.User.BusinessSourceData = "original";
        if (replay) fixture.Records.Add(fixture.Record());

        var result = await fixture.Open();

        Assert.Equal(1, result.Code);
        Assert.Equal(0, fixture.PostCalls);
        Assert.Equal(11358, Assert.Single(fixture.Records).MallID);
        Assert.Equal(DataSource.MiniAliPay, fixture.User.DataSource);
        Assert.Equal(7, fixture.User.BusinessSourceID);
        Assert.Equal("original", fixture.User.BusinessSourceData);
    }

    [Theory]
    [InlineData(1024, false)]
    [InlineData(1024, true)]
    [InlineData(1025, false)]
    [InlineData(1025, true)]
    public async Task Out_string_limit_applies_to_decoded_value(int length, bool encoded)
    {
        var fixture = new Fixture();
        const string prefix = "11358$10004$";
        const string suffix = "$27$2$1$box$tail";
        fixture.Request.OutString = prefix + new string('活', length - prefix.Length - suffix.Length) + suffix;
        if (encoded) fixture.Request.OutString = System.Net.WebUtility.UrlEncode(fixture.Request.OutString);
        if (length > 1024) fixture.Operations.LoadConfig = _ => throw new Exception("Oversized out_string must not query business data");

        var result = await fixture.Open();

        Assert.Equal(length == 1024 ? 1 : CodeEnum.ParamsError.GetValue(), result.Code);
    }

    [Theory]
    [InlineData("version")]
    [InlineData("template")]
    public async Task Out_string_mall_still_requires_existing_version_and_template_validation(string reason)
    {
        var fixture = new Fixture();
        fixture.Request.MallID = 99999;
        if (reason == "version") fixture.Operations.LoadConfig = mallId =>
        {
            Assert.Equal(11358, mallId);
            return Task.FromResult(new AliPayCRMConfig { CardVersion = 30 });
        };
        else fixture.Operations.LoadTemplate = mallId =>
        {
            Assert.Equal(11358, mallId);
            return Task.FromResult(new MemberCardConfigSNS { RefID = "different-template" });
        };

        var result = await fixture.Open();

        Assert.NotEqual(1, result.Code);
        Assert.Equal(0, fixture.BindCalls);
        Assert.Equal(0, fixture.PostCalls);
        Assert.Empty(fixture.Records);
    }

    [Fact]
    public async Task Valid_retry_restores_deleted_binding_and_preserves_original_open_result()
    {
        var fixture = new Fixture();
        fixture.Records.Add(fixture.Record());
        fixture.Bindings.Add(fixture.Binding(Fixture.AlipayUid, Status.Deleted));

        var result = await fixture.Open();

        Assert.Equal(1, result.Code);
        Assert.Equal("20260000001795", result.Data.CardInfo.ExternalCardNo);
        Assert.True(result.Data.OpenCardExtInfo.IsNewMember);
        Assert.Equal("2026-10-29 18:21:45", result.Data.CardInfo.OpenDate);
        fixture.AssertCurrentBinding();
        Assert.Equal(1, fixture.BindCalls);
        Assert.Single(fixture.Records);
        Assert.Equal(0, fixture.PostCalls);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Existing_member_binds_current_uid_through_shared_binding(bool oldBinding)
    {
        var fixture = new Fixture();
        if (oldBinding) fixture.Bindings.Add(fixture.Binding("old-alipay-uid", Status.Normal));

        var result = await fixture.Open();

        Assert.Equal(1, result.Code);
        Assert.False(result.Data.OpenCardExtInfo.IsNewMember);
        fixture.AssertCurrentBinding();
        Assert.Equal(1, fixture.BindCalls);
        Assert.Equal(0, fixture.PostCalls);
    }

    [Fact]
    public async Task Repeated_retry_keeps_one_normal_binding_and_one_open_record()
    {
        var fixture = new Fixture();
        fixture.Records.Add(fixture.Record());
        for (var i = 0; i < 3; i++) Assert.Equal(1, (await fixture.Open()).Code);
        fixture.AssertCurrentBinding();
        Assert.Single(fixture.Records);
        Assert.Equal(0, fixture.PostCalls);
    }

    [Theory]
    [InlineData("uid")]
    [InlineData("project")]
    [InlineData("empty-mobile")]
    [InlineData("malformed-form")]
    [InlineData("deleted-record")]
    public async Task Invalid_retry_does_not_restore_binding(string mismatch)
    {
        var fixture = new Fixture();
        var record = fixture.Record();
        fixture.Records.Add(record);
        if (mismatch == "uid") fixture.Request.UserId = "different-uid";
        if (mismatch == "project") fixture.User.ProjectType++;
        if (mismatch == "empty-mobile") fixture.Request.UserInfo = "[]";
        if (mismatch == "malformed-form") fixture.Request.UserInfo = "invalid-json";
        if (mismatch == "deleted-record") record.Status = Status.Deleted;

        var result = await fixture.Open();

        Assert.NotEqual(1, result.Code);
        Assert.Equal(0, fixture.BindCalls);
        Assert.Empty(fixture.Bindings);
        Assert.Equal(0, fixture.PostCalls);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public async Task Frozen_user_or_only_frozen_card_is_rejected_before_binding(bool retry, bool frozenUser)
    {
        var fixture = new Fixture();
        if (retry) fixture.Records.Add(fixture.Record());
        if (frozenUser) fixture.User.Status = Status.Freezed;
        else fixture.Card.Status = Status.Freezed;

        var result = await fixture.Open();

        Assert.Equal(frozenUser ? CodeEnum.UserIsFreezeForLogin.GetValue() : CodeEnum.MallCardIsFreezed.GetValue(), result.Code);
        Assert.Equal(0, fixture.BindCalls);
        Assert.Equal(0, fixture.PostCalls);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public async Task Historical_frozen_card_blocks_open_only_without_a_usable_normal_card(bool retry, bool hasCardNumber)
    {
        var fixture = new Fixture();
        if (retry) fixture.Records.Add(fixture.Record());
        if (!hasCardNumber) fixture.Card.CardNo = " ";
        var frozenCard = new MallCard
        {
            ID = fixture.Card.ID + 1, MallID = fixture.Card.MallID, UID = fixture.Card.UID,
            IsBindUser = true, Status = Status.Freezed, CardNo = "historical-frozen-card"
        };
        var cards = new[] { frozenCard, fixture.Card };
        fixture.Operations.LoadCard = (mall, uid, status) => Task.FromResult(cards.FirstOrDefault(
            card => card.MallID == mall && card.UID == uid && card.Status == status && card.IsBindUser));

        var result = await fixture.Open();

        if (hasCardNumber)
        {
            Assert.Equal(1, result.Code);
            Assert.Equal(fixture.Card.CardNo, result.Data.CardInfo.ExternalCardNo);
            fixture.AssertCurrentBinding();
            Assert.Equal(1, fixture.BindCalls);
            Assert.Single(fixture.Records);
        }
        else
        {
            Assert.Equal(CodeEnum.MallCardIsFreezed.GetValue(), result.Code);
            Assert.Equal(0, fixture.BindCalls);
        }
        Assert.Equal(0, fixture.PostCalls);
        Assert.Equal(Status.Freezed, frozenCard.Status);
    }

    [Fact]
    public async Task Valid_retry_after_template_rebuild_still_restores_binding()
    {
        var fixture = new Fixture();
        fixture.Records.Add(fixture.Record());
        fixture.Operations.LoadTemplate = _ => throw new Exception("retry must not load the rebuilt template");
        Assert.Equal(1, (await fixture.Open()).Code);
        fixture.AssertCurrentBinding();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Binding_failure_is_not_reported_as_open_success(bool retry)
    {
        var fixture = new Fixture { PersistBinding = false };
        if (retry) fixture.Records.Add(fixture.Record());
        Assert.NotEqual(1, (await fixture.Open()).Code);
        Assert.Equal(1, fixture.BindCalls);
        Assert.Equal(retry ? 1 : 0, fixture.Records.Count);
        Assert.Equal(0, fixture.PostCalls);
    }

    [Fact]
    public async Task New_member_uses_shared_binding_before_posting_card()
    {
        var fixture = new Fixture { Card = null };
        var result = await fixture.Open();
        Assert.Equal(1, result.Code);
        Assert.True(result.Data.OpenCardExtInfo.IsNewMember);
        fixture.AssertCurrentBinding();
        Assert.Equal(1, fixture.PostCalls);
        Assert.Equal(1, fixture.BindCalls);
        Assert.Single(fixture.Records);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Missing_required_fields_does_not_change_binding(bool oldBinding)
    {
        var fixture = new Fixture { Card = null };
        fixture.RequireBirthday();
        if (oldBinding) fixture.Bindings.Add(fixture.Binding("old-alipay-uid", Status.Normal));

        var result = await fixture.Open();

        Assert.NotEqual(1, result.Code);
        Assert.Equal("开卡必填字段不满足", result.Message);
        Assert.Equal(0, fixture.BindCalls);
        Assert.Equal(0, fixture.PostCalls);
        Assert.Empty(fixture.Records);
        if (oldBinding) Assert.Equal("old-alipay-uid", Assert.Single(fixture.Bindings).OauthID);
        else Assert.Empty(fixture.Bindings);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Existing_member_or_valid_retry_does_not_require_new_open_fields(bool retry)
    {
        var fixture = new Fixture();
        fixture.RequireBirthday();
        if (retry)
        {
            fixture.Card = null;
            fixture.PendingOpen = true;
            fixture.Records.Add(fixture.Record());
        }

        Assert.Equal(1, (await fixture.Open()).Code);
        fixture.AssertCurrentBinding();
        Assert.Equal(0, fixture.PostCalls);
    }

    [Fact]
    public async Task Retry_uses_open_id_when_user_id_is_absent()
    {
        var fixture = new Fixture();
        fixture.Records.Add(fixture.Record());
        fixture.Request.UserId = null;
        fixture.Request.OpenId = Fixture.AlipayUid;
        Assert.Equal(1, (await fixture.Open()).Code);
        fixture.AssertCurrentBinding();
    }

    [Fact]
    public async Task Processing_retry_keeps_fake_card_number_and_restores_binding()
    {
        var fixture = new Fixture { Card = null, PendingOpen = true };
        var record = fixture.Record();
        fixture.Records.Add(record);
        var result = await fixture.Open();
        Assert.Equal(1, result.Code);
        Assert.Equal(record.RefID, result.Data.CardInfo.ExternalCardNo);
        fixture.AssertCurrentBinding();
        Assert.Equal(0, fixture.PostCalls);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Successful_open_records_accepted_time_before_returning(bool retry)
    {
        var fixture = new Fixture();
        if (retry) fixture.Records.Add(fixture.Record());
        var before = DateTime.Now;

        var result = await fixture.Open();

        Assert.Equal(1, result.Code);
        Assert.Equal(1, fixture.AcceptCalls);
        Assert.InRange(fixture.AcceptedAt, before, DateTime.Now);
        Assert.Equal(fixture.Request.BizCardNo, fixture.AcceptedRecord.MsgID);
        Assert.Equal(Fixture.AlipayUid, fixture.AcceptedRecord.OpenID);
        fixture.AssertCurrentBinding();
    }

    [Fact]
    public async Task Acceptance_save_failure_does_not_report_open_success()
    {
        var fixture = new Fixture { PersistAcceptance = false };
        fixture.Records.Add(fixture.Record());

        var result = await fixture.Open();

        Assert.NotEqual(1, result.Code);
        Assert.Equal(1, fixture.AcceptCalls);
    }

    [Fact]
    public async Task Invalid_retry_does_not_refresh_accepted_time()
    {
        var fixture = new Fixture();
        fixture.Records.Add(fixture.Record());
        fixture.Request.UserId = "other-uid";

        Assert.NotEqual(1, (await fixture.Open()).Code);
        Assert.Equal(0, fixture.AcceptCalls);
    }

    [Fact]
    public async Task Binding_lost_during_member_open_does_not_record_acceptance()
    {
        var fixture = new Fixture { Card = null };
        fixture.Operations.PostCard = _ =>
        {
            fixture.Card = new MallCard { CardTypeID = 760, CardNo = "current-card", Status = Status.Normal };
            foreach (var binding in fixture.Bindings) binding.Status = Status.Deleted;
            return Task.FromResult(new UserLoginCModelResponse { Code = 1 });
        };

        Assert.NotEqual(1, (await fixture.Open()).Code);
        Assert.Equal(0, fixture.AcceptCalls);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Group_member_is_activated_before_new_member_checks_on_first_open_and_retry(bool retry)
    {
        var f = new Fixture();
        var existing = f.Card;
        f.Card = null;
        if (retry) f.Records.Add(f.Record());
        var scope = AliPayGroupCardTests.Scope(f.Request.MallID);
        scope.TemplateID = f.Request.TemplateId;
        f.Request.AuthAppID = scope.AuthAppID;
        f.Request.ISVAppID = scope.ISVAppID;
        f.Operations.LoadScope = _ => Task.FromResult(scope);
        f.Operations.FindGroupMember = (_, _) => Task.FromResult(existing);
        var activations = 0;
        f.Operations.ActivateMember = (_, _) => { activations++; f.Card = existing; return Task.FromResult(existing); };
        f.Operations.WithGroupLock = (_, _, action) => action();
        var result = await f.Open();
        Assert.Equal(1, result.Code);
        Assert.Equal(1, activations);
        Assert.Equal(0, f.PostCalls);
        Assert.Equal(existing.CardNo, result.Data.CardInfo.ExternalCardNo);
        if (!retry) Assert.False(result.Data.OpenCardExtInfo.IsNewMember);
        Assert.Equal(scope.AuthAppID, Assert.Single(f.Records).AliPayAuthAppID);
        Assert.Equal(scope.ISVAppID, f.AcceptedRecord.AliPayISVAppID);
    }

    [Fact]
    public async Task Incomplete_group_activation_requests_retry_without_creating_a_second_member()
    {
        var f = new Fixture(); var member = f.Card; f.Card = null;
        var scope = AliPayGroupCardTests.Scope(f.Request.MallID); scope.TemplateID = f.Request.TemplateId;
        f.Request.AuthAppID = scope.AuthAppID; f.Request.ISVAppID = scope.ISVAppID;
        f.Operations.LoadScope = _ => Task.FromResult(scope);
        f.Operations.FindGroupMember = (_, _) => Task.FromResult(member);
        f.Operations.ActivateMember = (_, _) => Task.FromResult<MallCard>(null);
        Assert.NotEqual(1, (await f.Open()).Code);
        Assert.Equal(0, f.PostCalls);
        Assert.Equal(0, f.BindCalls);
    }

    [Theory]
    [InlineData("merchant")]
    [InlineData("isv")]
    [InlineData("template")]
    public async Task Group_spi_identity_mismatch_rejects_before_binding_or_opening(string mismatch)
    {
        var f = new Fixture(); var scope = AliPayGroupCardTests.Scope(f.Request.MallID);
        scope.TemplateID = f.Request.TemplateId;
        f.Request.AuthAppID = mismatch == "merchant" ? "other" : scope.AuthAppID;
        f.Request.ISVAppID = mismatch == "isv" ? "other" : scope.ISVAppID;
        if (mismatch == "template") scope.TemplateID = "other";
        f.Operations.LoadScope = _ => Task.FromResult(scope);
        Assert.NotEqual(1, (await f.Open()).Code);
        Assert.Equal(0, f.BindCalls);
        Assert.Equal(0, f.PostCalls);
        Assert.Empty(f.Records);
    }

    private sealed class Fixture
    {
        public const string AlipayUid = "2088012736864876";
        private const long MallId = 11358;
        private const long UserId = 5028177;
        private const long ProjectId = 15415;
        public User User = new() { ID = UserId, ProjectType = ProjectId, Mobile = "18721636793", Status = Status.Normal };
        public MallCard Card = new() { ID = 3238086, MallID = MallId, UID = UserId, IsBindUser = true, CardTypeID = 760, CardNo = "20260000001795", CardTitle = "银卡", Status = Status.Normal, CreateTime = new DateTime(2026, 10, 29, 18, 21, 45) };
        public MemberCardConfig CardConfig = new() { ID = 760, MallID = MallId, Title = "银卡", Status = Status.Normal };
        public int TitleReads;
        public readonly List<UserSNSInfo> Bindings = new();
        public readonly List<MallCardDistributeRecord> Records = new();
        public int BindCalls;
        public int PostCalls;
        public int ResetRewriteCalls;
        public bool PendingOpen;
        public bool PersistRewriteReset = true;
        public int AcceptCalls;
        public DateTime AcceptedAt;
        public MallCardDistributeRecord AcceptedRecord;
        public bool PersistAcceptance = true;
        public bool PersistBinding = true;
        public readonly AliPayOpenCardRequest Request = new()
        {
            MallID = MallId, UserId = AlipayUid, TemplateId = "20261027000000006503350000300314",
            OutString = $"{MallId}$10004$$21$2$0$",
            BizCardNo = "000000000000000000000009042587",
            UserInfo = "[{\"OPEN_FORM_FIELD_NAME\":\"eric\"},{\"OPEN_FORM_FIELD_GENDER\":\"男\"},{\"OPEN_FORM_FIELD_MOBILE\":\"18721636793\"}]"
        };
        public readonly AliPayOpenCardOperations Operations;

        public Fixture()
        {
            Operations = new AliPayOpenCardOperations
            {
                LoadScope = _ => Task.FromResult<Mc.ClientUser.ThirdPartAgentOnline.AliPayCardScope>(null),
                LoadConfig = _ => Task.FromResult(new AliPayCRMConfig { MallID = MallId, CardVersion = 31 }),
                LoadMallConfig = _ => Task.FromResult(new MallConfig { MallID = MallId, CRMSNSTypeList = new() { SNSType.AliPay } }),
                LoadMall = _ => Task.FromResult(new MallEntity { ID = MallId, Status = Status.Normal }),
                LoadProject = _ => Task.FromResult(new ProjectConfig { ID = ProjectId, IDList = new() { MallId } }),
                LoadTemplate = _ => Task.FromResult(new MemberCardConfigSNS { RefID = Request.TemplateId }),
                LoadRecord = (_, biz) => Task.FromResult(Records.SingleOrDefault(t => t.MsgID == biz)),
                FindUser = (project, mobile) => Task.FromResult(User != null && User.ProjectType == project && User.Mobile == mobile && User.Status != Status.Deleted ? User : null),
                LoadUser = _ => Task.FromResult(User),
                LoadCard = (_, _, status) => Task.FromResult(Card?.Status == status ? Card : null),
                HasPendingOpenCard = (_, uid, mobile) =>
                {
                    Assert.Equal(User.ID, uid);
                    Assert.Equal(User.Mobile, mobile);
                    return Task.FromResult(PendingOpen);
                },
                ResetExternalCardRewrite = (record, _) =>
                {
                    Assert.True(record.ExternalCardRewritten);
                    Assert.Same(Assert.Single(Records), record);
                    ResetRewriteCalls++;
                    return Task.FromResult(PersistRewriteReset);
                },
                LoadUserInfo = _ => Task.FromResult<UserInfo>(null),
                LoadCardTitle = (mall, cardTypeId) =>
                {
                    TitleReads++;
                    return Task.FromResult(CardConfig?.MallID == mall && CardConfig.ID == cardTypeId
                        && CardConfig.Status == Status.Normal ? CardConfig.Title : null);
                },
                LoadDefaultTitle = _ => Task.FromResult("银卡"),
                NextUserId = () => throw new Exception("existing user must not be created"),
                AddUser = _ => throw new Exception("existing user must not be created"),
                NextRecordId = () => Task.FromResult(108L),
                InsertRecord = record => { Records.Add(record); return Task.CompletedTask; },
                LoadBinding = (_, uid, oauth) => Task.FromResult(Bindings.FirstOrDefault(t => t.UserID == uid && t.OauthID == oauth && t.Status == Status.Normal)),
                BindUser = (project, mall, uid, oauth) =>
                {
                    Assert.Equal(ProjectId, project);
                    Assert.Equal(MallId, mall);
                    Assert.Equal(UserId, uid);
                    Assert.Equal(AlipayUid, oauth);
                    BindCalls++;
                    if (PersistBinding && !Bindings.Any(t => t.OauthID == oauth && t.Status == Status.Normal))
                    {
                        foreach (var old in Bindings.Where(t => t.Status == Status.Normal)) old.Status = Status.Deleted;
                        Bindings.Add(Binding(oauth, Status.Normal));
                    }
                    return Task.CompletedTask;
                },
                PostCard = request =>
                {
                    AssertCurrentBinding();
                    Assert.Equal(1, BindCalls);
                    Assert.Equal(AlipayUid, request.MallCardPostCModel.OauthID);
                    PostCalls++;
                    Card = new MallCard { MallID = MallId, UID = UserId, Status = Status.Normal, IsBindUser = true, CardTypeID = 760, CardNo = "20260000001795" };
                    return Task.FromResult(new UserLoginCModelResponse { Code = 1 });
                },
                InterceptRegister = (_, _) => { },
                Trace = (_, _) => { }
            };
            Operations.MarkOpenAccepted = (record, acceptedAt) =>
                {
                    AssertCurrentBinding();
                    AcceptCalls++;
                    AcceptedRecord = record;
                    AcceptedAt = acceptedAt;
                    return Task.FromResult(PersistAcceptance);
                };
        }

        public Task<ResponseModel<AliPayOpenCardResponse>> Open() => AliPayOpenCardService.OpenCard(Request, Operations);
        public void RequireBirthday() => Operations.LoadConfig = _ => Task.FromResult(new AliPayCRMConfig
        {
            MallID = MallId,
            CardVersion = 31,
            AliPayOpenCardFieldList = new() { new() { Field = AliPayOpenCardField.Birthday, IsOpenCard = true, IsMust = true } }
        });
        public UserSNSInfo Binding(string oauth, Status status) => new() { MallID = MallId, ProjectType = ProjectId, UserID = UserId, UserID_Bac = UserId, SNSEnum = SNSType.AliPay, OauthID = oauth, Status = status };
        public MallCardDistributeRecord Record() => new() { ID = 108, MallID = MallId, UserID = UserId, SNSType = SNSType.AliPay, MsgID = Request.BizCardNo, OpenID = AlipayUid, RefID = "ALI202610291800000000107", IsNewMember = true, Status = Status.Normal };
        public void AssertCurrentBinding() => Assert.Equal(AlipayUid, Assert.Single(Bindings.Where(t => t.Status == Status.Normal)).OauthID);
    }
}
