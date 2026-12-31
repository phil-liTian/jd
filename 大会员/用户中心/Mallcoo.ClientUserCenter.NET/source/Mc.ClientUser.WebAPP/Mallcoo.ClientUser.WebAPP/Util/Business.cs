using System.Collections;
using Mc.ClientUser.Auth.CacheClient;
using Mc.Mobile.WebSite.Util;

namespace Mc.ClientUser.WebAPP.Util
{
    /// <summary>
    /// 通用方法
    /// </summary>
    public class Business
    {
        private static char[] split = new[] { ',' };
        private readonly UserAuthClient userAuthClient;

        public Business(UserAuthClient userAuthClient)
        {
            this.userAuthClient = userAuthClient;
        }

        #region 根据token获取UID
        /// <summary>
        /// 根据token获取UID
        /// </summary>
        /// <returns></returns>
        public long GetUIDByToken()
        {
            var token = SiteCommon.GetCookie(SiteCommon.Cookie_TokenName);
            long? projectType = null;
            if (!string.IsNullOrEmpty(token))
            {
                token = System.Web.HttpUtility.UrlDecode(token);
                var _temp = token.Split(split, StringSplitOptions.RemoveEmptyEntries);
                token = _temp[0];
                //HttpContextData.SetUserToken(actionContext.Request, _temp[0]);
                if (_temp.Length > 1)
                {
                    projectType = Convert.ToInt64(_temp[1]);
                }
            }

            var res = userAuthClient.GetUIDByToken(token, projectType);
            return res.Data;
        }
        #endregion

