using Mc.ClientUser.WebAPP.Lib;
using Mc.Mall.Code;
using Mc.Mobile.WebSite.Util;
using Mc.OPService.Enum;

namespace Mc.ClientUser.WebAPP.Util
{
    public class CurrentSiteCommon
    {
        private static string wxAppID = string.Empty;
        #region Openid
        /// <summary>
        /// MPappid
        /// </summary>
        /// <returns></returns>
        private static string GetWeiXinAppID()
        {
            API.ContractModel.ResponseModel<string> result = CommonBusiness.GetMPAppID(HttpContextData.MallID);
            if (result.Code != (int)CodeEnum.Success)
            {
                return null;
            }
            return result.Data;
            //return "wx4c4424ecd5bc6a07";
        }

        #region 是否授权给艾逛第三方平台
        /// <summary>
        /// 是否授权给艾逛第三方平台
        /// </summary>
        public static bool IsAuthorized
        {
            get
            {
                //var req = new IsAuthorizedRequest() { MallID = GetMallID(), appID = GetMPAppID() };
                var resx = CommonBusiness.IsAuthorized(HttpContextData.MallID, wxAppID);
                if (resx != null && resx.Code == (int)CodeEnum.Success && resx.Data.ToString().ToLower() == "true")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        #endregion

        /// <summary>
        /// 微信获取用户Openid
        /// </summary>
        public static string WeiXinGetCodeOpenIDUrl()
        {
            wxAppID = GetWeiXinAppID();//获取微信AppID
            string url = null;
            if (IsAuthorized)
            {
                url = "https://open.weixin.qq.com/connect/oauth2/authorize"
                    + "?appid=" + wxAppID
                    + "&redirect_uri={0}"
                    + "&response_type=code"
                    + "&scope=snsapi_base"
                    + "&state=0"
                    + "&component_appid=" + WebConfig.OpenAppId + "#wechat_redirect";
            }
            else
            {
                url = "https://open.weixin.qq.com/connect/oauth2/authorize"
                                                 + "?appid=" + wxAppID
                                                 + "&redirect_uri={0}"
                                                 + "&response_type=code"
                                                 + "&scope=snsapi_base&state=0#wechat_redirect";
            }
            return url;
        }

        #endregion

        /// <summary>
        /// appid
        /// </summary>
        /// <returns></returns>
        private static string GetAppID()
        {
            API.ContractModel.ResponseModel<string> result = CommonBusiness.GetAppID(HttpContextData.MallID, PlatForm.Ali);
            if (result.Code != (int)CodeEnum.Success)
            {
                return null;
            }
            //Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("flResult", result);
            return result.Data;
            //return "wx4c4424ecd5bc6a07";
        }

        #region 阿里
        /// <summary>
        /// 阿里获取用户user_id
        /// </summary>
        /// <returns></returns>
        public static string ALiGetCodeUserIDUrl()
        {
            string aliAppID = GetAppID();//商圈appid:2016062901564273 //猫酷isv：2017070407644615   //2017042606986777
            string isv_appid = WebConfig.Ali_ISV_Appid;
            if (BasicWebConfig.EnvironmentType == "0")
            {
                isv_appid = WebConfig.Ali_ISV_Appid_t;
            }
            string url = "https://openauth.alipay.com/oauth2/publicAppAuthorize.htm?app_id=" + aliAppID + "&isv_app_id=" + isv_appid + "&scope=auth_user,auth_ecard,auth_kbmall_trade&redirect_uri={0}";
            Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("ALiGetCodeUserIDUrl", url);
            return url;
        }

        /// <summary>
        /// 根据auth_base 获取阿里Code
        /// </summary>
        /// <returns></returns>
        public static string GetCodeByAuthBaseForALiUrl()
        {
            string aliAppID = GetAppID();
            if (string.IsNullOrWhiteSpace(aliAppID))
            {
                aliAppID = "2016062901564273";
            }
            string url = "https://openauth.alipay.com/oauth2/publicAppAuthorize.htm?app_id=" + aliAppID + "&scope=auth_base&redirect_uri={0}";
            return url;
        }
        #endregion

        #region 获取IP地址
        /// <summary>
        /// 获取IP地址
        /// </summary>
        /// <returns></returns>
        public static string GetIP()
        {
            try
            {
                string ip = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                if (string.IsNullOrEmpty(ip) || ip == "unknown") { ip = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"]; }
                if (string.IsNullOrEmpty(ip) || ip == "unknown") { ip = System.Web.HttpContext.Current.Request.UserHostAddress; }
                if (ip.Contains(",")) { ip = ip.Split(',')[0]; }

                return ip;
            }
            catch (Exception ex)
            {
                return "";
            }
        }
        #endregion

    }
}
