using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using MongoDB.Repository;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.ClientUser.MQ.Model.PubModel;
using Mc.ClientUser.MQ;
using NLog;
using Mc.ClientUser.Entity.AliPay;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    /// <summary>
    /// 口碑付费会员
    /// </summary>
    public class AlipayObserver : Observer
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
        private static MemberCardConfigSNSRepo memberCardConfigSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigSNSRepo>();
            }
        }
        private static MallCardSNSRepo mallCardSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSRepo>();
            }
        }
        private static MallCardDistributeRecordRepo distributeRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardDistributeRecordRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }

        private static AlipayUserInfoRepo alipayUserInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AlipayUserInfoRepo>();
            }
        }

        private static AliPayPrivilegeRepo aliPayPrivilegeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AliPayPrivilegeRepo>();
            }
        }
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        /// <summary>
        /// 会员卡变更
        /// </summary>
        /// <param name="MallCardID"></param>
        /// <param name="act"></param>
        public override async Task<ResponseModel> MallCardUpdate(MallCardNotifyRequest request)
        {
            var config = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            if (config?.CRMSNSTypeList?.Contains(Mall.Enum.SNSType.AliPay) != true) return new ResponseModel();
            var scope = await AliPayCardScope.LoadAsync(request.MallID);
            if (scope?.IsGroup != true || request.Act == 3)
                return await MallCardUpdateCore(request, scope);
            var openId = request.AliPayH5OpenID ?? request.OpenID;
            if (string.IsNullOrWhiteSpace(openId))
                openId = (await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID
                    && t.SNSEnum == Mall.Enum.SNSType.AliPay && t.Status == Mall.Enum.Status.Normal,
                    readPreference: ReadPreference.Primary))?.OauthID;
            if (string.IsNullOrWhiteSpace(openId)) return new ResponseModel();
            return await AliPayGroupCardCoordinator.WithLockAsync(scope, openId, () => MallCardUpdateCore(request, scope));
        }

        public static async Task<ResponseModel> UpdateRoutineCardAsync(MallCardNotifyRequest request,
            int cardVersion, MallCardSNS card, Func<Task<AliPayRewriteResult>> rewriteCardNo = null,
            Func<string, Task<ResponseModel>> updateCard = null)
        {
            var isConsumeBonus = request.Act == 2 && request.Bonus != 0
                && request.ConsBonusOrigin == ConsBonusOrigin.TMallCloudMall
                && string.IsNullOrWhiteSpace(request.AliPayTargetTemplateID);
            if (isConsumeBonus && string.IsNullOrWhiteSpace(request.TradeSerialNo))
            {
                Logger.Warn($"支付宝消费积分更新缺少交易流水号（TradeSerialNo），省略交易号继续更新 MallID={request.MallID}, UserID={request.UserID}, RefID={request.RefID}, ConsBonusOrigin={request.ConsBonusOrigin}");
            }
            if (cardVersion == (int)AliPayCardVersion.V3_1)
            {
                rewriteCardNo ??= () => AliPayOpenCardNotify.TryRewriteExternalCardNo(request.MallID, request.UserID);
                var rewrite = await rewriteCardNo();
                if (rewrite.Attempted && rewrite.Succeeded && !isConsumeBonus)
                    return new ResponseModel();
                if (rewrite.Attempted && !rewrite.Succeeded)
                    return new ResponseModel { Code = rewrite.Busy ? 2 : 0, Message = "支付宝会员卡号回写失败" };
            }
            if (card == null) return new ResponseModel();
            updateCard ??= tradeNo => AliPayCardUpdateCoordinator.UpdateRoutineAsync(request.MallID,
                request.UserID, card.ID, card.RefID, request.Bonus, tradeNo);
            return await updateCard(isConsumeBonus && !string.IsNullOrWhiteSpace(request.TradeSerialNo)
                ? request.TradeSerialNo : null);
        }

        private async Task<ResponseModel> MallCardUpdateCore(MallCardNotifyRequest request, AliPayCardScope scope)
        {
            ResponseModel res = new ResponseModel();
            var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallconfig == null || mallconfig.CRMSNSTypeList == null || !mallconfig.CRMSNSTypeList.Contains(Mall.Enum.SNSType.AliPay))
            {
                return res;
            }
            var aliPayConfig = await RepositoryContainer.Resolve<AliPayCRMConfigRepo>().GetAsync(
                t => t.MallID == request.MallID, readPreference: request.Act == 3 ? ReadPreference.Primary : null);
            var cardVersion = AliPayCardRules.ResolveCardVersion(aliPayConfig != null, aliPayConfig == null ? 0 : aliPayConfig.CardVersion);
            if (request.Act == 3 && cardVersion == (int)AliPayCardVersion.V3_1)
            {
                if (request.AliPayDeleteTaskCreateTime.HasValue)
                {
                    var useAliPayIdentity = request.SNSType == Mall.Enum.SNSType.AliPay || (int)request.SNSType == 0;
                    var hasSNSID = useAliPayIdentity && request.MallCardSNSID > 0;
                    var hasRefID = useAliPayIdentity && !string.IsNullOrWhiteSpace(request.RefID);
                    var hasOpenID = useAliPayIdentity && !string.IsNullOrWhiteSpace(request.OpenID);
                    var deleteCard = await mallCardSNSRepo.GetAsync(t => t.MallID == request.MallID
                        && t.UserID == request.UserID && t.SNSType == Mall.Enum.SNSType.AliPay
                        && t.Status == Mall.Enum.Status.Normal && t.CreateTime < request.AliPayDeleteTaskCreateTime.Value
                        && (!hasSNSID || t.ID == request.MallCardSNSID)
                        && (!hasRefID || t.RefID == request.RefID)
                        && (!hasOpenID || t.OpenID == request.OpenID), readPreference: ReadPreference.Primary);
                    Logger.Info($"支付宝3.1SNS删卡核对 MallID={request.MallID}, UserID={request.UserID}, TaskCreateTime={request.AliPayDeleteTaskCreateTime:O}, MallCardSNSID={deleteCard?.ID}, RefID={deleteCard?.RefID}");
                    if (deleteCard == null)
                        return new ResponseModel { Code = 1, Message = "原支付宝卡关系已失效或已重新领卡，跳过删卡" };
                    request.MallCardSNSID = deleteCard.ID;
                    request.RefID = deleteCard.RefID;
                }
                else if (request.MallCardSNSID <= 0 || string.IsNullOrWhiteSpace(request.RefID))
                {
                    return new ResponseModel { Code = 0, Message = "3.1删卡必须指定原卡关系和卡号" };
                }
            }
            var mallcardsns = request.MallCardSNSID > 0
                ? await mallCardSNSRepo.GetAliPayIdentityAsync(request.MallID, request.UserID, request.MallCardSNSID, request.RefID)
                : await mallCardSNSRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.UserID == request.UserID && t.SNSType == Mall.Enum.SNSType.AliPay, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (request.MallCardSNSID > 0 && mallcardsns == null)
            {
                if (request.Act == 3 && cardVersion == (int)AliPayCardVersion.V3_1)
                    return new ResponseModel { Code = 1, Message = "原支付宝卡关系已失效，跳过删卡" };
                return new ResponseModel { Code = -1, Message = "指定的支付宝卡关系不存在或身份不匹配" };
            }
            if (request.Act != 3 && request.MallCardSNSID == 0 && mallcardsns == null && scope?.IsGroup == true)
                mallcardsns = await AliPayGroupCardCoordinator.TryRestoreAsync(request.MallID, request.UserID,
                    request.AliPayH5OpenID ?? request.OpenID, scope);
            await AliPayH5OpenCardContinuation.TryPrepareOpenAsync(request, cardVersion, mallcardsns != null);
            if (request.Act != 1 && request.Act != 3 && cardVersion == (int)AliPayCardVersion.V3_1 && mallcardsns == null)
            {
                var distributeRecords = await distributeRecordRepo.GetListAsync(
                    t => t.MallID == request.MallID
                        && t.UserID == request.UserID
                        && t.SNSType == Mall.Enum.SNSType.AliPay
                        && t.Status == Mall.Enum.Status.Normal,
                    null,
                    t => t.ID,
                    MallCoo.Framework.MongoDB.SortType.Ascending,
                    2,
                    0,
                    readPreference: ReadPreference.PrimaryPreferred);
                if (distributeRecords == null || distributeRecords.Count == 0)
                {
                    Logger.Warn("支付宝3.1会员卡关系缺失，未找到幂等记录，跳过开卡 MallID=" + request.MallID + " UserID=" + request.UserID);
                    return res;
                }
                var restorableRecords = new List<MallCardDistributeRecord>();
                foreach (var record in distributeRecords)
                    if (await mallCardSNSRepo.CanRestoreAliPayAsync(record)) restorableRecords.Add(record);
                distributeRecords = restorableRecords;
                if (distributeRecords.Count == 0) return res;
                if (distributeRecords.Count > 1)
                {
                    Logger.Error("支付宝3.1会员卡关系缺失，幂等记录不唯一，跳过修复 MallID=" + request.MallID
                        + " UserID=" + request.UserID
                        + " RecordIDs=" + string.Join(",", distributeRecords.Select(t => t.ID)));
                    return res;
                }

                var distributeRecord = distributeRecords[0];
                var repairProject = await memberCardConfigSNSRepo.GetAliPayProjectTemplateAsync(request.MallID);
                if (repairProject == null || string.IsNullOrWhiteSpace(repairProject.RefID))
                    return new ResponseModel { Code = -1, Message = "支付宝3.1项目模板缺失" };
                if (scope?.IsGroup == true)
                {
                    if ((!string.IsNullOrEmpty(distributeRecord.AliPayAuthAppID) && !scope.Matches(distributeRecord))
                        || scope.Query(distributeRecord.MsgID) != AliPayCardScope.RemoteCardState.Present)
                        return new ResponseModel { Code = -1, Message = "集团卡尚未确认开卡成功，请重试" };
                    if (await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID
                        && t.OauthID == distributeRecord.OpenID && t.SNSEnum == Mall.Enum.SNSType.AliPay
                        && t.Status == Mall.Enum.Status.Normal, readPreference: ReadPreference.Primary) == null)
                        return new ResponseModel { Code = -1, Message = "集团卡绑定身份已变化" };
                }
                await AliPayGroupCardCoordinator.CheckLockAsync();
                mallcardsns = await mallCardSNSRepo.EnsureAliPayAsync(new MallCardSNS
                {
                    MallID = request.MallID,
                    UserID = distributeRecord.UserID,
                    RefID = distributeRecord.MsgID,
                    OpenID = distributeRecord.OpenID,
                    SNSType = Mall.Enum.SNSType.AliPay,
                    AliPaySourceVersion = 31,
                    AliPayAppliedTemplateID = repairProject.RefID,
                    AliPayAuthAppID = scope?.AuthAppID,
                    AliPayISVAppID = scope?.ISVAppID
                });
                if (mallcardsns == null)
                {
                    res.Code = 0;
                    res.Message = "支付宝3.1会员卡关系修复失败";
                    return res;
                }
                Logger.Info("3.1会员卡关系已从幂等记录修复 MallID=" + request.MallID + " UserID=" + request.UserID + " RecordID=" + distributeRecord.ID);
            }
            if (mallcardsns == null)
            {
                request.Act = 1;
            }
            //新增
            if (request.Act == 1)
            {
                if (mallcardsns != null)
                {
                    return res;
                }
                if (cardVersion == (int)AliPayCardVersion.V3_1 && string.IsNullOrWhiteSpace(request.AuthToken))
                    return res;
                var aliPayOCModel = await AlipayHelper.MallCardDTO(request.MallID, request.UserID, request.Act);
                var h5OpenId = request.AliPayH5OpenID ?? request.OpenID;
                if (cardVersion == (int)AliPayCardVersion.V3_1 && !string.IsNullOrWhiteSpace(h5OpenId)
                    && (aliPayOCModel == null || aliPayOCModel.OpenID != h5OpenId
                        || await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID
                            && t.OauthID == h5OpenId && t.SNSEnum == Mall.Enum.SNSType.AliPay && t.Status == Mall.Enum.Status.Normal,
                            readPreference: ReadPreference.Primary) == null))
                    return new ResponseModel { Code = -1, Message = "当前支付宝开卡身份已变化或数据未就绪，请重新授权" };
                if (aliPayOCModel != null && !string.IsNullOrEmpty(aliPayOCModel.BizContent))
                {
                    //开卡
                    await AliPayGroupCardCoordinator.CheckLockAsync();
                    var result = Mc.OPService.Client.APIClient.GetInstance.CardOpen(new OPService.ContractModel.Ali.CardOpenRequest()
                    { BizContent = aliPayOCModel.BizContent, MallID = request.MallID, AuthToken = request.AuthToken, AppId = scope?.AuthAppID });
                    if (cardVersion == (int)AliPayCardVersion.V3_1
                        && (result == null || result.Code != OPService.Code.CodeEnum.Success || string.IsNullOrWhiteSpace(result.Data?.BizCardNo)))
                    {
                        Logger.Error($"支付宝3.1 H5开卡失败 MallID={request.MallID}, UserID={request.UserID}, Code={result?.Code}, Message={result?.Message}");
                        return new ResponseModel { Code = -1, Message = string.IsNullOrWhiteSpace(result?.Message) ? "支付宝开卡未返回有效卡号" : result.Message };
                    }
                    if (result.Code == OPService.Code.CodeEnum.Success)
                    {
                        // JObject jodetail = JObject.Parse(result.Data);
                        var biz_card_no = result.Data.BizCardNo; //jodetail["biz_card_no"] != null ? jodetail["biz_card_no"].ToString() : "";

                        var mallCardSNS = new MallCardSNS()
                        {
                            MallID = request.MallID,
                            SNSType = Mall.Enum.SNSType.AliPay,
                            UserID = request.UserID,
                            RefID = biz_card_no,
                            OpenID = aliPayOCModel.OpenID,
                            AliPayAppliedTemplateID = aliPayOCModel.TemplateID
                        };
                        if (cardVersion == (int)AliPayCardVersion.V3_1)
                        {
                            await AliPayGroupCardCoordinator.CheckLockAsync();
                            mallCardSNS.AliPaySourceVersion = 31;
                            scope?.Stamp(mallCardSNS);
                            var openedRecord = await AliPayH5OpenCardRecordSaver.SaveAsync(request.MallID,
                                request.UserID, biz_card_no, aliPayOCModel.OpenID);
                            if (openedRecord == null || (scope != null
                                && ((!string.IsNullOrEmpty(openedRecord.AliPayAuthAppID) && openedRecord.AliPayAuthAppID != scope.AuthAppID)
                                    || (!string.IsNullOrEmpty(openedRecord.AliPayISVAppID) && openedRecord.AliPayISVAppID != scope.ISVAppID))))
                            {
                                Logger.Error("支付宝3.1 H5开卡幂等记录未保存 MallID=" + request.MallID
                                    + " UserID=" + request.UserID + " BizCardNo=" + biz_card_no);
                                return new ResponseModel { Code = -1, Message = "支付宝开卡成功，但领卡记录保存失败，请重试" };
                            }
                            var accepted = await distributeRecordRepo.UpdateOneAsync(t => t.ID == openedRecord.ID
                                && t.MallID == request.MallID && t.UserID == request.UserID && t.MsgID == biz_card_no
                                && t.OpenID == aliPayOCModel.OpenID && t.SNSType == Mall.Enum.SNSType.AliPay && t.Status == Mall.Enum.Status.Normal,
                                MallCardDistributeRecordRepo.Update.Max(t => t.AliPayLastOpenAcceptedAt, (DateTime?)DateTime.Now)
                                    .Set(t => t.AliPayAuthAppID, scope?.AuthAppID).Set(t => t.AliPayISVAppID, scope?.ISVAppID)
                                    .Set(t => t.AliPayTemplateID, aliPayOCModel.TemplateID),
                                writeConcern: WriteConcern.WMajority);
                            if (accepted.MatchedCount != 1)
                                return new ResponseModel { Code = -1, Message = "支付宝领卡记录身份已变化，请重试" };
                        }
                        await AliPayCardUpdateCoordinator.StampOpenedAsync(mallCardSNS, aliPayOCModel.TemplateID);
                        if (cardVersion == (int)AliPayCardVersion.V3_1)
                        {
                            mallCardSNS = await mallCardSNSRepo.EnsureAliPayAsync(mallCardSNS);
                            if (mallCardSNS == null || mallCardSNS.UserID != request.UserID || mallCardSNS.OpenID != aliPayOCModel.OpenID)
                                return new ResponseModel { Code = -1, Message = "支付宝卡关系保存失败或身份不匹配" };
                        }
                        else
                        {
                            await mallCardSNSRepo.DeleteManyAsync(t => t.MallID == request.MallID && t.Status != Mall.Enum.Status.Normal && t.UserID == request.UserID && t.SNSType == Mall.Enum.SNSType.AliPay);
                            await mallCardSNSRepo.InsertAsync(mallCardSNS);
                        }

                        //sns开卡事件推送
                        var mallcard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                        if (mallcard != null)
                        {
                            try
                            {
                                var mqmallcardsns = new MQMallCardSNS()
                                {
                                    MallID = request.MallID,
                                    CardNo = mallcard.CardNo,
                                    CardTitle = mallcard.CardTitle,
                                    CardTypeID = mallcard.CardTypeID.HasValue ? mallcard.CardTypeID.Value : 0,
                                    CreateTime = DateTime.Now,
                                    RefID = mallCardSNS.RefID,
                                    SNSType = Mall.Enum.SNSType.AliPay,
                                    UserID = mallcard.UID,
                                    ID = mallCardSNS.ID
                                };

                                MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqmallcardsns), "usertopic.mallcardsns." + mqmallcardsns.MallID, "usertopic");
                            }
                            catch (Exception ex)
                            {

                            }
                        }
                        if (aliPayOCModel.IsExecuteUpd)
                        {
                            var followUp = await AliPayCardUpdateCoordinator.UpdateRoutineAsync(request.MallID,
                                request.UserID, mallCardSNS.ID, mallCardSNS.RefID, 0);
                            if (followUp.Code != 1) return followUp;
                        }
                    }
                    var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == Mall.Enum.SNSType.AliPay, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

                    //获取用户资料
                    var alipayuserinfo = await alipayUserInfoRepo.GetAsync(t => t.UID == request.UserID);
                    if (alipayuserinfo == null)
                    {
                        if (usersnsinfo != null)
                        {
                            try
                            {
                                var userinfoRes = Mc.OPService.Client.APIClient.GetInstance.GetUserInfo(new OPService.ContractModel.UserInfoRequest() { MallID = request.MallID, access_token = request.AuthToken, openid = usersnsinfo.OauthID, PlatForm = OPService.Enum.PlatForm.Ali });
                                if (userinfoRes != null && userinfoRes.Code == OPService.Code.CodeEnum.Success)
                                {
                                    var aliuserinfo = userinfoRes.Data;
                                    var alipayUserinfo = new AlipayUserInfo()
                                    {
                                        MallID = request.MallID,
                                        UID = request.UserID,
                                        CertNo = aliuserinfo.CertNo,
                                        CertType = aliuserinfo.CertType,
                                        City = aliuserinfo.City,
                                        Country = aliuserinfo.Country,
                                        HeadImgUrl = aliuserinfo.HeadImgUrl,
                                        IsCertified = aliuserinfo.IsCertified,
                                        IsStudentCertified = aliuserinfo.IsStudentCertified,
                                        Mobile = aliuserinfo.Mobile,
                                        NickName = aliuserinfo.NickName,
                                        OpenID = aliuserinfo.OpenID,
                                        PersonBirthday = aliuserinfo.PersonBirthday,
                                        Privilege = aliuserinfo.Privilege,
                                        Province = aliuserinfo.Province,
                                        Sex = aliuserinfo.Sex,
                                        Unionid = aliuserinfo.Unionid,
                                        UserName = aliuserinfo.UserName,
                                        UserStatus = aliuserinfo.UserStatus,
                                        UserType = aliuserinfo.UserType
                                    };
                                    await alipayUserInfoRepo.InsertAsync(alipayUserinfo);
                                }


                            }
                            catch (Exception ex)
                            {

                            }
                        }
                    }
                    try
                    {
                        if (usersnsinfo != null)
                        {
                            //订阅
                            await Mc.OPService.Client.APIClient.GetInstance.TradeBind(new OPService.ContractModel.Ali.TradeBindRequest() { MallID = request.MallID, AuthToken = request.AuthToken, UserID = usersnsinfo.OauthID, PlatForm = OPService.Enum.PlatForm.Ali });
                        }
                    }
                    catch (Exception ex) { }
                }
                else if (cardVersion == (int)AliPayCardVersion.V3_1)
                    return new ResponseModel { Code = -1, Message = "支付宝开卡数据未就绪" };
            }
            //修改
            else if (request.Act == 2)
            {
                if (mallcardsns != null && !string.IsNullOrWhiteSpace(request.AliPayTargetTemplateID))
                    return await AliPayCardUpdateCoordinator.UpdateAsync(mallcardsns, request.AliPayTargetTemplateID, 0, null, true);
                return await UpdateRoutineCardAsync(request, cardVersion, mallcardsns);
            }
            //删除
            else if (request.Act == 3)
            {
                AlipayHelper.AliPayOpenCardModel aliPayOCModel;
                if (cardVersion == (int)AliPayCardVersion.V3_1)
                {
                    mallcardsns = await mallCardSNSRepo.GetAliPayIdentityAsync(request.MallID, request.UserID,
                        request.MallCardSNSID, request.RefID);
                    if (mallcardsns == null)
                        return new ResponseModel { Code = 1, Message = "原支付宝卡关系已失效，跳过删卡" };
                    var groupDelete = await AliPayGroupCardCoordinator.TryDeleteAsync(mallcardsns, request.AliPayDeleteTaskCreateTime);
                    if (groupDelete != null) return groupDelete;
                    if (request.AliPayDeleteTaskCreateTime.HasValue)
                    {
                        var openRecords = await RepositoryContainer.Resolve<MallCardDistributeRecordRepo>().GetListAsync(
                            t => t.MallID == request.MallID && t.SNSType == Mall.Enum.SNSType.AliPay
                                && t.MsgID == mallcardsns.RefID && t.Status == Mall.Enum.Status.Normal
                                && t.AliPayLastOpenAcceptedAt >= request.AliPayDeleteTaskCreateTime.Value,
                            readPreference: ReadPreference.Primary);
                        if (openRecords != null)
                        {
                            foreach (var openRecord in openRecords)
                            {
                                if (string.IsNullOrWhiteSpace(openRecord.OpenID)) continue;
                                var binding = await userSNSInfoRepo.GetAsync(t => t.MallID == openRecord.MallID
                                    && t.UserID == openRecord.UserID && t.OauthID == openRecord.OpenID
                                    && t.SNSEnum == Mall.Enum.SNSType.AliPay && t.Status == Mall.Enum.Status.Normal,
                                    readPreference: ReadPreference.Primary);
                                if (binding == null) continue;
                                await mallCardSNSRepo.UpdateOneAsync(t => t.ID == mallcardsns.ID
                                    && t.MallID == request.MallID && t.UserID == request.UserID
                                    && t.RefID == request.RefID && t.SNSType == Mall.Enum.SNSType.AliPay
                                    && t.Status == Mall.Enum.Status.Normal && t.CreateTime < request.AliPayDeleteTaskCreateTime.Value,
                                    MallCardSNSRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted)
                                        .Set(t => t.UpdateTime, DateTime.Now));
                                Logger.Info($"支付宝3.1同卡重新领卡仅清旧关系 MallID={request.MallID}, UserID={request.UserID}, MallCardSNSID={mallcardsns.ID}, BizCardNo={mallcardsns.RefID}, OpenRecordID={openRecord.ID}");
                                return new ResponseModel { Code = 1, Message = "同卡重新领卡，仅清理本地旧关系" };
                            }
                        }
                    }
                    var outSerialNo = Guid.NewGuid().ToString("N");
                    Logger.Info($"支付宝3.1观察者删卡发送 MallID={request.MallID}, UserID={request.UserID}, MallCardSNSID={mallcardsns.ID}, RefID={mallcardsns.RefID}, out_serial_no={outSerialNo}");
                    aliPayOCModel = new AlipayHelper.AliPayOpenCardModel
                    {
                        BizContent = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            out_serial_no = outSerialNo,
                            target_card_no = mallcardsns.RefID,
                            target_card_no_type = "BIZ_CARD",
                            reason_code = "USER_UNBUND"
                        })
                    };
                }
                else
                {
                    aliPayOCModel = await AlipayHelper.MallCardDTO(request.MallID, request.UserID, request.Act);
                }
                if (aliPayOCModel != null && !string.IsNullOrEmpty(aliPayOCModel.BizContent))
                {
                    var result = Mc.OPService.Client.APIClient.GetInstance.CardDelete(new OPService.ContractModel.Ali.AliRequest() { BizContent = aliPayOCModel.BizContent, MallID = request.MallID });
                    if (cardVersion == (int)AliPayCardVersion.V3_1 && result.Code != OPService.Code.CodeEnum.Success)
                    {
                        res.Code = (int)result.Code;
                        res.Message = result.Message;
                    }
                }
            }
            return res;
        }
        /// <summary>
        /// 卡样模板变更
        /// </summary>
        /// <param name="memberconfigID"></param>
        /// <param name="act"></param>
        public override async Task MemberCardConfigUpdate(MemberCardConfigNotifyRequest request)
        {
            var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallconfig == null || mallconfig.CRMSNSTypeList == null || !mallconfig.CRMSNSTypeList.Contains(Mall.Enum.SNSType.AliPay))
            {
                return;
            }
            if (await TryUpdateProjectAsync(request.MallID,
                id => RepositoryContainer.Resolve<AliPayCRMConfigRepo>().GetAsync(t => t.MallID == id, readPreference: ReadPreference.PrimaryPreferred),
                AliPayProjectTemplateSaver.SaveAsync,
                AliPayProjectFormSynchronizer.SyncAsync))
            {
                return;
            }
            var mccsnshas = await memberCardConfigSNSRepo.GetAliPayGradeTemplate(request.MallID, request.MemberCardConfigID);
            if (mccsnshas == null)
            {
                request.Act = 1;
            }

            ///支付宝口碑商圈ID
            var aliMallID = string.Empty;
            ///判断是否配置了支付宝联名卡&&包括了口碑会员卡
            if (mallconfig.AliPaySNSTypeList?.Count > 0 && mallconfig.AliPaySNSTypeList.Contains(1))
            {
                //获取支付宝第三方授权
                var appAuthRes = await Mc.OPService.Client.APIClient.GetInstance.GetAppAuthListAsync(new OPService.ContractModel.Ali.GetAppAuthListRequest() { MallID = request.MallID, AppTypes = new List<OPService.Enum.AliAppBizType>() { OPService.Enum.AliAppBizType.MallGroupMemberCard, OPService.Enum.AliAppBizType.MemberCard } });
                if (appAuthRes != null && appAuthRes.Data?.Count > 0 && appAuthRes.Code == OPService.Code.CodeEnum.Success)
                {
                    aliMallID = appAuthRes.Data.FirstOrDefault(t => t.Status == OPService.Enum.Status.Normal && t.Actived)?.AliMallID;
                }
            }

            //新增
            if (request.Act == 1)
            {
                var template = await AlipayHelper.MemberCardConfigDto(request.MallID, request.MemberCardConfigID, true, aliMallID);
                if (!string.IsNullOrEmpty(template))
                {
                    var result = Mc.OPService.Client.APIClient.GetInstance.CardTemplateCreate(new OPService.ContractModel.Ali.AliRequest() { BizContent = template, MallID = request.MallID });
                    if (result.Code == OPService.Code.CodeEnum.Success)
                    {
                        MemberCardConfigSNS mccsns = new MemberCardConfigSNS()
                        {
                            MallID = request.MallID,
                            MemberCardConfigID = request.MemberCardConfigID,
                            SNSType = Mall.Enum.SNSType.AliPay,
                            RefID = result.Data
                        };
                        await memberCardConfigSNSRepo.InsertAsync(mccsns);
                    }
                }
            }
            //修改
            else if (request.Act == 2)
            {
                var template = await AlipayHelper.MemberCardConfigDto(request.MallID, request.MemberCardConfigID, false, aliMallID);
                if (!string.IsNullOrEmpty(template))
                {
                    var result = Mc.OPService.Client.APIClient.GetInstance.CardTemplateModify(new OPService.ContractModel.Ali.AliRequest() { BizContent = template, MallID = request.MallID });
                }
            }
        }

        public static async Task<bool> TryUpdateProjectAsync(long mallId,
            Func<long, Task<AliPayCRMConfig>> loadConfig,
            Func<long, AliPayCRMConfig, Task<string>> saveProject,
            Func<long, Task<ResponseModel>> syncForm)
        {
            var config = await loadConfig(mallId);
            if (config == null || config.MallID != mallId || AliPayCardRules.ResolveCardVersion(true, config.CardVersion) != (int)AliPayCardVersion.V3_1)
            {
                return false;
            }
            var error = await saveProject(mallId, config);
            if (error != null)
            {
                Logger.Error($"支付宝3.1项目模板同步失败 MallID={mallId} Error={error}");
                throw new InvalidOperationException(error);
            }
            var response = await syncForm(mallId);
            if (response == null || response.Code != 1)
            {
                Logger.Error($"支付宝3.1项目表单同步失败 MallID={mallId} Error={response?.Message}");
                throw new InvalidOperationException(response?.Message ?? "支付宝项目表单同步失败");
            }
            return true;
        }
        /// <summary>
        /// 临时卡开卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public override async Task OpenCardin(OpenCardInNotifyRequest request)
        {
            var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallconfig == null || mallconfig.CRMSNSTypeList == null || !mallconfig.CRMSNSTypeList.Contains(Mall.Enum.SNSType.AliPay))
            {
                return;
            }
            var template = await AlipayHelper.OpenCardinDTO(request.MallID, request.UserID);
            if (!string.IsNullOrEmpty(template))
            {
                var result = Mc.OPService.Client.APIClient.GetInstance.CardOpen(new OPService.ContractModel.Ali.CardOpenRequest() { BizContent = template, MallID = request.MallID, AuthToken = request.AuthToken });
                if (result.Code == OPService.Code.CodeEnum.Success)
                {
                    //JObject jodetail = JObject.Parse(result.Data);
                    var biz_card_no = result.Data.BizCardNo;//jodetail["biz_card_no"] != null ? jodetail["biz_card_no"].ToString() : "";

                    var mallCardSNS = new MallCardSNS()
                    {
                        MallID = request.MallID,
                        SNSType = Mall.Enum.SNSType.AliPay,
                        UserID = request.UserID,
                        RefID = biz_card_no,
                        AliPayAppliedTemplateID = Newtonsoft.Json.Linq.JObject.Parse(template)["card_template_id"]?.ToString()
                    };
                    await AliPayCardUpdateCoordinator.StampOpenedAsync(mallCardSNS, mallCardSNS.AliPayAppliedTemplateID);

                    await mallCardSNSRepo.UpdateManyAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.UserID == request.UserID && t.SNSType == Mall.Enum.SNSType.AliPay, MallCardSNSRepo.Update.Set("Status", Mall.Enum.Status.Deleted));
                    await mallCardSNSRepo.InsertAsync(mallCardSNS, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                    //sns开卡事件推送
                    var mallcard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    if (mallcard != null)
                    {
                        try
                        {
                            var mqmallcardsns = new MQMallCardSNS()
                            {
                                MallID = request.MallID,
                                CardNo = mallcard.CardNo,
                                CardTitle = mallcard.CardTitle,
                                CardTypeID = mallcard.CardTypeID.HasValue ? mallcard.CardTypeID.Value : 0,
                                CreateTime = DateTime.Now,
                                RefID = mallCardSNS.RefID,
                                SNSType = Mall.Enum.SNSType.AliPay,
                                UserID = mallcard.UID,
                                ID = mallCardSNS.ID
                            };

                            MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqmallcardsns), "usertopic.mallcardsns." + mqmallcardsns.MallID, "usertopic");
                        }
                        catch (Exception ex)
                        {

                        }
                    }

                }
            }
        }
        /// <summary>
        ///查询口碑卡在口碑中的状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public override async Task<ResponseModel> GetUserCard(GetUserCardRequest request)
        {
            ResponseModel res = new ResponseModel();
            var template = await AlipayHelper.CardQueryDTO(request.MallID, request.UserID);
            if (!string.IsNullOrEmpty(template))
            {
                var result = Mc.OPService.Client.APIClient.GetInstance.CardQuery(new OPService.ContractModel.Ali.AliRequest() { MallID = request.MallID, PlatForm = OPService.Enum.PlatForm.Ali, BizContent = template });
            }
            return res;
        }
        /// <summary>
        /// 口碑用户删卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public override async Task<ResponseModel> DeleteUserCard(DeleteUserCardRequest request)
        {
            ResponseModel res = new ResponseModel();
            DateTime curTime = DateTime.Now;

            var mallIDList = new List<long>() { request.MallID };
            #region 获取支付宝商场组
            try
            {
                var opRes = await Mc.OPService.Client.APIClient.GetInstance.GetAliAppMallIDsByMallIDAndAppTypeAsync(
                                new OPService.ContractModel.Ali.GetAliAppMallIDsByMallIDAndAppType()
                                {
                                    MallID = request.MallID,
                                    AppType = OPService.Enum.AliAppBizType.MallGroupMemberCard
                                });

                if (opRes.Code == OPService.Code.CodeEnum.Success && opRes.Data?.Count > 0)
                {
                    mallIDList = opRes.Data;
                }
            }
            catch (Exception ex)
            {

            }
            #endregion

            await mallCardSNSRepo.UpdateManyAsync(t => mallIDList.Contains(t.MallID)
            && t.RefID == request.AliCardID
            && t.Status == Mall.Enum.Status.Normal
            && t.SNSType == Mall.Enum.SNSType.AliPay,
            MallCardSNSRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted)
                        .Set(t => t.UpdateTime, curTime));

            //await userSNSInfoRepo.UpdateManyAsync(t => mallIDList.Contains(t.MallID)
            //        && t.OauthID == request.AlipayUID
            //        && t.SNSEnum == Mall.Enum.SNSType.AliPay
            //        && t.Status == Mall.Enum.Status.Normal,
            //        UserSNSInfoRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted)
            //        .Set(t => t.UpdateTime, curTime));

            var userSNSInfoList = await userSNSInfoRepo.GetListAsync(t => mallIDList.Contains(t.MallID)
                     && t.OauthID == request.AlipayUID
                     && t.SNSEnum == Mall.Enum.SNSType.AliPay
                     && t.Status == Mall.Enum.Status.Normal,
                     includeFieldExp: t => new { t.ID, t.MallID, t.UserID, t.OauthID, t.UpdateTime },
                     readPreference: ReadPreference.Primary);

            if (userSNSInfoList == null || userSNSInfoList.Count == 0)
            {
                return res;
            }

            foreach (var userSNSInfoItem in userSNSInfoList)
            {
                var bindingConfig = await RepositoryContainer.Resolve<AliPayCRMConfigRepo>().GetAsync(
                    t => t.MallID == userSNSInfoItem.MallID, readPreference: ReadPreference.Primary);
                if (AliPayCardRules.ResolveCardVersion(bindingConfig != null,
                    bindingConfig == null ? 0 : bindingConfig.CardVersion) == (int)AliPayCardVersion.V3_1)
                {
                    var remainingCard = await mallCardSNSRepo.GetAsync(t => mallIDList.Contains(t.MallID)
                        && t.UserID == userSNSInfoItem.UserID
                        && (t.OpenID == userSNSInfoItem.OauthID || t.OpenID == null || t.OpenID == "")
                        && t.SNSType == Mall.Enum.SNSType.AliPay && t.Status == Mall.Enum.Status.Normal,
                        readPreference: ReadPreference.Primary);
                    if (remainingCard != null)
                    {
                        if (string.IsNullOrWhiteSpace(remainingCard.OpenID))
                            Logger.Warn($"支付宝3.1删卡通知保留绑定，正常卡UID未知 MallID={userSNSInfoItem.MallID}, UserID={userSNSInfoItem.UserID}, MallCardSNSID={remainingCard.ID}");
                        continue;
                    }
                    await userSNSInfoRepo.UpdateOneAsync(t => t.ID == userSNSInfoItem.ID
                        && t.UserID == userSNSInfoItem.UserID && t.OauthID == userSNSInfoItem.OauthID
                        && t.Status == Mall.Enum.Status.Normal && t.UpdateTime == userSNSInfoItem.UpdateTime,
                        UserSNSInfoRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted)
                            .Set(t => t.LogicID, userSNSInfoItem.ID)
                            .Set(t => t.UpdateTime, curTime));
                    continue;
                }
                await userSNSInfoRepo.UpdateOneAsync(t => t.ID == userSNSInfoItem.ID,
                    UserSNSInfoRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted)
                    .Set(t => t.LogicID, userSNSInfoItem.ID)
                    .Set(t => t.UpdateTime, curTime));
            }
            return res;
        }

        public override async Task MemberBenefit(AliPayMemberBenefitRequest request)
        {
            if (request == null)
            {
                return;
            }
            var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallconfig == null || mallconfig.CRMSNSTypeList == null || !mallconfig.CRMSNSTypeList.Contains(Mall.Enum.SNSType.AliPay))
            {
                return;
            }

            var mccsns = await memberCardConfigSNSRepo.GetAliPayTemplate(request.MallID, request.MemberCardConfigID, Mall.Enum.SNSType.AliPay);
            if (mccsns == null)
            {
                return;
            }

            var oldList = await aliPayPrivilegeRepo.GetListAsync(t => t.MallID == request.MallID && t.MemberCardConfigID == request.MemberCardConfigID);
            if (oldList != null && oldList.Count > 0)
            {
                foreach (var item in oldList)
                {
                    dynamic ss = new
                    {
                        template_id = mccsns.RefID,
                        benefit_id = item.BenefitID
                    };
                    var bizContent = Newtonsoft.Json.JsonConvert.SerializeObject(ss);
                    var res = Mc.OPService.Client.APIClient.GetInstance.CardBenefitDelete(new OPService.ContractModel.Ali.AliRequest() { BizContent = bizContent, MallID = request.MallID });
                    if (res.Code == OPService.Code.CodeEnum.Success)
                    {
                        await aliPayPrivilegeRepo.DeleteOneAsync(t => t.ID == item.ID);
                    }
                }
            }

            if (request.BenefitList != null && request.BenefitList.Count > 0)
            {
                foreach (var item in request.BenefitList)
                {
                    var template = await AlipayHelper.AliPayMemberBenefitDTO(request.MallID, mccsns.RefID, item, 1);
                    if (!string.IsNullOrEmpty(template))
                    {
                        var res = Mc.OPService.Client.APIClient.GetInstance.CardBenefitCreate(new OPService.ContractModel.Ali.AliRequest() { BizContent = template, MallID = request.MallID });
                        if (res.Code == OPService.Code.CodeEnum.Success)
                        {
                            await aliPayPrivilegeRepo.InsertAsync(new Entity.AliPay.AliPayPrivilege { MallID = request.MallID, MemberCardConfigID = request.MemberCardConfigID, SysfunctionResID = item.SysfunctionResID, BenefitID = res.Data });
                        }
                    }
                }
            }
        }
    }
}