        #region UserInfoCookie
        /// <summary>
        /// 根据参数取到Cookie中UserInfo中所对应的值
        /// </summary>
        /// <param name="parm"></param>
        /// <returns></returns>
        public string GetUserInfoCookie(string parm)
        {
            string result = null;
            ArrayList userInfo = new ArrayList();
            if (SiteCommon.GetCookie(SiteCommon.Cookie_UserInfo) != null)
            {
                var strUIs = SiteCommon.GetCookie(SiteCommon.Cookie_UserInfo).Split('&');
                for (int i = 0; i < strUIs.Length; i++)
                {
                    if (!string.IsNullOrWhiteSpace(strUIs[i]))
                    {
                        var keys = strUIs[i].Split('=');
                        if (keys[0] == parm)
                        {
                            result = keys[1];
                        }
                        userInfo.Add(strUIs[i]);
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// 设置Cookie中的UserInfo
        /// </summary>
        /// <param name="parms">如果是多个值，用&符号隔开 mobile=18900000000&username=lily</param>
        /// <returns></returns>
        public void SetUserInfoCookie(string parms)
        {
            if (!string.IsNullOrWhiteSpace(parms))
            {
                string userInfo = null;
                //如果cookie中有值，对比参数值，并将参数值覆盖原值
                if (SiteCommon.GetCookie(SiteCommon.Cookie_UserInfo) != null)
                {
                    var arrUIs = SiteCommon.GetCookie(SiteCommon.Cookie_UserInfo).Split('&');
                    ArrayList arrListUI = new ArrayList();
                    var arrParms = (SiteCommon.GetCookie(SiteCommon.Cookie_UserInfo) + "&" + parms).Split('&');
                    for (int j = 0; j < arrParms.Length; j++)
                    {
                        if (!string.IsNullOrWhiteSpace(arrParms[j]))
                        {
                            arrListUI.Add(arrParms[j]);
                        }
                    }
                    for (int i = 0; i < arrUIs.Length; i++)
                    {
                        if (!string.IsNullOrWhiteSpace(arrUIs[i]))
                        {
                            var uiKey = arrUIs[i].Split('=');

                            for (int j = 0; j < arrListUI.Count; j++)
                            {
                                if (uiKey[0] == arrListUI[j].ToString().Split('=')[0])
                                {
                                    //userInfo += arrUIs[i] + '&';
                                    arrListUI.Remove(j);
                                    continue;
                                }
                            }
                        }
                    }
                    if (arrListUI != null && arrListUI.Count > 0)
                    {
                        for (int m = 0; m < arrListUI.Count; m++)
                        {
                            userInfo += arrListUI[m].ToString() + '&';
                        }
                    }
                    SiteCommon.SetCookie(SiteCommon.Cookie_UserInfo, userInfo);
                }
                else
                {
                    //如果cookie中没值，则将参数赋值给此cookie
                    SiteCommon.SetCookie(SiteCommon.Cookie_UserInfo, parms);
                }
            }
        }
        #endregion

        #region 

        #endregion

        #region MyRegion
        //public string get()
        //{
        //    //自动创建用户
        //    if (!string.IsNullOrWhiteSpace(request["scope"]))
        //    {
        //        SiteCommon.SetCookie("_text_auth_code", request["auth_code"], BasicWebConfig.CookieCommonDomain);
        //        //获取access_token 和 UserInfo
        //        var mpToken = CommonBusiness.GetUserTokenAndInfo(mallID, request["auth_code"], OPService.Enum.PlatForm.Ali);
        //        if (mpToken == null || (mpToken.Code != (int)OpenServiceCode.CodeEnum.Success || mpToken.Data == null))
        //        {
        //            filterContext.Result = new RedirectResult(curDomain + HttpContextData.MallID + "/login?redirectUrl=" + HttpUtility.UrlEncode(SiteCommon.GetAbsoluteUri(request)));
        //        }
        //        oid = mpToken.Data.OpenID;
        //        access_token = mpToken.Data.Access_Token;
        //        mobile = mpToken.Data.Mobile;
        //        SiteCommon.SetCookie(SiteCommon.Cookie_UserInfo, mobile);

        //        //根据oid获取用户信息，并将用户 oid 和 access_token保存到cookie中
        //        SiteCommon.SetCookie(SiteCommon.Cookie_WxAuthID, oid);
        //        if (!string.IsNullOrWhiteSpace(access_token) && !string.IsNullOrWhiteSpace(mpToken.Data.Expires_In))
        //        {
        //            SiteCommon.SetCookie(SiteCommon.Cookie_ALi_Access_Token, access_token, BasicWebConfig.CookieCommonDomain, Convert.ToInt32(mpToken.Data.Expires_In) - 10);
        //        }
        //    }
        //    else
        //    {
        //        //此处回调地址必须与阿里平台内OAuth2.0网页授权的地址相同，否则会失败
        //        var url = string.Format(CurrentSiteCommon.ALiGetCodeUserIDUrl(), HttpUtility.UrlEncode(SiteCommon.GetAbsoluteUri(request)));
        //        filterContext.Result = new RedirectResult(url);
        //    }
        //}
        #endregion

        #region MyRegion
        //public string GetAuthToken(long mallID, string redirectUrl)
        //{
        //    var request = HttpContext.Current.Request;
        //    if (!string.IsNullOrWhiteSpace(request["scope"]))
        //    {
        //        var mpToken = CommonBusiness.GetUserTokenAndInfo(mallID, request["auth_code"], OPService.Enum.PlatForm.Ali);
        //        if (mpToken == null || (mpToken.Code != (int)OpenServiceCode.CodeEnum.Success || mpToken.Data == null))
        //        {

        //            filterContext.Result = new RedirectResult(curDomain + HttpContextData.MallID + "/AcceptToken/");
        //            return;
        //        }
        //        oid = mpToken.Data.OpenID;
        //        access_token = mpToken.Data.Access_Token;
        //        mobile = mpToken.Data.Mobile;
        //        //SiteCommon.SetCookie(SiteCommon.Cookie_UserInfo, mobile);
        //        business.SetUserInfoCookie("mobile=" + mobile);

        //        //根据oid获取用户信息，并将用户 oid 和 access_token保存到cookie中
        //        SiteCommon.SetCookie(SiteCommon.Cookie_WxAuthID, oid);
        //        if (!string.IsNullOrWhiteSpace(access_token) && !string.IsNullOrWhiteSpace(mpToken.Data.Expires_In))
        //        {
        //            SiteCommon.SetCookie(SiteCommon.Cookie_ALi_Access_Token, access_token, BasicWebConfig.CookieCommonDomain, Convert.ToInt32(mpToken.Data.Expires_In));
        //        }
        //    }
        //    else
        //    {
        //        //此处回调地址必须与阿里平台内OAuth2.0网页授权的地址相同，否则会失败
        //        var url = string.Format(CurrentSiteCommon.ALiGetCodeUserIDUrl(), HttpUtility.UrlEncode(SiteCommon.GetAbsoluteUri(request)));
        //        filterContext.Result = new RedirectResult(url);
        //        return;
        //    }
        //    return null;
        //}
        #endregion
    }
}