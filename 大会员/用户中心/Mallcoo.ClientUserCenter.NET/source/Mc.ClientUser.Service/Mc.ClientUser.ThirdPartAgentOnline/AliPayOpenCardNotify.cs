using System;
using System.Linq;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util.AliPay;
using Mc.ClientUser.Util;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using NLog;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    public sealed class AliPayRewriteResult
    {
        public bool Attempted { get; set; }
        public bool Succeeded { get; set; }
        public bool Busy { get; set; }
    }

    public static class AliPayOpenCardNotify
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
        private static readonly AliPayCRMConfigRepo aliPayCRMConfigRepo = RepositoryContainer.Resolve<AliPayCRMConfigRepo>();
        private static readonly MallCardRepo mallCardRepo = RepositoryContainer.Resolve<MallCardRepo>();
        private static readonly MallCardSNSRepo mallCardSNSRepo = RepositoryContainer.Resolve<MallCardSNSRepo>();
        private static readonly MallCardDistributeRecordRepo distributeRecordRepo = RepositoryContainer.Resolve<MallCardDistributeRecordRepo>();
        private static readonly MemberCardConfigSNSRepo memberCardConfigSNSRepo = RepositoryContainer.Resolve<MemberCardConfigSNSRepo>();
        private static readonly MallCardSNSTaskRepo mallCardSNSTaskRepo = RepositoryContainer.Resolve<MallCardSNSTaskRepo>();

        public static Task<ResponseModel> OnCardOpened(ApliUserCardNotifyRequest request) => OnCardOpened(request, null);

        internal static async Task<ResponseModel> OnCardOpened(ApliUserCardNotifyRequest request, AliPayCardScope scope)
        {
            var result = new ResponseModel();
            if (request == null || request.Event_Code != "CARD_STATUS_CHANGE" || request.Card_Status != "NORMAL")
            {
                return result;
            }
            Loger.GetInstance.LogInfo("支付宝3.1开卡通知 Card_Status=" + request.Card_Status + " MallID=" + request.MallID + " Biz_Card_No=" + request.Biz_Card_No);
            var config = await aliPayCRMConfigRepo.GetAsync(t => t.MallID == request.MallID);
            var cardVersion = AliPayCardRules.ResolveCardVersion(config != null, config == null ? 0 : config.CardVersion);
            if (cardVersion != (int)AliPayCardVersion.V3_1)
            {
                return result;
            }

            var record = await distributeRecordRepo.GetByMsgAsync(request.MallID, SNSType.AliPay, request.Biz_Card_No);
            if (record == null || record.Status != Status.Normal || record.OpenID != request.AlipyUID)
            {
                Loger.GetInstance.LogError(new Exception("支付宝3.1开卡通知未找到有效幂等记录"), "MallID=" + request.MallID + " Biz_Card_No=" + request.Biz_Card_No);
                return new ResponseModel { Code = -1, Message = "支付宝开卡通知尚无有效领卡记录，请重试" };
            }
            if (!await mallCardSNSRepo.CanRestoreAliPayAsync(record)) return result;
            if (await RepositoryContainer.Resolve<UserSNSInfoRepo>().GetAsync(t => t.MallID == record.MallID
                && t.UserID == record.UserID && t.OauthID == record.OpenID && t.SNSEnum == SNSType.AliPay
                && t.Status == Status.Normal, readPreference: ReadPreference.Primary) == null) return result;

            var project = await memberCardConfigSNSRepo.GetAliPayProjectTemplateAsync(request.MallID);
            if (project == null || string.IsNullOrWhiteSpace(project.RefID))
            {
                Logger.Error("支付宝3.1开卡通知项目模板缺失 MallID=" + request.MallID);
                return new ResponseModel { Code = -1, Message = "支付宝3.1项目模板缺失" };
            }
            if (!string.IsNullOrEmpty(request.TemplateID) && project.RefID != request.TemplateID)
                return new ResponseModel { Code = -1, Message = "支付宝通知模板与当前项目不匹配" };
            var mallCardSNS = new MallCardSNS
            {
                MallID = request.MallID,
                UserID = record.UserID,
                RefID = request.Biz_Card_No,
                OpenID = request.AlipyUID,
                SNSType = SNSType.AliPay,
                AliPayAuthAppID = request.AuthAppID ?? record.AliPayAuthAppID,
                AliPayISVAppID = request.ISVAppID ?? record.AliPayISVAppID,
                AliPaySourceVersion = 31,
                AliPayAppliedTemplateID = project.RefID
            };
            var oldCards = await mallCardSNSRepo.GetListAsync(t => t.MallID == request.MallID
                && t.UserID == record.UserID && t.SNSType == SNSType.AliPay && t.Status == Status.Normal
                && t.RefID != record.MsgID, limit: 2, readPreference: ReadPreference.Primary);
            if (oldCards.Count > 1) return new ResponseModel { Code = -1, Message = "支付宝原卡关系不唯一" };
            MallCardSNS saved = null;
            if (oldCards.Count == 1)
            {
                var old = oldCards[0];
                if (!record.AliPayLastOpenAcceptedAt.HasValue || old.CreateTime >= record.AliPayLastOpenAcceptedAt)
                    return new ResponseModel { Code = -1, Message = "支付宝原卡关系已变化，请重试" };
                await AliPayGroupCardCoordinator.CheckLockAsync();
                if (old.AliPayMigrationPending || !string.IsNullOrEmpty(old.AliPayRequiredTemplateID))
                {
                    saved = await AliPayFailedMigrationReopen.TryReplaceAsync(scope, record, old, mallCardSNS);
                    if (saved == null)
                        return new ResponseModel { Code = -1, Message = "支付宝原卡关系已变化，请重试" };
                    Logger.Info("支付宝重新开卡已替换升级失败的旧关系 MallID={0} TaskID={1} OldSNSID={2} NewSNSID={3}",
                        record.MallID, old.AliPayMigrationTaskID, old.ID, saved.ID);
                }
                else if (!await mallCardSNSRepo.RetireAliPayH5Async(old, requireNoMigration: true))
                    return new ResponseModel { Code = -1, Message = "支付宝原卡关系正在更新，请重试" };
            }
            await AliPayGroupCardCoordinator.CheckLockAsync();
            saved ??= await mallCardSNSRepo.EnsureAliPayAsync(mallCardSNS);
            if (saved == null || saved.UserID != record.UserID || saved.OpenID != record.OpenID
                || saved.AliPayAppliedTemplateID != project.RefID
                || (!string.IsNullOrEmpty(saved.AliPayAuthAppID) && saved.AliPayAuthAppID != mallCardSNS.AliPayAuthAppID)
                || (!string.IsNullOrEmpty(saved.AliPayISVAppID) && saved.AliPayISVAppID != mallCardSNS.AliPayISVAppID))
                return new ResponseModel { Code = -1, Message = "支付宝开卡关系保存失败或身份已变化" };

            var rewrite = await TryRewriteExternalCardNo(request.MallID, record.UserID, record.MsgID);
            if (rewrite.Attempted && !rewrite.Succeeded)
            {
                await mallCardSNSTaskRepo.InsertAsync(new MallCardSNSTask
                {
                    Act = 2,
                    UserID = record.UserID,
                    MallID = request.MallID
                });
            }
            return result;
        }

        public static async Task<AliPayRewriteResult> TryRewriteExternalCardNo(long mallId, long userId,
            string msgId = null)
        {
            var result = new AliPayRewriteResult();
            var config = await aliPayCRMConfigRepo.GetAsync(t => t.MallID == mallId,
                readPreference: ReadPreference.Primary);
            var cardVersion = AliPayCardRules.ResolveCardVersion(config != null, config == null ? 0 : config.CardVersion);
            if (cardVersion != (int)AliPayCardVersion.V3_1) return result;
            const int batchSize = 20;
            var records = await distributeRecordRepo.GetListAsync(t => t.MallID == mallId && t.UserID == userId
                && t.SNSType == SNSType.AliPay && t.Status == Status.Normal
                && t.ExternalCardRewritten != true && (msgId == null || t.MsgID == msgId),
                null, t => t.ID, MallCoo.Framework.MongoDB.SortType.Ascending,
                msgId == null ? batchSize : 1, 0, readPreference: ReadPreference.Primary);
            if (records == null)
            {
                return result;
            }

            var succeeded = true;
            foreach (var record in records)
            {
                var snsList = await mallCardSNSRepo.GetListAsync(t => t.MallID == mallId
                    && t.UserID == userId
                    && t.SNSType == SNSType.AliPay
                    && t.Status == Status.Normal
                    && t.RefID == record.MsgID,
                    null,
                    t => t.ID,
                    MallCoo.Framework.MongoDB.SortType.Ascending,
                    2,
                    0,
                    readPreference: ReadPreference.Primary);
                MallCardSNS sns = null;
                if (snsList != null && snsList.Count > 0)
                {
                    sns = snsList[0];
                    if (snsList.Count > 1)
                    {
                        Logger.Error("支付宝3.1会员卡关系存在重复，使用最小ID MallID=" + mallId
                            + " UserID=" + userId
                            + " RefID=" + record.MsgID
                            + " IDs=" + string.Join(",", snsList.Select(t => t.ID)));
                    }
                }
                var card = await mallCardRepo.GetAsync(t => t.MallID == mallId && t.UID == userId
                    && t.Status == Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.Primary);
                var can = AliPayOpenCardRules.CanRewriteExternalCard(cardVersion, record.RefID,
                    card?.CardNo, sns != null, record.ExternalCardRewritten);
                if (!can)
                {
                    continue;
                }
                result.Attempted = true;
                var updated = await AliPayCardUpdateCoordinator.RewriteExternalCardNoAsync(mallId, userId,
                    sns.ID, sns.RefID);
                Loger.GetInstance.LogInfo("支付宝3.1假卡号回写 MallID=" + mallId + " CardNo=" + card.CardNo + " CardUpdate=" + updated.Code);
                if (updated.Code == 1)
                {
                    await distributeRecordRepo.FindOneAndUpdateAsync(t => t.ID == record.ID
                        && t.MallID == mallId && t.UserID == userId && t.MsgID == sns.RefID
                        && t.Status == Status.Normal && t.ExternalCardRewritten != true,
                        MallCardDistributeRecordRepo.Update.Set(t => t.ExternalCardRewritten, true)
                            .Set(t => t.UpdateTime, DateTime.Now));
                }
                else
                {
                    succeeded = false;
                    if (updated.Code == 2) result.Busy = true;
                }
            }
            result.Succeeded = result.Attempted && succeeded;
            return result;
        }
    }
}
