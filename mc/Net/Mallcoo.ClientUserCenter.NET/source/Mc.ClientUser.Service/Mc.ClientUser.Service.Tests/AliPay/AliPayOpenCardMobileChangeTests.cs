using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util.AliPay;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Xunit;
using MallConfig = Mc.Mall.Entity.MallConfig;
using MallEntity = Mc.Mall.Entity.Mall;
using User = Mc.Mall.Entity.User;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayOpenCardMobileChangeTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task Changed_mobile_uses_current_out_string_channels_for_new_membership(bool newUser, bool processing)
    {
        var fixture = new Fixture { Processing = processing };
        fixture.Request.MallID = 99999;
        fixture.Request.OutString = $"{Fixture.MallId}$12345$NFC-campaign$27$2$1$box";
        fixture.Cards.Remove(Fixture.NewUserId);
        if (newUser) fixture.Users.Remove(Fixture.NewUserId);
        var post = fixture.Operations.PostCard;
        fixture.Operations.PostCard = request =>
        {
            Assert.Equal(Fixture.MallId, request.MallCardPostCModel.MallID);
            Assert.Equal(DataSource.AliPayNFC, request.MallCardPostCModel.DataSource);
            Assert.Equal(12345, request.MallCardPostCModel.BusinessSourceID);
            Assert.Equal("NFC-campaign", request.MallCardPostCModel.BusinessSourceData);
            return post(request);
        };

        var result = await fixture.Open();

        Assert.Equal(1, result.Code);
        Assert.Equal(1, fixture.PostCalls);
        fixture.AssertNewOwner(result.Data.CardInfo.ExternalCardNo, true);
        if (newUser)
        {
            Assert.Equal(DataSource.AliPayNFC, fixture.Users[Fixture.NewUserId].DataSource);
            Assert.Equal(12345, fixture.Users[Fixture.NewUserId].BusinessSourceID);
            Assert.Equal("NFC-campaign", fixture.Users[Fixture.NewUserId].BusinessSourceData);
        }
    }

    [Theory]
    [InlineData("missing", false)]
    [InlineData("missing", true)]
    [InlineData("deleted", false)]
    [InlineData("deleted", true)]
    [InlineData("logged-off", false)]
    [InlineData("logged-off", true)]
    [InlineData("logged-off-only", false)]
    public async Task Unavailable_original_user_uses_current_member_and_clears_previous_local_relation(string reason, bool sameMobile)
    {
        var fixture = new Fixture();
        if (sameMobile) fixture.Users[Fixture.OldUserId].Mobile = Fixture.NewMobile;
        fixture.MakeOriginalUserUnavailable(reason);
        var old = fixture.Relation(Fixture.OldUserId);
        fixture.Relations.Add(old);

        var result = await fixture.Open();

        Assert.Equal(1, result.Code);
        Assert.Equal("new-member-card", result.Data.CardInfo.ExternalCardNo);
        fixture.AssertNewOwner("new-member-card", false);
        Assert.Equal(0, fixture.PostCalls);
        Assert.Equal(0, fixture.AddCalls);
        Assert.Equal(Status.Deleted, old.Status);
        Assert.Equal(1, fixture.ClearCalls);
        if (fixture.Users.TryGetValue(Fixture.OldUserId, out var original))
        {
            Assert.Equal(reason == "logged-off-only" ? Status.Normal : Status.Deleted, original.Status);
            Assert.Equal(sameMobile ? Fixture.NewMobile : "18721636793", original.Mobile);
        }
    }

    [Theory]
    [InlineData("missing", false)]
    [InlineData("missing", true)]
    [InlineData("deleted", false)]
    [InlineData("deleted", true)]
    [InlineData("logged-off", false)]
    [InlineData("logged-off", true)]
    public async Task Unavailable_original_user_can_register_again_with_same_mobile_and_open_new_card(string reason, bool processing)
    {
        var fixture = new Fixture();
        fixture.Users[Fixture.OldUserId].Mobile = Fixture.NewMobile;
        fixture.MakeOriginalUserUnavailable(reason);
        fixture.Users.Remove(Fixture.NewUserId);
        fixture.Cards.Remove(Fixture.NewUserId);
        fixture.Processing = processing;

        var result = await fixture.Open();

        Assert.Equal(1, result.Code);
        var externalNo = result.Data.CardInfo.ExternalCardNo;
        if (processing) Assert.True(AliPayOpenCardRules.IsFakeCardNo(externalNo));
        else Assert.Equal("new-member-card", externalNo);
        Assert.NotEqual("old-member-card", externalNo);
        fixture.AssertNewOwner(externalNo, true);
        Assert.Equal(1, fixture.PostCalls);
        Assert.Equal(1, fixture.AddCalls);
        Assert.Equal(Status.Normal, fixture.Users[Fixture.NewUserId].Status);
        Assert.False(fixture.Users[Fixture.NewUserId].IsUserLoginOff);
    }

    [Theory]
    [InlineData("uid")]
    [InlineData("project")]
    [InlineData("template")]
    [InlineData("blacklist")]
    [InlineData("user-freeze")]
    [InlineData("card-freeze")]
    [InlineData("logged-off")]
    [InlineData("required")]
    [InlineData("deleted-record")]
    [InlineData("empty-mobile")]
    public async Task Unavailable_original_user_does_not_bypass_current_open_validation(string reason)
    {
        var fixture = new Fixture();
        fixture.MakeOriginalUserUnavailable("deleted");
        if (reason == "uid") fixture.Request.UserId = "another-uid";
        if (reason == "project") fixture.Users[Fixture.OldUserId].ProjectType++;
        if (reason == "template") fixture.Operations.LoadTemplate = _ => Task.FromResult(new MemberCardConfigSNS { RefID = "another-template" });
        if (reason == "blacklist") fixture.Operations.InterceptRegister = (_, _) => throw new AliPayOpenCardBlacklistException(20, "blocked");
        if (reason == "user-freeze") fixture.Users[Fixture.NewUserId].Status = Status.Freezed;
        if (reason == "card-freeze") fixture.Cards[Fixture.NewUserId].Status = Status.Freezed;
        if (reason == "logged-off") fixture.Users[Fixture.NewUserId].IsUserLoginOff = true;
        if (reason == "required")
        {
            fixture.Cards.Remove(Fixture.NewUserId);
            fixture.Config.AliPayOpenCardFieldList = new() { new() { Field = AliPayOpenCardField.Birthday, IsOpenCard = true, IsMust = true } };
        }
        if (reason == "deleted-record") fixture.Previous.Status = Status.Deleted;
        if (reason == "empty-mobile") fixture.Request.UserInfo = "[]";

        var result = await fixture.Open();

        Assert.NotEqual(1, result.Code);
        Assert.Equal(0, fixture.BindCalls);
        Assert.Equal(0, fixture.PostCalls);
        Assert.Equal(0, fixture.AcceptCalls);
        Assert.Equal(0, fixture.ClearCalls);
        Assert.Equal(Fixture.OldUserId, Assert.Single(fixture.Records).UserID);
        if (reason is "uid" or "project" or "template" or "empty-mobile") Assert.Equal(CodeEnum.ParamsError.GetValue(), result.Code);
        if (reason == "blacklist") Assert.Equal("blocked", result.Message);
        if (reason == "required") Assert.Equal("开卡必填字段不满足", result.Message);
    }

    [Fact]
    public async Task Logged_off_current_user_is_not_reactivated_when_original_record_is_unavailable()
    {
        var fixture = new Fixture();
        fixture.Users[Fixture.OldUserId].Mobile = Fixture.NewMobile;
        fixture.MakeOriginalUserUnavailable("logged-off-only");
        fixture.Users.Remove(Fixture.NewUserId);
        fixture.Cards.Remove(Fixture.NewUserId);

        var result = await fixture.Open();

        Assert.Equal("开卡用户不可用", result.Message);
        Assert.NotEqual(1, result.Code);
        Assert.Equal(0, fixture.AddCalls);
        Assert.Equal(0, fixture.BindCalls);
        Assert.Equal(0, fixture.PostCalls);
        Assert.True(fixture.Users[Fixture.OldUserId].IsUserLoginOff);
        Assert.Equal(Fixture.OldUserId, Assert.Single(fixture.Records).UserID);
    }

    [Theory]
    [InlineData("record")]
    [InlineData("acceptance")]
    [InlineData("binding")]
    public async Task Unavailable_original_user_does_not_report_success_when_binding_or_record_save_fails(string failure)
    {
        var fixture = new Fixture();
        fixture.MakeOriginalUserUnavailable("missing");
        fixture.PersistRecord = failure != "record";
        fixture.PersistAcceptance = failure != "acceptance";
        if (failure == "binding") fixture.Operations.BindUser = (_, _, _, _) => Task.CompletedTask;
        var old = fixture.Relation(Fixture.OldUserId);
        fixture.Relations.Add(old);

        var result = await fixture.Open();

        Assert.NotEqual(1, result.Code);
        Assert.Equal(Status.Normal, old.Status);
        Assert.Equal(0, fixture.ClearCalls);
        if (failure != "acceptance") Assert.Equal(Fixture.OldUserId, Assert.Single(fixture.Records).UserID);
    }

    [Fact]
    public async Task Reopened_after_original_user_deletion_retries_without_registering_or_opening_again()
    {
        var fixture = new Fixture();
        fixture.Users[Fixture.OldUserId].Mobile = Fixture.NewMobile;
        fixture.MakeOriginalUserUnavailable("deleted");
        fixture.Users.Remove(Fixture.NewUserId);
        fixture.Cards.Remove(Fixture.NewUserId);
        fixture.Processing = true;
        var first = await fixture.Open();
        Assert.Equal(1, first.Code);

        var retry = await fixture.Open();

        Assert.Equal(1, retry.Code);
        Assert.Equal(first.Data.CardInfo.ExternalCardNo, retry.Data.CardInfo.ExternalCardNo);
        Assert.Equal(1, fixture.AddCalls);
        Assert.Equal(1, fixture.PostCalls);
        Assert.Single(fixture.Records);
        Assert.Equal(Fixture.OldUserId, fixture.Records.Single().UserID_Bac);
    }

    [Fact]
    public async Task Changed_mobile_uses_existing_member_and_moves_open_record()
    {
        var fixture = new Fixture();

        var result = await fixture.Open();

        Assert.Equal(1, result.Code);
        Assert.Equal("new-member-card", result.Data.CardInfo.ExternalCardNo);
        Assert.False(result.Data.OpenCardExtInfo.IsNewMember);
        fixture.AssertNewOwner("new-member-card", false);
        Assert.Equal(0, fixture.PostCalls);
        Assert.Equal(0, fixture.AddCalls);
        Assert.Equal("18721636793", fixture.Users[Fixture.OldUserId].Mobile);
        Assert.Equal(Status.Normal, fixture.Cards[Fixture.OldUserId].Status);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Changed_mobile_creates_user_and_opens_card_without_reusing_old_card(bool processing)
    {
        var fixture = new Fixture();
        fixture.Users.Remove(Fixture.NewUserId);
        fixture.Cards.Remove(Fixture.NewUserId);
        fixture.Processing = processing;

        var result = await fixture.Open();

        Assert.Equal(1, result.Code);
        var externalNo = result.Data.CardInfo.ExternalCardNo;
        if (processing) Assert.True(AliPayOpenCardRules.IsFakeCardNo(externalNo));
        else Assert.Equal("new-member-card", externalNo);
        Assert.NotEqual("old-member-card", externalNo);
        Assert.NotEqual(fixture.Previous.RefID, externalNo);
        Assert.True(result.Data.OpenCardExtInfo.IsNewMember);
        fixture.AssertNewOwner(externalNo, true);
        Assert.Equal(1, fixture.AddCalls);
        Assert.Equal(1, fixture.PostCalls);
        Assert.Equal(Fixture.NewMobile, fixture.Users[Fixture.NewUserId].Mobile);
    }

    [Fact]
    public async Task Changed_mobile_retries_keep_one_record_and_do_not_repeat_card_open()
    {
        var fixture = new Fixture();
        fixture.Users.Remove(Fixture.NewUserId);
        fixture.Cards.Remove(Fixture.NewUserId);
        fixture.Processing = true;
        var first = await fixture.Open();
        Assert.Equal(1, first.Code);
        fixture.Request.OutSerialNo = "second-request";

        var replay = await fixture.Open();

        Assert.Equal(1, replay.Code);
        Assert.Equal(first.Data.CardInfo.ExternalCardNo, replay.Data.CardInfo.ExternalCardNo);
        Assert.True(replay.Data.OpenCardExtInfo.IsNewMember);
        Assert.Equal(1, fixture.PostCalls);
        Assert.Equal(1, fixture.AddCalls);
        Assert.Single(fixture.Records);
        Assert.Equal(2, fixture.AcceptCalls);
    }

    [Fact]
    public async Task Changed_mobile_clears_only_previous_local_relations_for_same_mall_uid_and_card()
    {
        var fixture = new Fixture();
        var old = fixture.Relation(Fixture.OldUserId);
        fixture.Relations.Add(old);
        var retained = new[]
        {
            fixture.Relation(Fixture.NewUserId),
            fixture.Relation(Fixture.OldUserId),
            fixture.Relation(Fixture.OldUserId),
            fixture.Relation(Fixture.OldUserId),
            fixture.Relation(Fixture.OldUserId),
            fixture.Relation(Fixture.OldUserId)
        };
        retained[1].MallID++;
        retained[2].OpenID = "another-uid";
        retained[3].RefID = "another-card";
        retained[4].SNSType = SNSType.WeiXin;
        retained[5].CreateTime = DateTime.Now.AddHours(1);
        fixture.Relations.AddRange(retained);

        var result = await fixture.Open();

        Assert.Equal(1, result.Code);
        Assert.Equal(Status.Deleted, old.Status);
        Assert.All(retained, t => Assert.Equal(Status.Normal, t.Status));
        Assert.Equal(1, fixture.ClearCalls);
    }

    [Theory]
    [InlineData("record")]
    [InlineData("acceptance")]
    [InlineData("binding")]
    public async Task Changed_mobile_does_not_report_success_or_clear_relations_when_persistence_fails(string failure)
    {
        var fixture = new Fixture();
        fixture.PersistRecord = failure != "record";
        fixture.PersistAcceptance = failure != "acceptance";
        if (failure == "binding") fixture.Operations.BindUser = (_, _, _, _) => Task.CompletedTask;
        var old = fixture.Relation(Fixture.OldUserId);
        fixture.Relations.Add(old);

        var result = await fixture.Open();

        Assert.NotEqual(1, result.Code);
        Assert.Equal(Status.Normal, old.Status);
        Assert.Equal(0, fixture.ClearCalls);
        if (failure != "acceptance") Assert.Equal(Fixture.OldUserId, Assert.Single(fixture.Records).UserID);
    }

    [Fact]
    public async Task Changed_mobile_is_checked_against_blacklist_using_current_mobile()
    {
        var fixture = new Fixture();
        var checkedMobile = false;
        fixture.Operations.InterceptRegister = (mall, mobile) =>
        {
            Assert.Equal(Fixture.MallId, mall);
            Assert.Equal(Fixture.NewMobile, mobile);
            checkedMobile = true;
            throw new AliPayOpenCardBlacklistException(20, "blocked");
        };

        var result = await fixture.Open();

        Assert.True(checkedMobile);
        Assert.NotEqual(1, result.Code);
        Assert.Equal(0, fixture.BindCalls);
        Assert.Equal(Fixture.OldUserId, Assert.Single(fixture.Records).UserID);
    }

    [Fact]
    public async Task Changed_mobile_retry_after_acceptance_failure_clears_previous_local_relations()
    {
        var fixture = new Fixture { PersistAcceptance = false };
        var old = fixture.Relation(Fixture.OldUserId);
        fixture.Relations.Add(old);
        Assert.NotEqual(1, (await fixture.Open()).Code);
        Assert.Equal(Fixture.NewUserId, fixture.Records.Single().UserID);
        Assert.Equal(Status.Normal, old.Status);
        fixture.PersistAcceptance = true;

        Assert.Equal(1, (await fixture.Open()).Code);

        Assert.Equal(Status.Deleted, old.Status);
        Assert.Equal(1, fixture.ClearCalls);
        Assert.Equal(0, fixture.PostCalls);
    }

    [Theory]
    [InlineData("uid")]
    [InlineData("project")]
    [InlineData("user-freeze")]
    [InlineData("card-freeze")]
    [InlineData("logged-off")]
    [InlineData("required")]
    [InlineData("template")]
    public async Task Invalid_mobile_change_does_not_move_binding_or_record(string reason)
    {
        var fixture = new Fixture();
        if (reason == "uid") fixture.Request.UserId = "another-uid";
        if (reason == "project") fixture.Users[Fixture.OldUserId].ProjectType++;
        if (reason == "user-freeze") fixture.Users[Fixture.NewUserId].Status = Status.Freezed;
        if (reason == "card-freeze") fixture.Cards[Fixture.NewUserId].Status = Status.Freezed;
        if (reason == "logged-off") fixture.Users[Fixture.NewUserId].IsUserLoginOff = true;
        if (reason == "required")
        {
            fixture.Cards.Remove(Fixture.NewUserId);
            fixture.Config.AliPayOpenCardFieldList = new() { new() { Field = AliPayOpenCardField.Birthday, IsOpenCard = true, IsMust = true } };
        }
        if (reason == "template") fixture.Operations.LoadTemplate = _ => Task.FromResult(new MemberCardConfigSNS { RefID = "another-template" });

        var result = await fixture.Open();

        Assert.NotEqual(1, result.Code);
        Assert.Equal(0, fixture.BindCalls);
        Assert.Equal(0, fixture.PostCalls);
        Assert.Equal(0, fixture.AcceptCalls);
        Assert.Equal(Fixture.OldUserId, Assert.Single(fixture.Records).UserID);
        Assert.Equal(Fixture.OldUserId, Assert.Single(fixture.Bindings.Where(t => t.Status == Status.Normal)).UserID);
    }

    private sealed class Fixture
    {
        public const long MallId = 11358;
        public const long ProjectId = 15415;
        public const long OldUserId = 5028177;
        public const long NewUserId = 5028178;
        public const string AlipayUid = "2088012736864876";
        public const string NewMobile = "13800000000";
        public readonly Dictionary<long, User> Users = new()
        {
            [OldUserId] = new() { ID = OldUserId, ProjectType = ProjectId, Mobile = "18721636793", Status = Status.Normal },
            [NewUserId] = new() { ID = NewUserId, ProjectType = ProjectId, Mobile = NewMobile, Status = Status.Normal }
        };
        public readonly Dictionary<long, MallCard> Cards = new()
        {
            [OldUserId] = new() { MallID = MallId, UID = OldUserId, IsBindUser = true, CardNo = "old-member-card", Status = Status.Normal },
            [NewUserId] = new() { MallID = MallId, UID = NewUserId, IsBindUser = true, CardNo = "new-member-card", Status = Status.Normal }
        };
        public readonly List<MallCardDistributeRecord> Records = new();
        public readonly List<UserSNSInfo> Bindings = new();
        public readonly List<MallCardSNS> Relations = new();
        public readonly AliPayCRMConfig Config = new() { MallID = MallId, CardVersion = 31 };
        public readonly AliPayOpenCardRequest Request = new()
        {
            MallID = MallId, UserId = AlipayUid, TemplateId = "current-template", BizCardNo = "alipay-biz-card",
            OutString = $"{MallId}$10004$$21$2$0$",
            OutSerialNo = "changed-mobile-request",
            UserInfo = "[{\"OPEN_FORM_FIELD_NAME\":\"test\"},{\"OPEN_FORM_FIELD_MOBILE\":\"13800000000\"}]"
        };
        public readonly MallCardDistributeRecord Previous;
        public readonly AliPayOpenCardOperations Operations;
        public int AddCalls;
        public int BindCalls;
        public int PostCalls;
        public int AcceptCalls;
        public int ClearCalls;
        public bool PersistRecord = true;
        public bool PersistAcceptance = true;
        public bool Processing;

        public Fixture()
        {
            Previous = new MallCardDistributeRecord
            {
                ID = 108, MallID = MallId, UserID = OldUserId, OpenID = AlipayUid, SNSType = SNSType.AliPay,
                MsgID = Request.BizCardNo, RefID = "ALI202610291800000000107", IsNewMember = true,
                ExternalCardRewritten = true, AliPayLastOpenAcceptedAt = DateTime.Now.AddDays(-1)
            };
            Records.Add(Previous);
            Bindings.Add(new UserSNSInfo { MallID = MallId, UserID = OldUserId, ProjectType = ProjectId, OauthID = AlipayUid, SNSEnum = SNSType.AliPay, Status = Status.Normal });
            Operations = new AliPayOpenCardOperations
            {
                LoadScope = _ => Task.FromResult<Mc.ClientUser.ThirdPartAgentOnline.AliPayCardScope>(null),
                LoadConfig = _ => Task.FromResult(Config),
                LoadMallConfig = _ => Task.FromResult(new MallConfig { MallID = MallId, CRMSNSTypeList = new() { SNSType.AliPay } }),
                LoadMall = _ => Task.FromResult(new MallEntity { ID = MallId, Status = Status.Normal }),
                LoadProject = _ => Task.FromResult(new ProjectConfig { ID = ProjectId, IDList = new() { MallId } }),
                LoadTemplate = _ => Task.FromResult(new MemberCardConfigSNS { RefID = Request.TemplateId }),
                LoadRecord = (mall, biz) => Task.FromResult(Records.SingleOrDefault(t => t.MallID == mall && t.MsgID == biz)),
                LoadUser = uid => Task.FromResult(Users.GetValueOrDefault(uid)),
                FindUser = (project, mobile) => Task.FromResult(Users.Values.SingleOrDefault(t => t.ProjectType == project && t.Mobile == mobile && t.Status != Status.Deleted)),
                NextUserId = () => Task.FromResult(NewUserId),
                AddUser = user => { AddCalls++; Users.Add(user.ID, user); return Task.FromResult(new ResponseModel { Code = 1 }); },
                LoadCard = (mall, uid, status) => Task.FromResult(Cards.TryGetValue(uid, out var card) && card.MallID == mall && card.Status == status ? card : null),
                HasPendingOpenCard = (_, _, _) => Task.FromResult(Processing && PostCalls > 0),
                LoadUserInfo = _ => Task.FromResult<UserInfo>(null),
                LoadCardTitle = (_, _) => Task.FromResult("银卡"),
                LoadDefaultTitle = _ => Task.FromResult("银卡"),
                NextRecordId = () => Task.FromResult(109L),
                InsertRecord = _ => throw new Exception("same BizCardNo must keep the existing record"),
                ReplaceRecord = (previous, record) =>
                {
                    Assert.Equal(OldUserId, previous.UserID);
                    Assert.Equal(NewUserId, record.UserID);
                    Assert.Equal(previous.ID, record.ID);
                    if (!PersistRecord) return Task.FromResult(false);
                    Records[Records.IndexOf(previous)] = record;
                    return Task.FromResult(true);
                },
                ClearPreviousCardRelations = (record, acceptedAt) =>
                {
                    Assert.Equal(NewUserId, Records.Single().UserID);
                    Assert.Equal(acceptedAt, Records.Single().AliPayLastOpenAcceptedAt);
                    ClearCalls++;
                    foreach (var sns in Relations.Where(t => t.MallID == record.MallID && t.UserID != record.UserID
                        && t.OpenID == record.OpenID && t.RefID == record.MsgID && t.SNSType == SNSType.AliPay
                        && t.Status == Status.Normal && t.CreateTime < acceptedAt)) sns.Status = Status.Deleted;
                    return Task.CompletedTask;
                },
                BindUser = (project, mall, uid, oauth) =>
                {
                    Assert.Equal(ProjectId, project);
                    Assert.Equal(MallId, mall);
                    Assert.Equal(NewUserId, uid);
                    Assert.Equal(AlipayUid, oauth);
                    BindCalls++;
                    var binding = Bindings.Single(t => t.OauthID == oauth && t.Status == Status.Normal);
                    binding.UserID_Bac = binding.UserID;
                    binding.UserID = uid;
                    return Task.CompletedTask;
                },
                LoadBinding = (mall, uid, oauth) => Task.FromResult(Bindings.SingleOrDefault(t => t.MallID == mall && t.UserID == uid && t.OauthID == oauth && t.SNSEnum == SNSType.AliPay && t.Status == Status.Normal)),
                PostCard = request =>
                {
                    Assert.Equal(NewUserId, request.MallCardPostCModel.UID);
                    Assert.Equal(NewMobile, request.MallCardPostCModel.Mobile);
                    Assert.Equal(AlipayUid, request.MallCardPostCModel.OauthID);
                    Assert.Equal(NewUserId, Bindings.Single(t => t.Status == Status.Normal).UserID);
                    PostCalls++;
                    if (!Processing) Cards.Add(NewUserId, new MallCard { MallID = MallId, UID = NewUserId, IsBindUser = true, CardNo = "new-member-card", Status = Status.Normal });
                    return Task.FromResult(new UserLoginCModelResponse { Code = Processing ? CodeEnum.MallCardOpenProcessing.GetValue() : 1 });
                },
                MarkOpenAccepted = (record, acceptedAt) =>
                {
                    Assert.Equal(NewUserId, record.UserID);
                    Assert.Equal(NewUserId, Bindings.Single(t => t.Status == Status.Normal).UserID);
                    AcceptCalls++;
                    if (PersistAcceptance) record.AliPayLastOpenAcceptedAt = acceptedAt;
                    return Task.FromResult(PersistAcceptance);
                },
                InterceptRegister = (_, _) => { },
                Trace = (_, _) => { }
            };
        }

        public Task<ResponseModel<AliPayOpenCardResponse>> Open() => AliPayOpenCardService.OpenCard(Request, Operations);

        public void MakeOriginalUserUnavailable(string reason)
        {
            if (reason == "missing") Users.Remove(OldUserId);
            else
            {
                Users[OldUserId].Status = reason == "logged-off-only" ? Status.Normal : Status.Deleted;
                Users[OldUserId].IsUserLoginOff = reason is "logged-off" or "logged-off-only";
            }
        }

        public MallCardSNS Relation(long userId) => new()
        {
            MallID = MallId, UserID = userId, OpenID = AlipayUid, RefID = Request.BizCardNo,
            SNSType = SNSType.AliPay, Status = Status.Normal, CreateTime = DateTime.Now.AddHours(-1)
        };

        public void AssertNewOwner(string externalNo, bool isNewMember)
        {
            var record = Assert.Single(Records);
            Assert.Equal(Previous.ID, record.ID);
            Assert.Equal(NewUserId, record.UserID);
            Assert.Equal(OldUserId, record.UserID_Bac);
            Assert.Equal(AlipayUid, record.OpenID);
            Assert.Equal(Request.BizCardNo, record.MsgID);
            Assert.Equal(externalNo, record.RefID);
            Assert.Equal(isNewMember, record.IsNewMember);
            Assert.False(record.ExternalCardRewritten);
            Assert.True(record.AliPayLastOpenAcceptedAt > Previous.AliPayLastOpenAcceptedAt);
            Assert.Equal(NewUserId, Assert.Single(Bindings.Where(t => t.Status == Status.Normal)).UserID);
            Assert.Equal(1, AcceptCalls);
        }
    }
}
