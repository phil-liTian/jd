
using Mc.ClientUser.Business.BusinessCommon;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRMSync;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Cache;
using Mc.ClientUser.MQ.Model.PubModel;
using Mc.ClientUser.MQ;
using NLog;

namespace Mc.ClientUser.Business
{
    /// <summary>
    /// 支付宝会员卡
    /// </summary>
    public class AliPayCardBusiness
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        #region 仓储
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private static AliPayCRMConfigRepo aliPayCRMConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AliPayCRMConfigRepo>();
            }
        }
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }
        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }
        private static UserLoginLogRepo userLoginLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserLoginLogRepo>();
            }
        }
        private static MallCardSNSRepo mallCardSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static AlipayUserInfoRepo alipayUserInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AlipayUserInfoRepo>();
            }
        }
        private static AliPayAutoIntegralAuthRepo aliPayAutoIntegralAuthRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AliPayAutoIntegralAuthRepo>();
            }
        }
        #endregion
        /// <summary>
        /// 支付宝会员变更
        /// </summary>
        /// <param name="MallCardID"></param>
        public static async Task<ResponseModel> AliPayCardUpdate(AliPayCardNotifyRequest request)
        {
            ResponseModel res = new ResponseModel();
            var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallconfig == null || mallconfig.CRMSNSTypeList == null || !mallconfig.CRMSNSTypeList.Contains(Mall.Enum.SNSType.AliPay))
            {
                res.Code = 0;
                res.Message = "线上联名卡-支付宝会员卡配置未开启";
                return res;
            }
            var isAliPay31Delete = false;
            if (request.Act == 3)
            {
                var aliPayConfig = await aliPayCRMConfigRepo.GetAsync(t => t.MallID == request.MallID,
                    readPreference: ReadPreference.Primary);
                isAliPay31Delete = AliPayCardRules.ResolveCardVersion(aliPayConfig != null,
                    aliPayConfig == null ? 0 : aliPayConfig.CardVersion) == (int)AliPayCardVersion.V3_1;
                if (isAliPay31Delete && (request.MallCardSNSID <= 0 || string.IsNullOrWhiteSpace(request.RefID)))
                    return new ResponseModel { Code = 0, Message = "3.1删卡必须指定原卡关系和卡号" };
            }
            var mallcardsns = request.MallCardSNSID > 0
                ? await mallCardSNSRepo.GetAliPayIdentityAsync(request.MallID, request.UserID, request.MallCardSNSID, request.RefID)
                : await mallCardSNSRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.UserID == request.UserID && t.SNSType == Mall.Enum.SNSType.AliPay, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (request.MallCardSNSID > 0 && mallcardsns == null)
            {
                if (isAliPay31Delete)
                    return new ResponseModel { Code = 1, Message = "原支付宝卡关系已失效，跳过删卡" };
                return new ResponseModel { Code = -1, Message = "指定的支付宝卡关系不存在或身份不匹配" };
            }
            var useNewCardSemantics = false;
            if (request.Act == 2)
            {
                var aliPayConfig = await aliPayCRMConfigRepo.GetAsync(t => t.MallID == request.MallID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                var cardVersion = AliPayCardRules.ResolveCardVersion(aliPayConfig != null, aliPayConfig == null ? 0 : aliPayConfig.CardVersion);
                var upgradeStatus = aliPayConfig == null ? 0 : aliPayConfig.UpgradeStatus;
                // 只对 3.1 商场或升级执行窗口（20~22）启用 3.1 语义；
                // 待配置/已配置（11/12）和升级前 3.0 保持原行为。
                useNewCardSemantics = cardVersion == (int)AliPayCardVersion.V3_1
                    || (upgradeStatus >= (int)AliPayCardUpgradeStatus.Upgrading
                        && upgradeStatus <= (int)AliPayCardUpgradeStatus.Failed);
            }
            if (request.Act == 2 && useNewCardSemantics && mallcardsns == null && request.MallCardSNSID == 0)
                mallcardsns = await AliPayGroupCardCoordinator.TryRestoreAsync(request.MallID, request.UserID);
            if (request.Act == 2 && mallcardsns == null)
            {
                if (useNewCardSemantics)
                {
                    Logger.Error($"支付宝3.1会员卡关系缺失，已阻止改卡 MallID={request.MallID}, UserID={request.UserID}");
                    res.Code = 0;
                    res.Message = "3.1会员卡关系缺失，请先修复";
                    return res;
                }
                request.Act = 1;
            }
            //新增
            if (request.Act == 1)
            {
                if (mallcardsns != null)
                {
                    return res;
                }
                var openConfig = await aliPayCRMConfigRepo.GetAsync(t => t.MallID == request.MallID,
                    readPreference: ReadPreference.PrimaryPreferred);
                var isOpenCard31 = AliPayCardRules.ResolveCardVersion(openConfig != null,
                    openConfig == null ? 0 : openConfig.CardVersion) == (int)AliPayCardVersion.V3_1;
                if (isOpenCard31 && string.IsNullOrWhiteSpace(request.AuthToken)) return res;
                if (isOpenCard31 && (await AliPayCardScope.LoadAsync(request.MallID))?.IsGroup == true)
                    return await ThirdPartAgentOnlineContext.GetObserver(snstype: SNSType.AliPay).MallCardUpdate(
                        new MallCardNotifyRequest { MallID = request.MallID, UserID = request.UserID,
                            SNSType = SNSType.AliPay, Act = 1, AuthToken = request.AuthToken });
                var aliPayOCModel = await ThirdPartAgentOnline.AlipayHelper.MallCardDTO(request.MallID, request.UserID, request.Act);
                if (aliPayOCModel != null && !string.IsNullOrEmpty(aliPayOCModel.BizContent))
                {
                    //开卡
                    var result = Mc.OPService.Client.APIClient.GetInstance.CardOpen(new OPService.ContractModel.Ali.CardOpenRequest() { BizContent = aliPayOCModel.BizContent, MallID = request.MallID, AuthToken = request.AuthToken });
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
                        if (isOpenCard31)
                        {
                            mallCardSNS.AliPaySourceVersion = 31;
                            var openedRecord = await ThirdPartAgentOnline.AliPayH5OpenCardRecordSaver.SaveAsync(
                                request.MallID, request.UserID, biz_card_no, aliPayOCModel.OpenID);
                            if (openedRecord == null)
                            {
                                Logger.Error($"支付宝3.1 H5开卡幂等记录未保存 MallID={request.MallID}, UserID={request.UserID}, BizCardNo={biz_card_no}");
                            }
                        }
                        await ThirdPartAgentOnline.AliPayCardUpdateCoordinator.StampOpenedAsync(mallCardSNS, aliPayOCModel.TemplateID);
                        await mallCardSNSRepo.DeleteManyAsync(t => t.MallID == request.MallID && t.Status != Mall.Enum.Status.Normal && t.UserID == request.UserID && t.SNSType == Mall.Enum.SNSType.AliPay);
                        await mallCardSNSRepo.InsertAsync(mallCardSNS);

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
                            var followUp = await AliPayCardMigrationBusiness.UpdateRoutineAsync(request.MallID,
                                request.UserID, mallCardSNS.ID, mallCardSNS.RefID, 0);
                            if (followUp.Code != 1) return followUp;
                        }
                    }
                    else
                    {
                        res.Code = (int)result.Code;
                        res.Message = result.Message;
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
            }
            //修改
            else if (request.Act == 2)
            {
                if (mallcardsns != null && request.MallCardSNSID > 0)
                    return !string.IsNullOrWhiteSpace(request.AliPayTargetTemplateID)
                        ? await AliPayCardMigrationBusiness.ExecuteAsync(request.MallID, request.UserID, mallcardsns.ID,
                            mallcardsns.RefID, request.AliPayTargetTemplateID, null)
                        : await AliPayCardMigrationBusiness.UpdateRoutineAsync(request.MallID, request.UserID,
                            mallcardsns.ID, mallcardsns.RefID, 0);
                if (mallcardsns != null)
                    return await AliPayCardMigrationBusiness.UpdateRoutineAsync(request.MallID, request.UserID,
                        mallcardsns.ID, mallcardsns.RefID, 0);
                if (useNewCardSemantics)
                    return new ResponseModel { Code = 2, Message = "支付宝卡关系尚未确认，稍后重试" };
                var aliPayOCModel = await ThirdPartAgentOnline.AlipayHelper.MallCardDTO(request.MallID, request.UserID, request.Act);
                if (aliPayOCModel != null && !string.IsNullOrEmpty(aliPayOCModel.BizContent))
                {
                    var result = Mc.OPService.Client.APIClient.GetInstance.CardUpdate(new OPService.ContractModel.Ali.AliRequest() { BizContent = aliPayOCModel.BizContent, MallID = request.MallID });
                    if (result.Code != OPService.Code.CodeEnum.Success)
                    {
                        res.Code = (int)result.Code;
                        res.Message = result.Message;
                    }
                }
                else
                {
                    var emptyReason = aliPayOCModel == null ? AliPayOpenCardEmptyReason.None : aliPayOCModel.EmptyReason;
                    if (emptyReason == AliPayOpenCardEmptyReason.NoLocalCard || emptyReason == AliPayOpenCardEmptyReason.NoRelation)
                    {
                        Logger.Warn($"支付宝会员卡更新跳过：{emptyReason}，MallID={request.MallID}, UserID={request.UserID}");
                        res.Code = 1;
                        res.Message = "本地无可用会员卡，跳过";
                    }
                    else if (useNewCardSemantics)
                    {
                        Logger.Error($"支付宝3.1会员卡模板缺失：{emptyReason}，MallID={request.MallID}, UserID={request.UserID}");
                        res.Code = 0;
                        res.Message = "支付宝会员卡模板缺失";
                    }
                    else
                    {
                        Logger.Warn($"支付宝3.0会员卡模板缺失，保持原兼容行为：{emptyReason}，MallID={request.MallID}, UserID={request.UserID}");
                        res.Code = 1;
                        res.Message = "支付宝会员卡模板缺失，跳过";
                    }
                }
            }
            //删除
            else if (request.Act == 3)
            {
                AlipayHelper.AliPayOpenCardModel aliPayOCModel;
                if (isAliPay31Delete)
                {
                    mallcardsns = await mallCardSNSRepo.GetAliPayIdentityAsync(request.MallID, request.UserID,
                        request.MallCardSNSID, request.RefID);
                    if (mallcardsns == null || (!string.IsNullOrWhiteSpace(request.NotDelOpenID)
                        && mallcardsns.OpenID == request.NotDelOpenID))
                        return new ResponseModel { Code = 1, Message = "原支付宝卡关系已失效或受保护，跳过删卡" };
                    var groupDelete = await AliPayGroupCardCoordinator.TryDeleteAsync(mallcardsns, request.AliPayDeleteTaskCreateTime);
                    if (groupDelete != null) return groupDelete;
                    if (request.AliPayDeleteTaskCreateTime.HasValue)
                    {
                        var openRecords = await RepositoryContainer.Resolve<MallCardDistributeRecordRepo>().GetListAsync(
                            t => t.MallID == request.MallID && t.SNSType == SNSType.AliPay
                                && t.MsgID == mallcardsns.RefID && t.Status == Status.Normal
                                && t.AliPayLastOpenAcceptedAt >= request.AliPayDeleteTaskCreateTime.Value,
                            readPreference: ReadPreference.Primary);
                        if (openRecords != null)
                        {
                            foreach (var openRecord in openRecords)
                            {
                                if (string.IsNullOrWhiteSpace(openRecord.OpenID)) continue;
                                var binding = await userSNSInfoRepo.GetAsync(t => t.MallID == openRecord.MallID
                                    && t.UserID == openRecord.UserID && t.OauthID == openRecord.OpenID
                                    && t.SNSEnum == SNSType.AliPay && t.Status == Status.Normal,
                                    readPreference: ReadPreference.Primary);
                                if (binding == null) continue;
                                await mallCardSNSRepo.UpdateOneAsync(t => t.ID == mallcardsns.ID
                                    && t.MallID == request.MallID && t.UserID == request.UserID
                                    && t.RefID == request.RefID && t.SNSType == SNSType.AliPay
                                    && t.Status == Status.Normal && t.CreateTime < request.AliPayDeleteTaskCreateTime.Value,
                                    MallCardSNSRepo.Update.Set(t => t.Status, Status.Deleted)
                                        .Set(t => t.UpdateTime, DateTime.Now));
                                Logger.Info($"支付宝3.1同卡重新领卡仅清旧关系 MallID={request.MallID}, UserID={request.UserID}, MallCardSNSID={mallcardsns.ID}, BizCardNo={mallcardsns.RefID}, OpenRecordID={openRecord.ID}");
                                return new ResponseModel { Code = 1, Message = "同卡重新领卡，仅清理本地旧关系" };
                            }
                        }
                    }
                    var outSerialNo = Guid.NewGuid().ToString("N");
                    Logger.Info($"支付宝3.1删卡发送 MallID={request.MallID}, UserID={request.UserID}, MallCardSNSID={mallcardsns.ID}, RefID={mallcardsns.RefID}, out_serial_no={outSerialNo}");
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
                    aliPayOCModel = await AlipayHelper.MallCardDTO(request.MallID, request.UserID,
                        request.Act, notDelOpenID: request.NotDelOpenID);
                }
                if (aliPayOCModel != null && !string.IsNullOrEmpty(aliPayOCModel.BizContent))
                {
                    var result = Mc.OPService.Client.APIClient.GetInstance.CardDelete(new OPService.ContractModel.Ali.AliRequest() { BizContent = aliPayOCModel.BizContent, MallID = request.MallID });
                    if (result.Code != OPService.Code.CodeEnum.Success)
                    {
                        res.Code = (int)result.Code;
                        res.Message = result.Message;
                    }
                }
            }
            return res;
        }

        /// <summary>
        /// 获取ALiPay集团商场（商场组）
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<List<long>> GetAliAppMallIDsByMallIDAndAppType(long mallID)
        {
            var scope = await AliPayCardScope.LoadAsync(mallID);
            if (scope != null) return scope.MallIDs.ToList();
            try
            {
                var res = await Mc.OPService.Client.APIClient.GetInstance.GetAliAppMallIDsByMallIDAndAppTypeAsync(
                        new OPService.ContractModel.Ali.GetAliAppMallIDsByMallIDAndAppType()
                        {
                            MallID = mallID,
                            AppType = OPService.Enum.AliAppBizType.MallGroupMemberCard
                        });

                if (res.Code == OPService.Code.CodeEnum.Success && res.Data?.Count > 0)
                {
                    return res.Data;
                }
            }
            catch (Exception ex)
            {

            }

            List<long> mallIDList = new List<long>() { mallID };
            return mallIDList;
        }

        /// <summary>
        /// 获取支付宝相关SNS关系(当前商场之外商场组内)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="oauthID"></param>
        /// <param name="accessToken"></param>
        /// <returns></returns>
        public static async Task<UserSNSInfo> GetAliPayUserSNSInfoByMallIDs(long mallID, string oauthID, string accessToken)
        {
            UserSNSInfo userSnsInfo = null;
            var scope = await AliPayCardScope.LoadAsync(mallID);
            if (scope != null)
            {
                if (!scope.IsGroup) return null;
                var project = await RepositoryContainer.Resolve<ProjectConfigRepo>().GetAsync(t => t.IDList.Contains(mallID),
                    readPreference: ReadPreference.Primary);
                if (project == null) return null;
                var candidates = await userSNSInfoRepo.GetListAsync(t => scope.MallIDs.Contains(t.MallID) && t.MallID != mallID
                    && t.OauthID == oauthID && t.SNSEnum == SNSType.AliPay && t.Status == Status.Normal,
                    limit: scope.MallIDs.Count + 1, readPreference: ReadPreference.Primary);
                if (candidates.Count > scope.MallIDs.Count) throw new InvalidOperationException("集团支付宝绑定不唯一");
                var ids = candidates.Select(t => t.UserID).Distinct().ToList();
                var users = await RepositoryContainer.Resolve<UserRepo>().GetListAsync(t => ids.Contains(t.ID)
                    && t.ProjectType == project.ID && t.Status == Status.Normal && !t.IsUserLoginOff,
                    limit: 2, readPreference: ReadPreference.Primary);
                if (users.Count > 1) throw new InvalidOperationException("集团支付宝UID关联了多个有效用户");
                return users.Count == 0 ? null : candidates.First(t => t.UserID == users[0].ID);
            }
            //查询支付宝商场组
            var mallIDList = await AliPayCardBusiness.GetAliAppMallIDsByMallIDAndAppType(mallID);
            //商场组数量大于2&&包含当前商场
            if (mallIDList?.Count > 1 && mallIDList.Contains(mallID))
            {
                //移除当前商场ID
                mallIDList.Remove(mallID);
                userSnsInfo = await userSNSInfoRepo.GetAsync(t => mallIDList.Contains(t.MallID)
                && t.OauthID == oauthID
                && t.Status == Mall.Enum.Status.Normal
                && t.SNSEnum == SNSType.AliPay,
                readPreference: ReadPreference.PrimaryPreferred);
            }

            return userSnsInfo;
        }
    }
}
