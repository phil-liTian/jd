using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using MongoDB.Repository;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Business;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.Mall.Entity;

namespace Mc.ClientUser.Service
{
    public class DouYinService
    {
        #region 仓储
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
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
        #endregion
        /// <summary>
        /// 抖音小程序登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<LoginDouYinMiniResponse> LoginDouYinMini(LoginDouYinMiniRequest request)
        {
            LoginDouYinMiniResponse res = new LoginDouYinMiniResponse();
            if (request == null || request.MallID == 0 || (string.IsNullOrEmpty(request.Mobile) && string.IsNullOrEmpty(request.OpenID)))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.GroupID });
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
            
            User user = null;
            var openId = string.Empty;
            UserSNSInfo usersnsinfowx = null;
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                user = await userRepo.GetAsync(r => r.Mobile == request.Mobile && r.ProjectType == projectConfig.ID && r.Status != Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);
            }
            else
            {
                if (!string.IsNullOrEmpty(request.OpenID))
                {
                    usersnsinfowx = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == request.OpenID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == SNSType.DouYin, readPreference: ReadPreference.PrimaryPreferred);
                    if (usersnsinfowx == null)
                    {
                        usersnsinfowx = await userSNSInfoRepo.GetAsync(t => projectConfig.IDList.Contains(t.MallID) && t.OauthID == request.OpenID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == SNSType.DouYin, readPreference: ReadPreference.PrimaryPreferred);
                    }
                    if (usersnsinfowx != null)
                    {
                        user = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.ID == usersnsinfowx.UserID && t.Status == Mall.Enum.Status.Normal);
                    }
                }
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
            //long olduid = 0;
            //完善 userid，openid关系
            if (!string.IsNullOrEmpty(request.OpenID))
            {
                await UserBusniess.BindUserAndUserSNSInfo(user.ProjectType, request.MallID, user.ID, request.OpenID, SNSType.DouYin, miniOpenID: "", appID: request.AppID);
                //获取抖音用户信息，暂时不做
                //var issub = await UserBusniess.WXUserInfoCheck(request.MallID, request.OpenID, user, unionID: request.UnionID);
            }

            //轻UID绑定
            await LightUserBusiness.BindLightUserAndUser(request.LightUID, user.ID);
           
            //更新登录数据，完成登录逻辑
            var usertoken = await UserBusniess.AddOrUpdateToken(user.Token, user.ID, user.ProjectType);

            //激活集团会员
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            await userContext.ActiveMallCard(request.MallID, user.ID, "", "", "");
          
            res.Data = new LoginDouYinMiniCModel();

            if (string.IsNullOrWhiteSpace(usertoken.Token))
            {
                res.Code = CodeEnum.UserTokenIsNull.GetValue();
                res.Message = CodeEnum.UserTokenIsNull.GetDesc();
            }

            res.Data.MallID = request.MallID;
            res.Data.Token = usertoken.Token;
            res.Data.UserID = user.ID;
            res.Data.ProjectType = user.ProjectType;

            #region 用户登录日志
            var userLoginLog = new UserLoginLog()
            {
                MallID = mall.ID,
                GroupID = mall.GroupID.HasValue ? mall.GroupID.Value : 0,
                ProjectID = user.ProjectType,
                UserID = user.ID,
                Token = usertoken.Token,
                LoginWay = UserLoginWays.MiniWeixin,
            };
            await userLoginLogRepo.InsertAsync(userLoginLog);
            #endregion
            #region 用户登录发布订阅
            UserBusniess.SendUserLoginMQ(userLoginLog.ProjectID, userLoginLog.MallID, userLoginLog.UserID, user.Mobile, userLoginLog.CreateTime, userLoginLog.LoginWay, userLoginLog.Token);
            #endregion
            return res;
        }
    }
}
