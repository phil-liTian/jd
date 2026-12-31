using System.Web;
using Mc.ClientUser.WebAPP.Filters;
using Mc.ClientUser.WebAPP.Lib;
using Mc.ClientUser.WebAPP.Util;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using OpenServiceCode = Mc.OPService.Code;

namespace Mc.ClientUser.WebAPP.Controllers
{
    /// <summary>
    /// 获取第三方信息
    /// </summary>
    [NotGetALiUserID]
    public class ThirdInfoController : BaseController
    {
        public string errorUrl = BasicWebConfig.SiteDomain_Home + string.Format("error.html?msg=" + HttpUtility.UrlEncode("请检查参数是否正确"));
        /// <summary>
        /// 获取阿里的User_ID
        /// </summary>
        /// <returns>redirectUrl?ali_userid=2008123456789</returns>
        public ActionResult GetUserIDForAli(string redirectUrl)
        {
            //自动创建用户
            if (!string.IsNullOrWhiteSpace(Request.GetValue("scope")))
            {
                if (!Request.IsFromAli())//是否是阿里
                {
                    return Redirect(errorUrl);
                }
                //获取access_token 和 UserInfo
                var mpToken = CommonBusiness.GetUserTokenAndInfo(MallID, Request.GetValue("auth_code"), OPService.Enum.PlatForm.Ali);
                if (mpToken == null || (mpToken.Code != (int)OpenServiceCode.CodeEnum.Success || mpToken.Data == null))
                {
                    var cbMsg = "请联系商场工作人员";
                    if (mpToken.Code == (int)Mc.OPService.Code.CodeEnum.NoAuth_Mall)
                    {
                        cbMsg = mpToken.Message;
                    }
                    return Redirect(BasicWebConfig.SiteDomain_Home + HttpContextData.MallID + "/Error?msg=" + cbMsg);
                }
                if (redirectUrl.IndexOf("?") > 0)
                {
                    redirectUrl += "&ali_userid=" + mpToken.Data.OpenID;
                }
                else
                {
                    redirectUrl += "?ali_userid=" + mpToken.Data.OpenID;
                }
                return Redirect(redirectUrl);
            }
            else
            {
                //此处回调地址必须与阿里平台内OAuth2.0网页授权的地址相同，否则会失败
                var url = string.Format(CurrentSiteCommon.GetCodeByAuthBaseForALiUrl(), HttpUtility.UrlEncode(SiteCommon.GetAbsoluteUri(Request)));
                return Redirect(url);
            }
        }

        #region 根据url中的参数code 获取Ali Access_token
        /// <summary>
        /// 获取Ali Access_token
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public ActionResult AcceptAliInfoForCode(string code, string redirectUrl)
        {
            if (!Request.IsFromAli())//是否是阿里
            {
                return Redirect(errorUrl);
            }
            //获取access_token 和 UserInfo
            var mpToken = CommonBusiness.GetUserTokenAndInfo(MallID, code, OPService.Enum.PlatForm.Ali);
            if (mpToken == null || (mpToken.Code != (int)OpenServiceCode.CodeEnum.Success || mpToken.Data == null))
            {
                var cbMsg = "请联系商场工作人员";
                if (mpToken.Code == (int)Mc.OPService.Code.CodeEnum.NoAuth_Mall)
                {
                    cbMsg = mpToken.Message;
                }
                return Redirect(BasicWebConfig.SiteDomain_Home + HttpContextData.MallID + "/Error?msg=" + cbMsg);
            }
            SiteCommon.SetCookie(SiteCommon.Cookie_ALi_Access_Token, mpToken.Data.Access_Token, BasicWebConfig.CookieCommonDomain, Convert.ToInt32(mpToken.Data.Expires_In) - 10);
            return Redirect(!string.IsNullOrWhiteSpace(redirectUrl) ? redirectUrl : errorUrl);
        }
        #endregion
    }
}