using Mc.ClientUser.Auth.CacheClient;
using Mc.OpenPlatform.ClientApp.WebSite.Core;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.WebSite.Areas.User.Controllers.V1
{
    /// <summary>
    /// 授权登录
    /// </summary>
    [Route("User/V1/[controller]")]
    public class OAuthController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 权限服务
        /// </summary>
        private static AuthorityService authService = new AuthorityService();

        /// <summary>
        /// 授权登录服务
        /// </summary>
        private static OAuthService oauthService = new OAuthService();

        private static char[] split = new[] { ',' };

        #endregion

        #region 用户基础信息授权页面

        /// <summary>
        /// 用户基础信息授权页面
        /// </summary>
        /// <param name="AppID">应用ID（由猫酷统一提供）</param>
        /// <param name="PublicKey">公钥（由猫酷统一提供）</param>
        /// <param name="CallbackUrl">回调地址（一定要进行URL编码）</param>
        /// <param name="TraceID">追踪ID【请求进入时生成的日志ID】</param>
        /// <returns></returns>
        [Route("BaseInfo")]
        public async Task<ActionResult> BaseInfo(string AppID, string PublicKey, string CallbackUrl, string TraceID = null)
        {
            #region 新增进入日志

            var apiName = "/User/V1/OAuth/BaseInfo/";
            var context = TraceID == null ? string.Format("CallbackUrl=【{0}】;", CallbackUrl) : string.Format("CallbackUrl=【{0}】;TraceID=【{1}】", CallbackUrl, TraceID);
            //新增日志
            var traceID = await AddAPILog(apiName, context, AppID, PublicKey, TraceID);
            HttpContext.Request.Headers.Add(nameof(WebConfig.Mc_LogTraceID), traceID);

            #endregion

            //判断参数是否传入
            if (string.IsNullOrWhiteSpace(AppID) || string.IsNullOrWhiteSpace(PublicKey) || string.IsNullOrWhiteSpace(CallbackUrl))
            {
                #region 新增返回日志

                //新增日志
                await AddAPILog(apiName, "参数错误", AppID, PublicKey, traceID);

                #endregion

                return Redirect(WebConfig.Site_MP_OAuth + "error/index?msg=参数错误");
            }

            //检查接口权限
            var authResult = await authService.CheckAPIAuthority(AppID.Trim(), PublicKey.Trim(), "/User/OAuth/BaseInfo/");
            if (authResult.Code != 1)
            {
                #region 新增返回日志

                //新增日志
                await AddAPILog(apiName, authResult.Message, AppID, PublicKey, traceID);

                #endregion
                return Redirect(WebConfig.Site_MP_OAuth + "error/index?msg=" + authResult.Message);
            }

            //判断用户是否已经登录
            if (string.IsNullOrEmpty(_Token_Lapp))
            {
                //未登录，跳转到轻应用进行登录
                var RedirectUrl = GetLappLoginUrl_BaseInfo_V1(authResult.Data.MallID, AppID, GetLappLoginCallbackUrl_BaseInfo_V1(AppID, PublicKey, CallbackUrl, traceID));
                return Redirect(RedirectUrl);
            }
            //用户是已经登录,判断是否是对应商场
            if (!string.IsNullOrEmpty(_Token_Lapp) && _MallID != authResult.Data.MallID)
            {
                //未登录，跳转到轻应用进行登录
                var RedirectUrl = GetLappLoginUrl_BaseInfo_V1(authResult.Data.MallID, AppID, GetLappLoginCallbackUrl_BaseInfo_V1(AppID, PublicKey, CallbackUrl, traceID));
                return Redirect(RedirectUrl);
            }

            var _temp = _Token_Lapp.Split(split, StringSplitOptions.RemoveEmptyEntries);

            var clientUser=RepositoryContainer.Resolve<UserAuthClient>();
            var res = clientUser.GetUIDByToken(_temp[0]);
            if (res.Data < 1)
            {
                //Token获取用户信息失败，跳转到轻应用进行登录
                var RedirectUrl = GetLappLoginUrl_BaseInfo_V1(authResult.Data.MallID, AppID, GetLappLoginCallbackUrl_BaseInfo_V1(AppID, PublicKey, CallbackUrl, traceID));
                return Redirect(RedirectUrl);
            }

            //调用用户中心接口获取【用户信息】
            var resUser = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUser(new ClientUser.Service.ContractModel.UserGetRequest() { MallID = authResult.Data.MallID, UID = res.Data });
            if (resUser.Code != 1 || resUser.Data == null)
            {
                #region 新增返回日志

                //新增日志
                await AddAPILog(apiName, resUser.Message, AppID, PublicKey, traceID);

                #endregion
                return Redirect(WebConfig.Site_MP_OAuth + "error/index?msg=" + resUser.Message);
            }

            if (resUser.Data.Status != Mall.Enum.Status.Normal)
            {
                var msg = "目前的用户状态为：【" + resUser.Data.Status.Description_OP() + "】,无法进行授权登录操作！";

                #region 新增返回日志

                //新增日志
                await AddAPILog(apiName, msg, AppID, PublicKey, traceID);

                #endregion
                return Redirect(WebConfig.Site_MP_OAuth + "error/index?msg=" + msg);
            }

            //查询用户是否存在
            var ou = await oauthService.GetOpenUser(resUser.Data.ID, authResult.Data.ProjectID, authResult.Data.DevID);
            if (ou == null)
            {
                ou = new OpenUser();
                ou.CreateTime = DateTime.Now;
                ou.ProjectID = authResult.Data.ProjectID;
                ou.OpenUserID = Mc.Util.GUDIHelper.GetBy16();
                ou.Type = UserType.SP_Lapp;
                ou.UserID = resUser.Data.ID;
                ou.DeveloperInfoID = authResult.Data.DevID;
                //新增用户
                ou = await oauthService.AddOpenUser(ou);
            }

            #region 创建Ticket

            var oatt = new OAuthTempTicket();
            oatt.CreateTime = DateTime.Now;
            oatt.ProjectID = authResult.Data.ProjectID;
            oatt.Ticket = Mc.Util.GUDIHelper.GetBy16();
            oatt.Type = UserType.SP_Lapp;
            oatt.UpdateTime = oatt.CreateTime;
            oatt.UserID = resUser.Data.ID;
            oatt.DeveloperInfoID = authResult.Data.DevID;
            //新增Ticket
            await oauthService.AddOAuthTempTicket(oatt);

            #endregion

            var url = string.Format("{0}{1}Ticket={2}&DataSource={3}", CallbackUrl, (CallbackUrl.IndexOf('?') > 0 ? "&" : "?"), HttpUtility.UrlEncode(Mc.Web.Util.EncryptHelper.DesEncrypt(oatt.Ticket, authResult.Data.PrivateKey)), (int)DataSource);

            #region 新增返回日志

            //新增日志
            await AddAPILog(apiName, url, AppID, PublicKey, traceID);

            #endregion

            return Redirect(url);
            //return View("V1/BaseInfo");
        }

        /// <summary>
        /// 用户基础信息授权页面
        /// </summary>
        /// <param name="AppID">应用ID（由猫酷统一提供）</param>
        /// <param name="PublicKey">公钥（由猫酷统一提供）</param>
        /// <param name="CallbackUrl">回调地址（一定要进行URL编码）</param>
        /// <param name="TraceID">追踪ID【请求进入时生成的日志ID】</param>
        /// <returns></returns>
        [Route("LiteAppBaseInfo")]
        public async Task<ActionResult> LiteAppBaseInfo(string AppID, string PublicKey, string CallbackUrl, string TraceID = null, int isGoSuccessPage = 0)
        {
            #region 新增进入日志

            var apiName = "/User/V2/OAuth/LiteAppBaseInfo/";
            var context = TraceID == null ? string.Format("CallbackUrl=【{0}】;", CallbackUrl) : string.Format("CallbackUrl=【{0}】;TraceID=【{1}】", CallbackUrl, TraceID);
            //新增日志
            var traceID = await AddAPILog(apiName, context, AppID, PublicKey, TraceID);
            HttpContext.Request.Headers.Add(nameof(WebConfig.Mc_LogTraceID), traceID);

            #endregion

            //判断参数是否传入
            if (string.IsNullOrWhiteSpace(AppID) || string.IsNullOrWhiteSpace(PublicKey) || string.IsNullOrWhiteSpace(CallbackUrl))
            {
                #region 新增返回日志

                //新增日志
                await AddAPILog(apiName, "参数错误", AppID, PublicKey, traceID);

                #endregion

                return Redirect(WebConfig.Site_MP_OAuth + "error/index?msg=参数错误");
            }

            //检查接口权限
            
            var authResult = await authService.CheckAPIAuthority(AppID.Trim(), PublicKey.Trim(), "/User/OAuth/LiteAppBaseInfo/");
            if (authResult.Code != 1)
            {
                #region 新增返回日志

                //新增日志
                await AddAPILog(apiName, authResult.Message, AppID, PublicKey, traceID);

                #endregion
                return Redirect(WebConfig.Site_MP_OAuth + "error/index?msg=" + authResult.Message);
            }

            //判断用户是否已经登录
            if (string.IsNullOrEmpty(_Token_Lapp))
            {
                //未登录，跳转到轻应用进行登录
                var RedirectUrl = GetLappLoginUrl_BaseInfo_H5InApplets(authResult.Data.MallID, AppID, GetLappLoginCallbackUrl_LiteAppBaseInfo_V1(AppID, PublicKey, CallbackUrl, traceID), isGoSuccessPage);
                return Redirect(RedirectUrl);
            }

            //用户是已经登录,判断是否是对应商场
            if (!string.IsNullOrEmpty(_Token_Lapp) && _MallID != authResult.Data.MallID)
            {
                //登录商场不匹配，跳转到轻应用进行登录
                var RedirectUrl = GetLappLoginUrl_BaseInfo_H5InApplets(authResult.Data.MallID, AppID, GetLappLoginCallbackUrl_LiteAppBaseInfo_V1(AppID, PublicKey, CallbackUrl, traceID), isGoSuccessPage);
                return Redirect(RedirectUrl);
            }

            var _temp = _Token_Lapp.Split(split, StringSplitOptions.RemoveEmptyEntries);

            var clientUser = RepositoryContainer.Resolve<UserAuthClient>();
            var res = clientUser.GetUIDByToken(_temp[0]);
            if (res.Data < 1)
            {
                //Token获取用户信息失败，跳转到轻应用进行登录
                var RedirectUrl = GetLappLoginUrl_BaseInfo_H5InApplets(authResult.Data.MallID, AppID, GetLappLoginCallbackUrl_LiteAppBaseInfo_V1(AppID, PublicKey, CallbackUrl, traceID), isGoSuccessPage);
                return Redirect(RedirectUrl);
            }

            //调用用户中心接口获取【用户信息】
            var resUser = ClientUser.Service.Client.APIClient.GetInstance.GetUser(new ClientUser.Service.ContractModel.UserGetRequest() { MallID = authResult.Data.MallID, UID = res.Data });
            if (resUser.Code != 1 || resUser.Data == null)
            {
                if(resUser.Code == 311)
                {
                    //对于这种情况单独处理一下，让他直接跳转登录
                    #region 新增返回日志
                    //新增日志
                    await AddAPILog(apiName, resUser.Message, AppID, PublicKey, traceID);
                    #endregion

                    //Token获取用户信息失败，跳转到轻应用进行登录
                    var RedirectUrl = GetLappLoginUrl_BaseInfo_H5InApplets(authResult.Data.MallID, AppID, GetLappLoginCallbackUrl_LiteAppBaseInfo_V1(AppID, PublicKey, CallbackUrl, traceID), isGoSuccessPage);
                    return Redirect(RedirectUrl);
                }
                else
                {
                    #region 新增返回日志

                    //新增日志
                    await AddAPILog(apiName, resUser.Message, AppID, PublicKey, traceID);

                    #endregion
                    return Redirect(WebConfig.Site_MP_OAuth + "error/index?msg=" + resUser.Message);
                }
            }

            if (resUser.Data.Status != Mall.Enum.Status.Normal)
            {
                var msg = "目前的用户状态为：【" + resUser.Data.Status.Description_OP() + "】,无法进行授权登录操作！";

                #region 新增返回日志

                //新增日志
                await AddAPILog(apiName, msg, AppID, PublicKey, traceID);

                #endregion
                return Redirect(WebConfig.Site_MP_OAuth + "error/index?msg=" + msg);
            }

            //查询用户是否存在
            var ou = await oauthService.GetOpenUser(resUser.Data.ID, authResult.Data.ProjectID, authResult.Data.DevID);
            if (ou == null)
            {
                ou = new OpenUser();
                ou.CreateTime = DateTime.Now;
                ou.ProjectID = authResult.Data.ProjectID;
                ou.OpenUserID = Mc.Util.GUDIHelper.GetBy16();
                ou.Type = UserType.SP_Lapp;
                ou.UserID = resUser.Data.ID;
                ou.DeveloperInfoID = authResult.Data.DevID;
                //新增用户
                ou = await oauthService.AddOpenUser(ou);
            }

            #region 创建Ticket

            var oatt = new OAuthTempTicket();
            oatt.CreateTime = DateTime.Now;
            oatt.ProjectID = authResult.Data.ProjectID;
            oatt.Ticket = Mc.Util.GUDIHelper.GetBy16();
            oatt.Type = UserType.SP_Lapp;
            oatt.UpdateTime = oatt.CreateTime;
            oatt.UserID = resUser.Data.ID;
            oatt.DeveloperInfoID = authResult.Data.DevID;
            //新增Ticket
            await oauthService.AddOAuthTempTicket(oatt);

            #endregion

            var url = string.Format("{0}{1}Ticket={2}&DataSource={3}", CallbackUrl, (CallbackUrl.IndexOf('?') > 0 ? "&" : "?"), HttpUtility.UrlEncode(oatt.Ticket), (int)DataSource);

            #region 新增返回日志

            //新增日志
            await AddAPILog(apiName, url, AppID, PublicKey, traceID);

            #endregion

            return Redirect(url);
        }

        #endregion

        #region 用户会员卡信息授权页面

        /// <summary>
        /// 用户会员卡信息授权页面
        /// </summary>
        /// <param name="AppID">应用ID（由猫酷统一提供）</param>
        /// <param name="PublicKey">公钥（由猫酷统一提供）</param>
        /// <param name="CallbackUrl">回调地址（一定要进行URL编码）</param>
        /// <param name="TraceID">追踪ID【请求进入时生成的日志ID】</param>
        /// <returns></returns>
        [Route("CardInfo")]
        public async Task<ActionResult> CardInfo(string AppID, string PublicKey, string CallbackUrl, string TraceID = null)
        {
            #region 新增进入日志

            var apiName = "/User/V1/OAuth/CardInfo/";
            var context = TraceID == null ? string.Format("CallbackUrl=【{0}】;", CallbackUrl) : string.Format("CallbackUrl=【{0}】;TraceID=【{1}】", CallbackUrl, TraceID);
            //新增日志
            var traceID = await AddAPILog(apiName, context, AppID, PublicKey, TraceID);
            HttpContext.Request.Headers.Add(nameof(WebConfig.Mc_LogTraceID), traceID);

            #endregion

            //判断参数是否传入
            if (string.IsNullOrWhiteSpace(AppID) || string.IsNullOrWhiteSpace(PublicKey) || string.IsNullOrWhiteSpace(CallbackUrl))
            {
                #region 新增返回日志

                //新增日志
                await AddAPILog(apiName, "参数错误", AppID, PublicKey, traceID);

                #endregion
                return Redirect(WebConfig.Site_MP_OAuth + "error/index?msg=参数错误");
            }

            //检查接口权限
            var authResult = await authService.CheckAPIAuthority(AppID.Trim(), PublicKey.Trim(), "/User/OAuth/CardInfo/");
            if (authResult.Code != 1)
            {
                #region 新增返回日志

                //新增日志
                await AddAPILog(apiName, authResult.Message, AppID, PublicKey, traceID);

                #endregion
                return Redirect(WebConfig.Site_MP_OAuth + "error/index?msg=" + authResult.Message);
            }

            //判断用户是否已经登录
            if (string.IsNullOrEmpty(_Token_Lapp))
            {
                //未登录，跳转到轻应用进行登录
                return Redirect(GetLappLoginUrl_CardInfo_V1(authResult.Data.MallID, AppID, GetLappLoginCallbackUrl_CardInfo_V1(AppID, PublicKey, CallbackUrl, traceID)));
            }

            //用户是已经登录,判断是否是对应商场
            if (!string.IsNullOrEmpty(_Token_Lapp) && _MallID != authResult.Data.MallID)
            {
                //未登录，跳转到轻应用进行登录
                return Redirect(GetLappLoginUrl_CardInfo_V1(authResult.Data.MallID, AppID, GetLappLoginCallbackUrl_CardInfo_V1(AppID, PublicKey, CallbackUrl, traceID)));
            }

            var _temp = _Token_Lapp.Split(split, StringSplitOptions.RemoveEmptyEntries);

            var clientUser = RepositoryContainer.Resolve<UserAuthClient>();
            var res = clientUser.GetUIDByToken(_temp[0]);
            if (res.Data < 1)
            {
                //Token获取用户信息失败，跳转到轻应用进行登录
                return Redirect(GetLappLoginUrl_CardInfo_V1(authResult.Data.MallID, AppID, GetLappLoginCallbackUrl_CardInfo_V1(AppID, PublicKey, CallbackUrl, traceID)));
            }

            //判断当前登录的用户是否为会员
            var resMember = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberStateAsync(new ClientUser.Service.ContractModel.GetMemberStateRequest() { MallID = authResult.Data.MallID, Token = _temp[0] });
            if (resMember.Code != 1)
            {
                #region 新增返回日志

                //新增日志
                await AddAPILog(apiName, resMember.Message, AppID, PublicKey, traceID);

                #endregion
                return Redirect(WebConfig.Site_MP_OAuth + "error/index?msg=" + resMember.Message);
            }

            //判断用户是否已经开卡
            if (resMember.Data == ClientUser.Enum.SyncState.Fail || resMember.Data == ClientUser.Enum.SyncState.NotExis)
            {
                //不是会员，跳转到轻应用进行开卡
                return Redirect(GetLappLoginUrl_CardInfo_V1(authResult.Data.MallID, AppID, GetLappLoginCallbackUrl_CardInfo_V1(AppID, PublicKey, CallbackUrl, traceID)));
            }

            //调用用户中心接口获取【用户信息】
            var resUser = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest() { MallID = authResult.Data.MallID, UID = res.Data });
            if (resUser.Code != 1 || resUser.Data == null)
            {
                #region 新增返回日志

                //新增日志
                await AddAPILog(apiName, resUser.Message, AppID, PublicKey, traceID);

                #endregion
                return Redirect(WebConfig.Site_MP_OAuth + "error/index?msg=" + resUser.Message);
            }

            //查询用户是否存在
            var ou = await oauthService.GetOpenUser(resUser.Data.ID, authResult.Data.ProjectID, authResult.Data.DevID);
            if (ou == null)
            {
                ou = new OpenUser();
                ou.CreateTime = DateTime.Now;
                ou.ProjectID = authResult.Data.ProjectID;
                ou.OpenUserID = Mc.Util.GUDIHelper.GetBy16();
                ou.Type = UserType.SP_Lapp;
                ou.UserID = resUser.Data.ID;
                ou.DeveloperInfoID = authResult.Data.DevID;
                //新增用户
                ou = await oauthService.AddOpenUser(ou);
            }

            #region 创建Ticket

            var oatt = new OAuthTempTicket();
            oatt.CreateTime = DateTime.Now;
            oatt.ProjectID = authResult.Data.ProjectID;
            oatt.Ticket = Mc.Util.GUDIHelper.GetBy16();
            oatt.Type = UserType.SP_Lapp;
            oatt.UpdateTime = oatt.CreateTime;
            oatt.UserID = resUser.Data.ID;
            oatt.DeveloperInfoID = authResult.Data.DevID;
            //新增Ticket
            await oauthService.AddOAuthTempTicket(oatt);

            #endregion

            var url = string.Format("{0}{1}Ticket={2}&DataSource={3}", CallbackUrl, (CallbackUrl.IndexOf('?') > 0 ? "&" : "?"), HttpUtility.UrlEncode(Mc.Web.Util.EncryptHelper.DesEncrypt(oatt.Ticket, authResult.Data.PrivateKey)), (int)DataSource);

            #region 新增返回日志

            //新增日志
            await AddAPILog(apiName, url, AppID, PublicKey, traceID);

            #endregion

            return Redirect(url);

            //return View("V1/CardInfo");
        }

        #endregion
    }
}