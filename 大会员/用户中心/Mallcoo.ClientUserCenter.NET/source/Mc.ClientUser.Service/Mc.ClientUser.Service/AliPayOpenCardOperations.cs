using System;
using System.Threading.Tasks;
using Mc.ClientUser.Business;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using Raven.Rpc.Tracing.Helpers;
using MallEntity = Mc.Mall.Entity.Mall;
using MallConfig = Mc.Mall.Entity.MallConfig;
using User = Mc.Mall.Entity.User;

namespace Mc.ClientUser.Service
{
    internal sealed class AliPayOpenCardOperations
    {
        public AliPayCardScope Scope { get; set; }
        public Func<AliPayCardScope, string, Func<Task<bool>>, Task<bool>> WithGroupLock { get; set; }
            = AliPayGroupCardCoordinator.WithLockAsync;
        public Func<long, Task<AliPayCardScope>> LoadScope { get; set; } = AliPayCardScope.LoadAsync;
        public Func<AliPayCardScope, long, Task<MallCard>> FindGroupMember { get; set; } = AliPayGroupCardCoordinator.FindMemberAsync;
        public Func<long, long, Task<MallCard>> ActivateMember { get; set; } = async (mall, uid) =>
            await (await ThirdPartAgent.ThirdPartContext.GetUserHelper(mall)).ActiveMallCard(mall, uid, "", "", "");
        public Func<long, Task<AliPayCRMConfig>> LoadConfig { get; set; } = mall =>
            RepositoryContainer.Resolve<AliPayCRMConfigRepo>().GetAsync(t => t.MallID == mall);
        public Func<long, Task<MallConfig>> LoadMallConfig { get; set; } = mall =>
            RepositoryContainer.Resolve<MallConfigRepo>().GetAsync(t => t.MallID == mall);
        public Func<long, Task<MallEntity>> LoadMall { get; set; } = mall =>
            RepositoryContainer.Resolve<MallRepo>().GetAsync(t => t.ID == mall && t.Status == Status.Normal);
        public Func<long, Task<ProjectConfig>> LoadProject { get; set; } = mall =>
            RepositoryContainer.Resolve<ProjectConfigRepo>().GetAsync(t => t.IDList.Contains(mall));
        public Func<long, Task<MemberCardConfigSNS>> LoadTemplate { get; set; } = mall =>
            RepositoryContainer.Resolve<MemberCardConfigSNSRepo>().GetAsync(t => t.MallID == mall
                && t.SNSType == SNSType.AliPay && t.CardVersion == (int)AliPayCardVersion.V3_1
                && t.MemberCardConfigID == 0 && t.IsDeleted == false);
        public Func<long, string, Task<MallCardDistributeRecord>> LoadRecord { get; set; } = (mall, biz) =>
            RepositoryContainer.Resolve<MallCardDistributeRecordRepo>().GetByMsgAsync(mall, SNSType.AliPay, biz);
        public Func<long, string, Task<User>> FindUser { get; set; } = (project, mobile) =>
            RepositoryContainer.Resolve<UserRepo>().GetAsync(t => t.ProjectType == project && t.Mobile == mobile && t.Status != Status.Deleted);
        public Func<long, Task<User>> LoadUser { get; set; } = uid =>
            RepositoryContainer.Resolve<UserRepo>().GetAsync(t => t.ID == uid, readPreference: ReadPreference.Primary);
        public Func<Task<long>> NextUserId { get; set; } = () => RepositoryContainer.Resolve<UserRepo>().CreateIncIDAsync();
        public Func<User, Task<ResponseModel>> AddUser { get; set; } = UserBusniess.AddUser;
        public Func<long, long, Status, Task<MallCard>> LoadCard { get; set; } = (mall, uid, status) =>
            RepositoryContainer.Resolve<MallCardRepo>().GetAsync(t => t.MallID == mall && t.UID == uid
                && t.Status == status && t.IsBindUser == true, readPreference: ReadPreference.Primary);
        public Func<long, long, string, Task<bool>> HasPendingOpenCard { get; set; } = async (mall, uid, mobile) =>
            await RepositoryContainer.Resolve<AddMemberRepo>().GetAsync(t => t.MallID == mall && t.UID == uid
                && t.Mobile == mobile && t.Status == Status.Normal && t.SyncState == SyncState.Processing,
                readPreference: ReadPreference.Primary) != null;
        public Func<long, Task<UserInfo>> LoadUserInfo { get; set; } = uid =>
            RepositoryContainer.Resolve<UserInfoRepo>().GetAsync(t => t.UID == uid);
        public Func<long, long?, Task<string>> LoadCardTitle { get; set; } = (mall, cardTypeId) =>
            RepositoryContainer.Resolve<MemberCardConfigRepo>().GetNormalTitleAsync(mall, cardTypeId);
        public Func<long, Task<string>> LoadDefaultTitle { get; set; } = async mall =>
            (await RepositoryContainer.Resolve<MemberCardConfigRepo>().GetAsync(t => t.MallID == mall
                && t.IsDefault == true && t.Status == Status.Normal,
                readPreference: ReadPreference.Primary))?.Title ?? string.Empty;
        public Func<long, long, string, Task<UserSNSInfo>> LoadBinding { get; set; } = (mall, uid, oauth) =>
            RepositoryContainer.Resolve<UserSNSInfoRepo>().GetAsync(t => t.MallID == mall && t.UserID == uid
                && t.OauthID == oauth && t.SNSEnum == SNSType.AliPay && t.Status == Status.Normal,
                readPreference: ReadPreference.Primary);
        public Func<long, long, long, string, Task> BindUser { get; set; } = (project, mall, uid, oauth) =>
            UserBusniess.BindUserAndUserSNSInfo(project, mall, uid, oauth, SNSType.AliPay, notDelOpenID: oauth);
        public Func<MallCardPostRequestV2, Task<UserLoginCModelResponse>> PostCard { get; set; } = MallCardService.PostMallCard;
        public Func<Task<long>> NextRecordId { get; set; } = () => RepositoryContainer.Resolve<MallCardDistributeRecordRepo>().CreateIncIDAsync();
        public Func<MallCardDistributeRecord, Task> InsertRecord { get; set; } = async record =>
            await RepositoryContainer.Resolve<MallCardDistributeRecordRepo>().InsertAsync(record, writeConcern: WriteConcern.Acknowledged);
        public Func<MallCardDistributeRecord, DateTime, Task<bool>> ResetExternalCardRewrite { get; set; } = async (record, now) =>
        {
            var result = await RepositoryContainer.Resolve<MallCardDistributeRecordRepo>().UpdateOneAsync(
                t => t.ID == record.ID && t.MallID == record.MallID && t.UserID == record.UserID
                    && t.MsgID == record.MsgID && t.OpenID == record.OpenID && t.RefID == record.RefID
                    && t.UpdateTime == record.UpdateTime && t.AliPayLastOpenAcceptedAt == record.AliPayLastOpenAcceptedAt
                    && t.SNSType == SNSType.AliPay && t.Status == Status.Normal && t.ExternalCardRewritten == true,
                MallCardDistributeRecordRepo.Update.Set(t => t.ExternalCardRewritten, false)
                    .Max(t => t.UpdateTime, now), writeConcern: WriteConcern.WMajority);
            return result.MatchedCount == 1;
        };
        public Func<MallCardDistributeRecord, MallCardDistributeRecord, Task<bool>> ReplaceRecord { get; set; } = async (previous, record) =>
        {
            var result = await RepositoryContainer.Resolve<MallCardDistributeRecordRepo>().UpdateOneAsync(
                t => t.ID == previous.ID && t.MallID == previous.MallID && t.UserID == previous.UserID
                    && t.MsgID == previous.MsgID && t.OpenID == previous.OpenID && t.RefID == previous.RefID
                    && t.UpdateTime == previous.UpdateTime && t.AliPayLastOpenAcceptedAt == previous.AliPayLastOpenAcceptedAt
                    && t.SNSType == SNSType.AliPay && t.Status == Status.Normal,
                MallCardDistributeRecordRepo.Update.Set(t => t.UserID, record.UserID)
                    .Set(t => t.UserID_Bac, record.UserID_Bac).Set(t => t.RefID, record.RefID)
                    .Set(t => t.IsNewMember, record.IsNewMember).Set(t => t.ExternalCardRewritten, false)
                    .Set(t => t.AliPayAuthAppID, record.AliPayAuthAppID).Set(t => t.AliPayISVAppID, record.AliPayISVAppID)
                    .Set(t => t.AliPayTemplateID, record.AliPayTemplateID)
                    .Set(t => t.AliPayLastOpenAcceptedAt, (DateTime?)null).Set(t => t.UpdateTime, record.UpdateTime),
                writeConcern: WriteConcern.WMajority);
            return result.MatchedCount == 1;
        };
        public Func<MallCardDistributeRecord, DateTime, Task> ClearPreviousCardRelations { get; set; } = async (record, acceptedAt) =>
            await RepositoryContainer.Resolve<MallCardSNSRepo>().UpdateManyAsync(
                t => t.MallID == record.MallID && t.UserID != record.UserID && t.OpenID == record.OpenID
                    && t.RefID == record.MsgID && t.SNSType == SNSType.AliPay && t.Status == Status.Normal
                    && t.CreateTime < acceptedAt,
                MallCardSNSRepo.Update.Set(t => t.Status, Status.Deleted).Set(t => t.UpdateTime, acceptedAt),
                writeConcern: WriteConcern.WMajority);
        public Func<MallCardDistributeRecord, DateTime, Task<bool>> MarkOpenAccepted { get; set; } = async (record, acceptedAt) =>
        {
            var result = await RepositoryContainer.Resolve<MallCardDistributeRecordRepo>().UpdateOneAsync(
                t => t.ID == record.ID && t.MallID == record.MallID && t.UserID == record.UserID
                    && t.MsgID == record.MsgID && t.OpenID == record.OpenID && t.RefID == record.RefID
                    && (t.AliPayAuthAppID == null || t.AliPayAuthAppID == record.AliPayAuthAppID)
                    && (t.AliPayISVAppID == null || t.AliPayISVAppID == record.AliPayISVAppID)
                    && t.SNSType == SNSType.AliPay && t.Status == Status.Normal,
                MallCardDistributeRecordRepo.Update.Max(t => t.AliPayLastOpenAcceptedAt, (DateTime?)acceptedAt)
                    .Set(t => t.AliPayAuthAppID, record.AliPayAuthAppID)
                    .Set(t => t.AliPayISVAppID, record.AliPayISVAppID)
                    .Set(t => t.AliPayTemplateID, record.AliPayTemplateID)
                    .Max(t => t.UpdateTime, acceptedAt), writeConcern: WriteConcern.WMajority);
            return result.MatchedCount == 1;
        };
        public Action<long, string> InterceptRegister { get; set; } = AliPayOpenCardBlacklist.InterceptRegister;
        public Action<string, object> Trace { get; set; } = (key, value) => TracingHelper.AddTraceLogsExtensions(key, value);
    }
}
