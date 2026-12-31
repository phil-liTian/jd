using Mc.Custom.ClientApp.WebSite.Filters;
using Mc.Mobile.WebSite.Util;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// CustomRegister
    /// </summary>
    public class CustomRegisterController : BaseController
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ActionResult Index(string redirectUrl)
        {
            var userRes = OPService.Client.APIClient.GetInstance.GetAppID(new OPService.ContractModel.MPConfigRequest() { MallID = MallID });
            if (userRes.Code == OPService.Code.CodeEnum.Success)
            {
                var SCOPE = "snsapi_userinfo";
                var url = $"https://open.weixin.qq.com/connect/oauth2/authorize?appid={userRes.Data}&redirect_uri={HttpUtility.UrlEncode(redirectUrl)}&response_type=code&scope={SCOPE}&state=wfjStste&component_appid=wxa31ead93994d2e1c#wechat_redirect";
                return Redirect(url);
            }
            return Redirect(redirectUrl);
        }

        /// <summary>
        /// 注册
        /// </summary>
        /// <returns></returns>
        [UserOpenID]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Register(string redirectUrl)
        {
            if (!string.IsNullOrWhiteSpace(redirectUrl))
            {
                ViewBag.RedirectUrl = redirectUrl;
            }
            return View();
        }

        /// <summary>
        /// 验证手机号是否存在
        /// </summary>
        /// <returns></returns>
        [UserOpenID]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult CheckMobile()
        {
            return View();
        }

        /// <summary>
        /// 开卡 或者 绑卡
        /// </summary>
        /// <returns></returns>
        [UserOpenID]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult OpenOrBindCard(string callbackUrl)
        {
            if (!string.IsNullOrWhiteSpace(callbackUrl))
            {
                ViewBag.CallbackUrl = callbackUrl;
            }
            return View();
        }
        /// <summary>
        /// 设置密码
        /// </summary>
        /// <returns></returns>
        [UserOpenID]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Pwd()
        {
            return View();
        }

        /// <summary>
        /// 注册成功
        /// </summary>
        /// <returns></returns>
        [UserOpenID]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult RegisterSuccess(string redirectUrl)
        {
            if (!string.IsNullOrWhiteSpace(redirectUrl))
            {
                ViewBag.CallbackUrl = redirectUrl;
            }
            return View();
        }
        /// <summary>
        /// 选卡
        /// </summary>
        /// <returns></returns>
        [UserOpenID]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult ChooseCard()
        {
            return View();
        }
        /// <summary>
        /// 用户协议
        /// </summary>
        /// <returns></returns>
        [UserOpenID]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Agreement()
        {
            return View();
        }

        [UserOpenID]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Test()
        {
            ViewBag.openid = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            return View();
        }
    }
}