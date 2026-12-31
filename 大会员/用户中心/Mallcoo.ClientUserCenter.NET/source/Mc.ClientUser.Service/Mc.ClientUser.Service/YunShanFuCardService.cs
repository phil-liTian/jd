using Mc.ClientUser.Business;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model.PubModel;
using Mc.ClientUser.Repository;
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
    public static class YunShanFuCardService
    {
        #region 仓储

        private static MallRepo mallRepo
        {
            get { return RepositoryContainer.Resolve<MallRepo>(); }
        }

        private static ProjectConfigRepo projectConfigRepo
        {
            get { return RepositoryContainer.Resolve<ProjectConfigRepo>(); }
        }

        private static MallCardSettingRepo mallCardSettingRepo
        {
            get { return RepositoryContainer.Resolve<MallCardSettingRepo>(); }
        }

        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get { return RepositoryContainer.Resolve<UserSNSInfoRepo>(); }
        }

        private static UserRepo userRepo
        {
            get { return RepositoryContainer.Resolve<UserRepo>(); }
        }

        private static UserLoginLogRepo userLoginLogRepo
        {
            get { return RepositoryContainer.Resolve<UserLoginLogRepo>(); }
        }

        private static MallCardSNSRepo mallCardSNSRepo
        {
            get { return RepositoryContainer.Resolve<MallCardSNSRepo>(); }
        }

        private static MallConfigRepo mallConfigRepo
        {
            get { return RepositoryContainer.Resolve<MallConfigRepo>(); }
        }

        private static MallCardRepo mallCardRepo
        {
            get { return RepositoryContainer.Resolve<MallCardRepo>(); }
        }

        private static AutoIntegralAuthSNSRepo _autoIntegralAuthSnsRepo = RepositoryContainer.Resolve<AutoIntegralAuthSNSRepo>();

        #endregion

        /// <summary>
        /// 云闪付小程序登录
        /// </summary>
        /// <returns></returns>
        public static async Task<LoginYunShanFuMiniResponse> LoginYunShanFuMini(LoginYunShanFuMiniRequest request)
        {
            LoginYunShanFuMiniResponse res = new LoginYunShanFuMiniResponse();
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

            //查询用户的信息以及更新AccessToken
            var userSnsInfo = await userSNSInfoRepo.FindOneAndUpdateAsync(
                t => t.MallID == request.MallID && t.OauthID == request.MiniOpenID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == SNSType.Yunshanfu
                , UserSNSInfoRepo.Update.Set(t => t.AccessToken, request.AccessToken).Set(t => t.UpdateTime, DateTime.Now));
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

            //轻UID绑定
            await LightUserBusiness.BindLightUserAndUser(request.LightUID, user.ID);

            #region 用户登录Token

            //更新登录数据，完成登录逻辑
            var usertoken = await UserBusniess.AddOrUpdateToken(user.Token, user.ID, user.ProjectType);

            if (string.IsNullOrWhiteSpace(usertoken.Token))
            {
                res.Code = CodeEnum.UserTokenIsNull.GetValue();
                res.Message = CodeEnum.UserTokenIsNull.GetDesc();
            }

            #endregion

            res.Data = new YunShanFuMiniUserLoginCModel();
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
                LoginWay = UserLoginWays.YunShanFu,
            };

            await userLoginLogRepo.InsertAsync(userLoginLog);

            #endregion

            #region 用户登录发布订阅

            UserBusniess.SendUserLoginMQ(userLoginLog.ProjectID, userLoginLog.MallID, userLoginLog.UserID, user.Mobile, userLoginLog.CreateTime, userLoginLog.LoginWay, userLoginLog.Token);

            #endregion

            //激活集团会员
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            await userContext.ActiveMallCard(request.MallID, user.ID, "", "", "");

            return res;
        }

        /// <summary>
        /// 云闪付用户取消自动积分授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> CancelAsync(YunshanfuUserAuthCancelNotifyRequest request)
        {
            var res = new ResponseModel();
            if (request == null
                || request.MallID <= 0
                || string.IsNullOrEmpty(request.OpenID)
                || string.IsNullOrEmpty(request.AppID))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            await _autoIntegralAuthSnsRepo.CancelAsync(request.MallID, request.OpenID, request.AppID, SNSType.Yunshanfu);

            return res;
        }
    }
}