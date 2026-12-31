using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service
{
    /// <summary>
    /// 权限服务
    /// </summary>
    public class AuthorityService
    {
        #region 初始化

        /// <summary>
        /// 应用--异步仓储
        /// </summary>
        private AppRepositoryAsync appRepAsync
        {
            get { return RepositoryContainer.Resolve<AppRepositoryAsync>(); }
        }

        /// <summary>
        /// 开发者信息--异步仓储
        /// </summary>
        private DeveloperInfoRepositoryAsync diRepAsync
        {
            get { return RepositoryContainer.Resolve<DeveloperInfoRepositoryAsync>(); }
        }

        /// <summary>
        /// 开发者权限-异步仓储
        /// </summary>
        private DeveloperAuthorityRepositoryAsync daRepAsync
        {
            get { return RepositoryContainer.Resolve<DeveloperAuthorityRepositoryAsync>(); }
        }

        /// <summary>
        /// 权限表--异步仓储
        /// </summary>
        private AuthorityRepositoryAsync authRepAsync
        {
            get { return RepositoryContainer.Resolve<AuthorityRepositoryAsync>(); }
        }

        /// <summary>
        /// 应用密钥--异步仓储
        /// </summary>
        private AppKeyRepositoryAsync appKeyRepAsync
        {
            get { return RepositoryContainer.Resolve<AppKeyRepositoryAsync>(); }
        }

        /// <summary>
        /// 应用类型角色关联表--异步仓储
        /// </summary>
        private AppTypeOpenRoleRepositoryAsync atorRepAsync
        {
            get { return RepositoryContainer.Resolve<AppTypeOpenRoleRepositoryAsync>(); }
        }

        /// <summary>
        /// 角色权限关联表--异步仓储
        /// </summary>
        private OpenRoleAuthorityRepositoryAsync oraRepAsync
        {
            get { return RepositoryContainer.Resolve<OpenRoleAuthorityRepositoryAsync>(); }
        }

        /// <summary>
        /// 令牌表-异步仓储
        /// </summary>
        private static OAuthTokenRepositoryAsync oatRepAsync
        {
            get { return RepositoryContainer.Resolve<OAuthTokenRepositoryAsync>(); }
        }
        /// <summary>
        /// 令牌表-异步仓储（后台用户）
        /// </summary>
        private static MpOAuthTokenRepositoryAsync mpoatRepAsync
        {
            get { return RepositoryContainer.Resolve<MpOAuthTokenRepositoryAsync>(); }
        }

        /// <summary>
        /// 基础应用类型角色关联表--异步仓储
        /// </summary>
        private static BaseAppTypeOpenRoleRepositoryAsync batorRepAsync
        {
            get { return RepositoryContainer.Resolve<BaseAppTypeOpenRoleRepositoryAsync>(); }
        }

        #endregion

        #region 检查接口权限

        /// <summary>
        /// 检查接口权限
        /// </summary>
        /// <param name="AppID">应用ID</param>
        /// <param name="PublicKey">公钥</param>
        /// <param name="APIName">接口名称(例：/coupon/getCoupon)</param>
        /// <returns>成功则返回私钥</returns>
        public async Task<APIResponse<CheckAPIAuthority>> CheckAPIAuthority(string AppID, string PublicKey, string APIName, string mallId = null)
        {
            var result = new APIResponse<CheckAPIAuthority>();

            //通过公钥查询应用信息
            var appkey = await appKeyRepAsync.GetByPublicKey(PublicKey);
            if (appkey == null)
            {
                result.Code = (int)ClientCode.PublicKeyError;
                result.Message = ClientCode.PublicKeyError.Description();
                return result;
            }

            //判断应用与公钥是否匹配
            if (!appkey.AppIDList.Contains(AppID))
            {
                result.Code = (int)ClientCode.PublicKeyError;
                result.Message = ClientCode.PublicKeyError.Description();
                return result;
            }

            //判断此公钥是否为零时公钥，且是否已经过期
            if (appkey.IsTemporary && appkey.AnnulTime > DateTime.Now)
            {
                result.Code = (int)ClientCode.PublicKeyExpired;
                result.Message = ClientCode.PublicKeyExpired.Description();
                return result;
            }

            //通过应用ID查询应用信息
            var app = await appRepAsync.GetByAppID(AppID);
            if (app == null || app.State != Mc.Mall.Enum.Status.Normal)
            {
                result.Code = (int)ClientCode.AppNotExistent;
                result.Message = ClientCode.AppNotExistent.Description();
                return result;
            }

            if (appkey.DeveloperInfoID != app.DeveloperInfoID)
            {
                result.Code = (int)ClientCode.PublicKeyError;
                result.Message = ClientCode.PublicKeyError.Description();
                return result;
            }

            //判断是否为临时应用
            if (!app.IsPerpetual)
            {
                //判断应用是否开始
                if (app.BeginTime > DateTime.Now)
                {
                    result.Code = (int)ClientCode.AppNotStart;
                    result.Message = ClientCode.AppNotStart.Description();
                    return result;
                }

                //判断应用是否过期
                if (app.EndTime < DateTime.Now)
                {
                    result.Code = (int)ClientCode.AppExpired;
                    result.Message = ClientCode.AppExpired.Description();
                    return result;
                }
            }

            //通过开发者ID查询开发者信息
            var di = await diRepAsync.GetAsync(x => x.ID == app.DeveloperInfoID, y => new { y.ID, y.State, y.Name, y.DisableOutputAddress, y.DisableOutputEmail, y.DisableOutputMobile, y.DisableOutputPlateNumber, y.DisableOutputQQ, y.DisableOutputWXID, y.IsCheckSensitiveInfo });
            if (di == null || di.State != Mc.Mall.Enum.Status.Normal)
            {
                result.Code = (int)ClientCode.DeveloperFreezed;
                result.Message = ClientCode.DeveloperFreezed.Description();
                return result;
            }

            //通过接口名称查询接口权限
            var auth = await authRepAsync.GetByAPIName(APIName);
            if (auth == null)
            {
                result.Code = (int)ClientCode.APINotExistent;
                result.Message = ClientCode.APINotExistent.Description();
                return result;
            }

            //角色ID
            var openRoleIDList = new List<long>();
            //判断使用的是基础应用类型还是自定义应用类型
            if (app.IsBaseType == true)
            {
                //获取应用类型与角色关联数据
                var batorList = await batorRepAsync.GetListByAppTypeID(app.AppTypeID);
                if (batorList == null || batorList.Count == 0)
                {
                    result.Code = (int)ClientCode.Error;
                    result.Message = "应用类型与角色关联数据不存在";
                    return result;
                }
                openRoleIDList = batorList.Select(r => r.OpenRoleID).ToList();
            }
            else
            {
                //获取应用类型与角色关联数据
                var atorList = await atorRepAsync.GetListByAppTypeID(app.AppTypeID);
                if (atorList == null || atorList.Count == 0)
                {
                    result.Code = (int)ClientCode.Error;
                    result.Message = "应用类型与角色关联数据不存在";
                    return result;
                }
                openRoleIDList = atorList.Select(r => r.OpenRoleID).ToList();
            }

            //获取角色与权限关联数据
            var ora = await oraRepAsync.GetByRoleIDAndAuthID(openRoleIDList, auth.ID);
            if (ora == null)
            {
                result.Code = (int)ClientCode.NotPermission;
                result.Message = ClientCode.NotPermission.Description();
                return result;
            }

            //检验传入的商场ID商场
            var checkMall = CheckMallID(app, mallId);
            if (checkMall.Code != 1)
            {
                result.Code = checkMall.Code;
                result.Message = checkMall.Message;
                return result;
            }

            result.Data = new CheckAPIAuthority();
            result.Data.PrivateKey = appkey.PrivateKey;
            result.Data.PublicKey = PublicKey;
            result.Data.MallID = app.MallID;
            result.Data.MallGroupID = app.MallGroupID.HasValue ? app.MallGroupID.Value : 0;
            result.Data.MallIDList = app.MallIDList;
            result.Data.DevID = di.ID;
            result.Data.DevName = di.Name;
            result.Data.AppID = app.ID;
            result.Data.OrgType = app.OrgType;
            result.Data.AppName = app.Name;
            result.Data.ProjectID = appkey.ProjectID;
            result.Data.IsCheckSensitiveInfo = di.IsCheckSensitiveInfo;
            result.Data.DisableOutputWXID = di.DisableOutputWXID;
            result.Data.DisableOutputQQ = di.DisableOutputQQ;
            result.Data.DisableOutputPlateNumber = di.DisableOutputPlateNumber;
            result.Data.DisableOutputMobile = di.DisableOutputMobile;
            result.Data.DisableOutputEmail = di.DisableOutputEmail;
            result.Data.DisableOutputAddress = di.DisableOutputAddress;
            result.Code = (int)ClientCode.Success;
            return result;
        }

        #endregion

        #region 检查Token是否有效

        /// <summary>
        /// 检查Token是否有效
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<APIResponse<CheckToken>> CheckToken(string token)
        {
            var result = new APIResponse<CheckToken>();

            //查询Token是否存在
            var oat = await oatRepAsync.GetByToken(token);
            if (oat == null)
            {
                result.Code = (int)ClientCode.TokenError;
                result.Message = ClientCode.TokenError.Description();
                return result;
            }

            if (oat.Status != Mc.Mall.Enum.Status.Normal)
            {
                result.Code = (int)ClientCode.TokenError;
                result.Message = ClientCode.TokenError.Description();
                return result;
            }

            var expiredTime = oat.EndTime - DateTime.Now;
            //判断Token是否已经过期
            if (expiredTime.TotalMinutes < 1)
            {
                result.Code = (int)ClientCode.TokenExpired;
                result.Message = ClientCode.TokenExpired.Description();
                return result;
            }

            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();
            result.Data = new CheckToken();
            result.Data.DevID = oat.DeveloperInfoID;
            result.Data.EndTime = Convert.ToInt64(Math.Round(expiredTime.TotalMinutes));
            result.Data.ProjectID = oat.ProjectID;
            result.Data.Type = oat.Type;
            result.Data.UserID = oat.UserID;
            result.Data.UserToken = oat.UserToken;
            return result;
        }

        #endregion

        #region 检查Token是否有效（后端）

        /// <summary>
        /// 检查Token是否有效（后端）
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<APIResponse<CheckToken>> CheckMpToken(string token)
        {
            var result = new APIResponse<CheckToken>();

            //查询Token是否存在
            var oat = await mpoatRepAsync.GetByToken(token);
            if (oat == null)
            {
                result.Code = (int)ClientCode.TokenError;
                result.Message = ClientCode.TokenError.Description();
                return result;
            }

            if (oat.Status != Mc.Mall.Enum.Status.Normal)
            {
                result.Code = (int)ClientCode.TokenError;
                result.Message = ClientCode.TokenError.Description();
                return result;
            }

            var expiredTime = oat.EndTime - DateTime.Now;
            //判断Token是否已经过期
            if (expiredTime.TotalMinutes < 1)
            {
                result.Code = (int)ClientCode.TokenExpired;
                result.Message = ClientCode.TokenExpired.Description();
                return result;
            }

            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();
            result.Data = new CheckToken();
            result.Data.DevID = oat.DeveloperInfoID;
            result.Data.EndTime = Convert.ToInt64(Math.Round(expiredTime.TotalMinutes));
            result.Data.ProjectID = oat.ProjectID;
            result.Data.Type = oat.Type;
            result.Data.UserID = oat.UserID;
            result.Data.UserToken = oat.UserToken;
            return result;
        }

        #endregion

        #region 检验商场权限
        /// <summary>
        /// 检验商场权限
        /// </summary>
        /// <param name="app"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public APIResponse<long> CheckMallID(App app, string mallId)
        {
            var defaultMallId = -1000;
            var result = new APIResponse<long> { Code = 1 };
            if (app.OrgType == 2)
            {
                //商场应用直接过
                return result;
            }
            if (string.IsNullOrWhiteSpace(mallId))
            {
                //商场ID未传，直接过，值赋予-1000，防止业务接口有商场为0的数据，暂不考虑商场ID未传的情况
                app.MallID = defaultMallId;
                return result;
            }
            long mallIdValue;
            if (!long.TryParse(mallId, out mallIdValue))
            {
                //商场ID格式不正确
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "请传入正确格式的商场ID";
                return result;
            }

            long? mallGroupID = null;
            try
            {
                var mallInfo = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mc.Mall.Service.ContractModel.GetMallInfoRequest { MallID = mallIdValue });
                if (mallInfo.Code != 1 || mallInfo.Data == null)
                {
                    result.Code = (int)ClientCode.ParamsError;
                    result.Message = "商场信息不存在";
                    return result;
                }
                mallGroupID = mallInfo.Data.GroupID;
            }
            catch { }

            if (app.MallIDList != null && app.MallIDList.Count > 0)
            {
                if (!app.MallIDList.Contains(mallIdValue))
                {
                    result.Code = (int)ClientCode.ParamsError;
                    result.Message = "无权操作该商场";
                    return result;
                }
            }
            else
            {
                if (app.OrgType == 1 && mallGroupID != app.MallGroupID)
                {
                    result.Code = (int)ClientCode.ParamsError;
                    result.Message = "无权操作该商场";
                    return result;
                }
            }
            app.MallID = mallIdValue;
            return result;

        }
        #endregion
    }
}
