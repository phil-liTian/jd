using Mc.ClientUser.Business;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model.PubModel;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Repository.AliPay;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service
{
    public static class AliPayCardService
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
        private static AliPayBonusClearSendMeassgeTaskRepo aliPayBonusClearSendMeassgeTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AliPayBonusClearSendMeassgeTaskRepo>();
            }
        }
        private static UserSNSTokenRepo userSNSTokenRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSTokenRepo>();
            }
        }

        #endregion

        /// <summary>
        /// 获取支付宝会员卡配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetAliPayCRMConfigResponse> GetAliPayCRMConfig(GetAliPayCRMConfigRequest request)
        {
            GetAliPayCRMConfigResponse res = new GetAliPayCRMConfigResponse();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Mall.Enum.Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            var aliPayCRMConfig = await aliPayCRMConfigRepo.GetAsync(t => t.MallID == request.MallID);
            if (aliPayCRMConfig != null)
            {
                res.Data = new AliPayCRMConfigModel();
                res.Data = ModelConverter.ConvertObject<Mc.ClientUser.Entity.AliPay.AliPayCRMConfig, AliPayCRMConfigModel>(aliPayCRMConfig);
            }

            return res;
        }

        /// <summary>
        /// 支付宝小程序登录
        /// </summary>
        /// <returns></returns>
        public static async Task<LoginAliPayMiniResponse> LoginAliPayMini(LoginAliPayMiniRequest request)
        {
            LoginAliPayMiniResponse res = new LoginAliPayMiniResponse();
            if (request == null
                || request.MallID <= 0
                || string.IsNullOrEmpty(request.MiniOpenID))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }

            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallcardsetting == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—mallcardSetting不存在";
                return res;
            }
            User user = null;

            //查询支付宝用户的信息以及更新AccessToken
            //var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == request.MiniOpenID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == SNSType.AliPay, readPreference: ReadPreference.PrimaryPreferred);
            var userSnsInfo = await userSNSInfoRepo.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.OauthID == request.MiniOpenID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == SNSType.AliPay
            , UserSNSInfoRepo.Update.Set(t => t.AccessToken, request.AccessToken).Set(t => t.UpdateTime, DateTime.Now));

            #region 支付宝商场组查询与用户关系
            if (userSnsInfo == null)
            {
                userSnsInfo = await AliPayCardBusiness.GetAliPayUserSNSInfoByMallIDs(request.MallID, request.MiniOpenID, request.AccessToken);
            }
            #endregion

            if (userSnsInfo != null)
            {
                user = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.ID == userSnsInfo.UserID && t.Status == Mall.Enum.Status.Normal);
            }

            if (user == null)
            {
                res.Code = CodeEnum.UserIsNullForLogin.GetValue();
                res.Message = CodeEnum.UserIsNullForLogin.GetDesc();
                return res;
            }
            else if (user.Status == Status.Deleted)
            {
                res.Code = CodeEnum.UserIsDeleteForLogin.GetValue();
                res.Message = CodeEnum.UserIsDeleteForLogin.GetDesc();
                return res;
            }
            else if (user.Status == Status.Freezed)
            {
                res.Code = CodeEnum.UserIsFreezeForLogin.GetValue();
                res.Message = CodeEnum.UserIsFreezeForLogin.GetDesc();
                return res;
            }

            //激活集团会员
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            await userContext.ActiveMallCard(request.MallID, user.ID, "", "", "");

            //轻UID绑定
            await LightUserBusiness.BindLightUserAndUser(request.LightUID, user.ID);

            var aliPayScope = await ThirdPartAgentOnline.AliPayCardScope.LoadAsync(request.MallID);

            //获取到的用户SNS关系为其他商场
            if (userSnsInfo.MallID != request.MallID)
            {
                //绑定或更新user和authid之间关系
                await UserBusniess.BindUserAndUserSNSInfo(user.ProjectType, request.MallID, user.ID, request.MiniOpenID, SNSType.AliPay, notDelOpenID: request.MiniOpenID, appID: request.AppID);
                //获取用户SNS商场下的会员SNS && 维护SNS会员关系
                var mallCardSNS = await mallCardSNSRepo.GetAsync(t => t.MallID == userSnsInfo.MallID && t.UserID == user.ID && t.SNSType == SNSType.AliPay && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                if (mallCardSNS != null && aliPayScope == null)
                {
                    var copiedAliPayCard = new MallCardSNS()
                    {
                        MallID = request.MallID,
                        UserID = user.ID,
                        OpenID = request.MiniOpenID,
                        RefID = mallCardSNS.RefID,
                        SNSType = SNSType.AliPay,
                        AliPayAppliedTemplateID = mallCardSNS.AliPayAppliedTemplateID,
                        AliPaySourceVersion = mallCardSNS.AliPaySourceVersion,
                        AliPayMigrationPending = mallCardSNS.AliPayMigrationPending,
                        AliPayMigrationTaskID = 0
                    };
                    await ThirdPartAgentOnline.AliPayCardUpdateCoordinator.StampCopiedAsync(copiedAliPayCard, mallCardSNS);
                    await mallCardSNSRepo.InsertAsync(copiedAliPayCard);
                }
            }

            if (aliPayScope?.IsGroup == true)
                await ThirdPartAgentOnline.AliPayGroupCardCoordinator.TryRestoreAsync(request.MallID, user.ID,
                    request.MiniOpenID, aliPayScope, deferWhenBusy: true);

            #region 用户登录Token

            //更新登录数据，完成登录逻辑
            var usertoken = await UserBusniess.AddOrUpdateToken(user.Token, user.ID, user.ProjectType);

            if (string.IsNullOrWhiteSpace(usertoken.Token))
            {
                res.Code = CodeEnum.UserTokenIsNull.GetValue();
                res.Message = CodeEnum.UserTokenIsNull.GetDesc();
            }

            #endregion
            res.Data = new AliPayMiniUserLoginCModel();
            res.Data.MallID = request.MallID;
            res.Data.Token = usertoken.Token;
            res.Data.UserID = user.ID;
            res.Data.ProjectType = user.ProjectType;
            res.Data.Mobile = user.Mobile;

            #region 用户登录日志
            var userLoginLog = new UserLoginLog()
            {
                MallID = mall.ID,
                GroupID = mall.GroupID.HasValue ? mall.GroupID.Value : 0,
                ProjectID = user.ProjectType,
                UserID = user.ID,
                Token = usertoken.Token,
                IP = request.IP,
                LoginWay = UserLoginWays.AliPayMini,
            };

            await userLoginLogRepo.InsertAsync(userLoginLog);
            #endregion
            #region 用户登录发布订阅
            UserBusniess.SendUserLoginMQ(userLoginLog.ProjectID, userLoginLog.MallID, userLoginLog.UserID, user.Mobile, userLoginLog.CreateTime, userLoginLog.LoginWay, userLoginLog.Token);
            #endregion
            return res;
        }

        /// <summary>
        /// 集团商场微信登录-集团切换商场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> GroupLoginAliPayMini(GroupLoginAliPayMiniRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null
                || request.MallID <= 0
                || string.IsNullOrEmpty(request.OauthID)
                || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }

            var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallCardSetting == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—mallcardSetting不存在";
                return res;
            }
            var user = await userRepo.GetAsync(t => t.ID == request.UserID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }
            var scope = await ThirdPartAgentOnline.AliPayCardScope.LoadAsync(request.MallID);
            if (scope?.IsGroup == true && (user.ProjectType != projectConfig.ID || user.IsUserLoginOff))
                return new ResponseModel { Code = -1, Message = "用户不属于当前会员项目" };
            await UserBusniess.BindUserAndUserSNSInfo(user.ProjectType, request.MallID, user.ID, request.OauthID,
                SNSType.AliPay, notDelOpenID: scope?.IsGroup == true ? request.OauthID : null, appID: request.AppID);
            if (scope?.IsGroup == true)
            {
                var context = await ThirdPartContext.GetUserHelper(request.MallID);
                await context.ActiveMallCard(request.MallID, user.ID, "", "", "");
                await ThirdPartAgentOnline.AliPayGroupCardCoordinator.TryRestoreAsync(request.MallID, user.ID,
                    request.OauthID, scope, deferWhenBusy: true);
            }
            return res;

        }

        /// <summary>
        /// 支付宝会员变更
        /// </summary>
        /// <param name="MallCardID"></param>
        public static async Task<ResponseModel> AliPayCardNotify(AliPayCardNotifyRequest request)
        {
            return await AliPayCardBusiness.AliPayCardUpdate(request);
        }

        /// <summary>
        /// 支付宝自动积分授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> AutoIntegralAuth(AliPayAutoIntegralAuthRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null
                || request.MallID <= 0
                || string.IsNullOrEmpty(request.OpenID)
                || string.IsNullOrEmpty(request.AppID))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var autoIntegralAuth = await aliPayAutoIntegralAuthRepo.GetAsync(t => t.MallID == request.MallID
            && t.OpenID == request.OpenID
            && t.AppID == request.AppID
            && t.Status == Status.Normal,
            readPreference: ReadPreference.PrimaryPreferred);

            if (autoIntegralAuth == null)
            {
                var entity = new Entity.AliPay.AliPayAutoIntegralAuth()
                {
                    MallID = request.MallID,
                    UserID = request.UserID,
                    OpenID = request.OpenID,
                    AppID = request.AppID
                };
                await aliPayAutoIntegralAuthRepo.InsertAsync(entity);
            }
            return res;
        }

        /// <summary>
        /// 获取支付宝自动积分授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetAliPayAutoIntegralAuthResponse> GetAutoIntegralAuth(GetAliPayAutoIntegralAuthRequest request)
        {
            GetAliPayAutoIntegralAuthResponse res = new GetAliPayAutoIntegralAuthResponse();
            if (request == null
                || request.MallID <= 0
                || string.IsNullOrEmpty(request.OpenID)
                || string.IsNullOrEmpty(request.AppID))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var autoIntegralAuth = await aliPayAutoIntegralAuthRepo.GetAsync(t => t.MallID == request.MallID
            && t.OpenID == request.OpenID
            && t.AppID == request.AppID
            && t.Status == Status.Normal,
            readPreference: ReadPreference.PrimaryPreferred);

            if (autoIntegralAuth != null)
            {
                res.Data = ModelConverter.ConvertObject<AliPayAutoIntegralAuth, AliPayAutoIntegralAuthCModel>(autoIntegralAuth);
            }
            return res;
        }

        /// <summary>
        /// 删除支付宝自动积分授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> DelAutoIntegralAuth(DelAliPayAutoIntegralAuthRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null
                || request.MallID <= 0
                || string.IsNullOrEmpty(request.OpenID)
                || string.IsNullOrEmpty(request.AppID))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            //查询支付宝商场组
            var mallIDList = await AliPayCardBusiness.GetAliAppMallIDsByMallIDAndAppType(request.MallID);

            await aliPayAutoIntegralAuthRepo.FindOneAndUpdateAsync(t => mallIDList.Contains(t.MallID)
            && t.OpenID == request.OpenID
            && t.AppID == request.AppID
            && t.Status == Status.Normal,
                AliPayAutoIntegralAuthRepo.Update.Set(t => t.Status, Status.Deleted)
                .Set(t => t.UpdateTime, DateTime.Now));

            return res;
        }

        /// <summary>
        /// 添加支付宝积分清零消息发送任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> AddBonusClearSendMeassgeTask(AddAliPayBonusClearSendMeassgeTaskRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            if (request.BonusEvent == BonusAction.BonusClear_Redu.GetValue())
            {
                var task = new AliPayBonusClearSendMeassgeTask()
                {
                    GroupID = request.GroupID,
                    MallID = request.MallID,
                    UID = request.UID,
                    UserRefId = request.UserRefId,
                    Mobile = request.Mobile,
                    CardNo = request.CardNo,
                    CurrentBonus = request.CurrentBonus,
                    ChangeBonus = request.ChangeBonus,
                    ChangeTime = request.ChangeTime,
                    BonusEvent = request.BonusEvent,
                    SendTime = request.SendTime,
                    Remark = request.Remark,
                };
                await aliPayBonusClearSendMeassgeTaskRepo.InsertAsync(task, writeConcern: WriteConcern.W1);
            }
            return res;
        }
    }
}
