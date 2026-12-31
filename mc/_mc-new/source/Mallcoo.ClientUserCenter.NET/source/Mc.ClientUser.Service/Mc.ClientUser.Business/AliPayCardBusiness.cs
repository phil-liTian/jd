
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
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Client;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Cache;
using Mc.ClientUser.MQ.Model.PubModel;
using Mc.ClientUser.MQ;

namespace Mc.ClientUser.Business
{
    /// <summary>
    /// 支付宝会员卡
    /// </summary>
    public class AliPayCardBusiness
    {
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
            var mallcardsns = await mallCardSNSRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.UserID == request.UserID && t.SNSType == Mall.Enum.SNSType.AliPay, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (request.Act == 2 && mallcardsns == null)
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
                            var aliPayOCModel1 = await ThirdPartAgentOnline.AlipayHelper.MallCardDTO(request.MallID, request.UserID, 2);
                            if (aliPayOCModel1 != null && !string.IsNullOrEmpty(aliPayOCModel1.BizContent))
                            {
                                Mc.OPService.Client.APIClient.GetInstance.CardUpdate(new OPService.ContractModel.Ali.AliRequest() { BizContent = aliPayOCModel1.BizContent, MallID = request.MallID });
                            }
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
            }
            //删除
            else if (request.Act == 3)
            {
                var aliPayOCModel = await ThirdPartAgentOnline.AlipayHelper.MallCardDTO(request.MallID, request.UserID, request.Act,notDelOpenID:request.NotDelOpenID);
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
