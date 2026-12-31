using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.LH;
using Mc.Custom.ClientApp.WebSite.Filters;
using Mc.Mobile.WebSite.Util;
using Mc.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class LHController : BaseController
    {
        // GET: LHPointExChange
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult GiftCouponList()
        {
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult TestView()
        {
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult TestCenter()
        {
            return View();
        }


        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> ChinaEBI()
        {
            //if (await GetUID() == 0)
            //{
            //    return RedirectLogin();
            //}
            return View();
        }

        #region 个人中心
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> PersonalCenter()
        {
            //if ((await GetUID()) == 0)
            //{
            //    return RedirectLogin();
            //}
            ViewBag.MallID = MallID;
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> PersonalCenterV2()
        {
            ViewBag.MallID = MallID;
            return View();
        }
        #endregion

        #region 绑定车牌
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> BindingPlates()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            ViewBag.MallID = MallID;
            return View();
        }
        #endregion


        [UserOpenID]
        public ActionResult UserInfo(string url)
        {
            var openid = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            if (!string.IsNullOrEmpty(openid))
            {
                // 查询微信用户信息
                var userRes = OPService.Client.APIClient.GetInstance.GetBaseUserInfo(new OPService.ContractModel.BaseUserInfoRequest
                {
                    MallID = MallID,
                    OpenID = openid,
                });
                if (userRes.Code == OPService.Code.CodeEnum.Success)
                {
                    var param = string.Format("openid={0}&nickname={1}&sex={2}&headimgurl={3}",
                        userRes.Data.OpenID, userRes.Data.NickName, userRes.Data.Sex, userRes.Data.HeadImgUrl);
                    return Redirect(url + (url.Contains("?") ? "&" : "?") + param);
                }
            }
            return Redirect(url);
        }
    }
}