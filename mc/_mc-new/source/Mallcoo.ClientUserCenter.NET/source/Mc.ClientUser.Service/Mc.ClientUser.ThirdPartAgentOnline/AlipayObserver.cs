using Mc.ClientUser.Entity;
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

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    /// <summary>
    /// 口碑付费会员
    /// </summary>
    public class AlipayObserver : Observer
    {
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
            ResponseModel res = new ResponseModel();
            var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallconfig == null || mallconfig.CRMSNSTypeList == null || !mallconfig.CRMSNSTypeList.Contains(Mall.Enum.SNSType.AliPay))
            {
                return res;
            }
            var mallcardsns = await mallCardSNSRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.UserID == request.UserID && t.SNSType == Mall.Enum.SNSType.AliPay, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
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
                var aliPayOCModel = await AlipayHelper.MallCardDTO(request.MallID, request.UserID, request.Act);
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
                            OpenID = aliPayOCModel.OpenID
                        };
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
                            var aliPayOCModel1 = await AlipayHelper.MallCardDTO(request.MallID, request.UserID, 2);
                            if (aliPayOCModel1 != null && !string.IsNullOrEmpty(aliPayOCModel1.BizContent))
                            {
                                Mc.OPService.Client.APIClient.GetInstance.CardUpdate(new OPService.ContractModel.Ali.AliRequest() { BizContent = aliPayOCModel1.BizContent, MallID = request.MallID });
                            }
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
            }
            //修改
            else if (request.Act == 2)
            {
                var aliPayOCModel = await AlipayHelper.MallCardDTO(request.MallID, request.UserID, request.Act, request.Bonus);
                if (aliPayOCModel != null && !string.IsNullOrEmpty(aliPayOCModel.BizContent))
                {
                    var result = Mc.OPService.Client.APIClient.GetInstance.CardUpdate(new OPService.ContractModel.Ali.AliRequest() { BizContent = aliPayOCModel.BizContent, MallID = request.MallID });
                    if (result.Code == OPService.Code.CodeEnum.Success)
                    { }
                }
            }
            //删除
            else if (request.Act == 3)
            {
                var aliPayOCModel = await AlipayHelper.MallCardDTO(request.MallID, request.UserID, request.Act);
                if (aliPayOCModel != null && !string.IsNullOrEmpty(aliPayOCModel.BizContent))
                {
                    var result = Mc.OPService.Client.APIClient.GetInstance.CardDelete(new OPService.ContractModel.Ali.AliRequest() { BizContent = aliPayOCModel.BizContent, MallID = request.MallID });
                    if (result.Code == OPService.Code.CodeEnum.Success)
                    { }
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
            var mccsnshas = await memberCardConfigSNSRepo.GetAsync(t => t.MallID == request.MallID && t.MemberCardConfigID == request.MemberCardConfigID && t.SNSType == Mall.Enum.SNSType.AliPay);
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
                    };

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
                     && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.MallID, t.OauthID });

            if (userSNSInfoList == null || userSNSInfoList.Count == 0)
            {
                return res;
            }

            foreach (var userSNSInfoItem in userSNSInfoList)
            {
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

            var mccsns = await memberCardConfigSNSRepo.GetAsync(t => t.MallID == request.MallID && t.MemberCardConfigID == request.MemberCardConfigID && t.SNSType == Mall.Enum.SNSType.AliPay, readPreference: ReadPreference.PrimaryPreferred);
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
