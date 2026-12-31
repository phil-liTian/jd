using System.Web;
using Mc.ClientUser.Auth.CacheClient;
using Mc.ClientUser.WebAPP.Controllers;
using Mc.ClientUser.WebAPP.Lib;
using Mc.ClientUser.WebAPP.Util;
using Mc.Mall.Code;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OpenServiceCode = Mc.OPService.Code;
using UserServiceModel = Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.WebAPP.Filters
{
    /// <summary>
    /// 验证用户是否是阿里会员
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckHadCardForALiAttribute : ActionFilterAttribute
    {
        private static char[] split = new[] { ',' };
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        private string BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        private string BusinessSourceData { get; set; }

        /// <summary>
        /// 验证用户是否是会员（手机认证状态查询），已验证走正常流程，未验证走注册流程
        /// </summary>
        public CheckHadCardForALiAttribute(string businessSourceID = null, string businessSourceData = null)
        {
            Order = 45;
            this.BusinessSourceID = businessSourceID;
            this.BusinessSourceData = businessSourceData;
        }

        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var skipLogin = request.GetValue("__sl");
            if (!request.IsFromAli())//是否是阿里
            {
                return;
            }
            var business = filterContext.HttpContext.RequestServices.GetRequiredService<Business>();
            var comBus = filterContext.HttpContext.RequestServices.GetRequiredService<CommonBusiness>();
            var userAuthClient = filterContext.HttpContext.RequestServices.GetRequiredService<UserAuthClient>();
            //判断是否开启了“口碑会员卡”，并且配置了商圈APPID
            var mallID = HttpContextData.MallID;
            var mallConfig = comBus.GetMallConfig(mallID);
            var isFromAli = false;
            if (mallConfig.Code == CodeEnum.Success.GetValue() && mallConfig.Data?.CRMSNSTypeList != null)
            {
                isFromAli = mallConfig.Data.CRMSNSTypeList.Contains(Mall.Enum.SNSType.AliPay);
            }
            if (!isFromAli)
            {
                return;
            }

            var curDomain = SiteCommon.GetCurrentDomain(request);
            var controller = filterContext.Controller as BaseController;
            var token = SiteCommon.GetCookie(SiteCommon.Cookie_TokenName);
            long? projectType = null;
            if (!string.IsNullOrEmpty(token))
            {
                token = HttpUtility.UrlDecode(token);
                var _temp = token.Split(split, StringSplitOptions.RemoveEmptyEntries);
                token = _temp[0];
                //HttpContextData.SetUserToken(actionContext.Request, _temp[0]);
                if (_temp.Length > 1)
                {
                    projectType = Convert.ToInt64(_temp[1]);
                }
            }

            var res = userAuthClient.GetUIDByToken(token, projectType);
            string mobile = business.GetUserInfoCookie("mobile");
            string userName = "";
            string sex = "0";
            string birthday = "";

            long UID = res.Data;
            if (UID > 0)
            {
                string oid = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
                string access_token = SiteCommon.GetCookie(SiteCommon.Cookie_ALi_Access_Token);
                if (string.IsNullOrWhiteSpace(access_token))
                {
                    if (!string.IsNullOrWhiteSpace(request.GetValue("scope")))
                    {
                        SiteCommon.SetCookie("_text_auth_code", request.GetValue("auth_code"), BasicWebConfig.CookieCommonDomain);
                        var mpToken = CommonBusiness.GetUserTokenAndInfo(mallID, request.GetValue("auth_code"), OPService.Enum.PlatForm.Ali);
                        if (mpToken == null || (mpToken.Code != (int)OpenServiceCode.CodeEnum.Success || mpToken.Data == null))
                        {
                            filterContext.Result = new RedirectResult(curDomain + HttpContextData.MallID + "/AcceptToken/");
                            return;
                        }
                        oid = mpToken.Data.OpenID;
                        access_token = mpToken.Data.Access_Token;
                        mobile = mpToken.Data.Mobile;
                        //SiteCommon.SetCookie(SiteCommon.Cookie_UserInfo, mobile);
                        business.SetUserInfoCookie("mobile=" + mobile);
                        userName = mpToken.Data.UserName;
                        business.SetUserInfoCookie("username=" + userName);
                        sex = mpToken.Data.Sex;
                        business.SetUserInfoCookie("sex=" + sex);
                        birthday = mpToken.Data.PersonBirthday;
                        business.SetUserInfoCookie("birthday=" + birthday);

                        //根据oid获取用户信息，并将用户 oid 和 access_token保存到cookie中
                        SiteCommon.SetCookie(SiteCommon.Cookie_WxAuthID, oid);
                        if (!string.IsNullOrWhiteSpace(access_token) && !string.IsNullOrWhiteSpace(mpToken.Data.Expires_In))
                        {
                            SiteCommon.SetCookie(SiteCommon.Cookie_ALi_Access_Token, access_token, BasicWebConfig.CookieCommonDomain, Convert.ToInt32(mpToken.Data.Expires_In));
                        }
                    }
                    else
                    {
                        //此处回调地址必须与阿里平台内OAuth2.0网页授权的地址相同，否则会失败
                        var url = string.Format(CurrentSiteCommon.ALiGetCodeUserIDUrl(), HttpUtility.UrlEncode(SiteCommon.GetAbsoluteUri(request)));
                        filterContext.Result = new RedirectResult(url);
                        return;
                    }
                }

                //判断是否开卡 
                UserServiceModel.GetMallCardStatusRequest req = new Mc.ClientUser.Service.ContractModel.GetMallCardStatusRequest()
                {
                    MallID = mallID,
                    OauthID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID),
                    SNSType = Mall.Enum.SNSType.AliPay,
                    UserID = UID
                };

                UserServiceModel.GetMallCardStatusResponseV2 authRes = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardStatusV2(req);

                if (authRes.Code == CodeEnum.Success.GetValue())
                {
                    if (authRes.Data.IsMember)//是猫酷会员
                    {
                        if (!authRes.Data.OnceExistISVMember)//（！）是否不是第一次开阿里会员卡
                        {
                            //如果是猫酷会员，则开支付宝会员
                            CommonBusiness.GetInstance.MallCardNotify(HttpContextData.MallID, authToken: SiteCommon.GetCookie(SiteCommon.Cookie_ALi_Access_Token),openID: oid, act: 1,snsType:Mall.Enum.SNSType.AliPay);
                        }
                    }
                    else
                    {
                        filterContext.Result = controller.RedirectRegister(businessSourceID: this.BusinessSourceID, businessSourceData: this.BusinessSourceData);
                    }
                }
                else
                {
                    filterContext.Result = controller.RedirectRegister(businessSourceID: this.BusinessSourceID, businessSourceData: this.BusinessSourceData);
                }
            }
            else
            {
                SiteCommon.ClearCookieAll();
                filterContext.Result = controller.RedirectLogin(skipLogin: skipLogin, businessSourceID: this.BusinessSourceID, businessSourceData: this.BusinessSourceData);
            }

            base.OnActionExecuting(filterContext);
        }
    }
}