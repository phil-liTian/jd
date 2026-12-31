using Mc.Mall.Code;
using Mc.Mobile.WebSite.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Mall.ClientApp.WebSite.Util
{
    public class CurrentSiteCommon
    {
        static HttpClient _client = new HttpClient();

        #region Openid
        /// <summary>
        /// 获取微信公众账号的基本配置信息
        /// </summary>
        /// <param name="ptr">支付对象</param>
        /// <param name="shopID">商户ID</param>
        /// <returns>微信公众平台账号配置</returns>
        private static Service.ContractModel.MpPayConfigModel GetWeiXinAppID(Enum.PayTarget ptr,long shopID)
        {
            //LogInfo("开始调用GetMpPayConfig获取APPID了");
            Enum.PayConfigType pct = Enum.PayConfigType.Mall;
            if (shopID > 0) {
                pct = Enum.PayConfigType.Shop;
            }
            var mpConfigResponse = Util.APIClient.GetInstance.GetMpPayConfig(HttpContextData.MallID, ptr,pct,shopID);
            if (mpConfigResponse.Code != (int)CodeEnum.Success || mpConfigResponse.Data == null)
            {
                //LogInfo("没有获取到AppID");
            }
            //LogInfo(string.Format("获取到AppID和AppScrect了，AppID：{0}，AppScrect：{1}", mpConfigResponse.Data.AppID, mpConfigResponse.Data.AppSecret));
            return mpConfigResponse.Data;
        }

        #region 是否授权给艾逛第三方平台
        /// <summary>
        /// 是否授权给艾逛第三方平台
        /// </summary>
        public static bool IsAuthorized(string wxAppID)
        {
            //LogInfo("开始调用Mc.OPService.Client.APIClient.GetInstance.IsAuthorized去获取是否授权给艾逛第三方平台了");
            var request = new OPService.ContractModel.IsAuthorizedRequest()
            {
                appID = wxAppID,
                MallID = HttpContextData.MallID
            };
            var resx = Mc.OPService.Client.APIClient.GetInstance.IsAuthorized(request);
            if (resx.Code == OPService.Code.CodeEnum.Success && resx.Data)
            {
                //LogInfo("获取完成，已授权");
                return true;
            }
            else
            {
                //LogInfo("获取完成，未授权");
                return false;
            }
        }
        #endregion

        /// <summary>
        /// 微信获取用户Code
        /// </summary>
        /// <param name="ptr">支付对象</param>
        /// <param name="shopID">商户ID</param>
        /// <returns>跳转的完整地址</returns>
        public static string WeiXinGetCodeOpenIDUrl(Enum.PayTarget ptr,long shopID)
        {
            var mpConfig = GetWeiXinAppID(ptr,shopID);//获取微信支付配置
            string url = string.Empty;
            if (IsAuthorized(mpConfig.AppID))
            {
                url = "https://open.weixin.qq.com/connect/oauth2/authorize"
                    + "?appid=" + mpConfig.AppID
                    + "&redirect_uri={0}"
                    + "&response_type=code"
                    + "&scope=snsapi_base"
                    + "&state=0"
                    + "&component_appid=" + WebConfig.OpenAppId + "#wechat_redirect";
            }
            else
            {
                url = "https://open.weixin.qq.com/connect/oauth2/authorize"
                                                 + "?appid=" + mpConfig.AppID
                                                 + "&redirect_uri={0}"
                                                 + "&response_type=code"
                                                 + "&scope=snsapi_base&state=0#wechat_redirect";
            }
            return url;
        }

        /// <summary>
        /// 根据AppID、AppScrect和Code获取该用户的OpenID
        /// </summary>
        /// <param name="code"></param>
        /// <param name="shopID">商户ID</param>
        /// <param name="ptr">支付对象</param>
        /// <returns>openID</returns>
        public static string WXGetOpenID(string code, Enum.PayTarget ptr,long shopID)
        {
            var openId = string.Empty;
            try
            {
                var mpConfig = GetWeiXinAppID(ptr,shopID);//获取微信支付配置
                //LogInfo("开始根据AppID、AppScrect和Code获取该用户的OpenID");
                var request = new OPService.ContractModel.UserTokenByAppIDRequest()
                {
                    AppID = mpConfig.AppID,
                    AppSecrect = mpConfig.AppSecret,
                    Code = code
                };
                var wxUserToken = Mc.OPService.Client.APIClient.GetInstance.GetUserTokenByAppID(request);
                if (wxUserToken.Code == OPService.Code.CodeEnum.Success && wxUserToken.Data != null)
                {
                    openId = wxUserToken.Data.openid;
                }
            }
            catch
            {

            }
            //LogInfo(string.Format("获取OpenID完成，获取到的结果是：{0}", openId));
            return openId;
        }

        #endregion

        //private static void LogInfo(string msg)
        //{
        //    var fileName = string.Format("WxPay_{0}.txt", DateTime.Now.ToString("yyyyMMdd"));
        //    var path = System.AppDomain.CurrentDomain.BaseDirectory + fileName;
        //    msg = string.Format("DateTime：{0}，MallID：{1}，提示信息是：{2} \r\n", DateTime.Now, HttpContextData.MallID, msg);
        //    System.IO.File.AppendAllText(path, msg, System.Text.Encoding.UTF8);
        //}
    }
}