using System.Web;
using Mc.ClientUser.WebAPP.Filters;
using Mc.ClientUser.WebAPP.Util;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.WebAPP.Controllers
{
    public class TestController : BaseController
    {
        // GET: Test
        [NotGetALiUserID]
        public ActionResult Index()
        {

            //var ip1 = HttpContext.Request.Headers["REMOTE_ADDR"].ToString();
            //var ip2 = HttpContext.Request;
            //var ip3 = HttpContext.Request.Headers["HTTP_X_FORWARDED_FOR"];

            //return Redirect("http://user1.m-t.mallcoo.cn/10001/ali/MemberUser?redirectUrl=http://www.baidu.com?a=1&b=2");
            return Redirect("http://user1.m-t.mallcoo.cn/10001/ali/MemberUser?redirectUrl=" + HttpUtility.UrlEncode("http://www.baidu.com?a=1&b=2"));
            //微信自动创建用户
            if (!string.IsNullOrWhiteSpace(Request.GetValue("scope")))
            {
                SiteCommon.SetCookie("_text_auth_code", Request.GetValue("auth_code"), BasicWebConfig.CookieCommonDomain);
            }
            else
            {
                //此处回调地址必须与阿里平台内OAuth2.0网页授权的地址相同，否则会失败
                var url = string.Format(CurrentSiteCommon.ALiGetCodeUserIDUrl(), HttpUtility.UrlEncode(SiteCommon.GetCurrentDomain(Request) + MallID + "/test/index"));
                return Redirect(url);
            }

            return View();
        }

        public ActionResult Index2()
        {
            // ReSharper disable once Mvc.ViewNotResolved
            return View();
        }

        public ActionResult GetMallCard()
        {
            //var user = CommonBusiness.GetInstance.GetMallCardForMember(MallID);
            return View();
        }

        public ActionResult UrlJM(string callbackUrl)
        {
            return Redirect(callbackUrl);
        }

        [Filters.GetMPOpenID(false)]
        //[OnlyGetMPOpenID]
        public ActionResult Center1()
        {
            API.ContractModel.UserCenterSettingGetResponse result = new API.ContractModel.UserCenterSettingGetResponse();// Get();
            if (result.Code == 1 && result.Data != null)
            {
                ViewBag.UserCenter = result.Data;

                ////判断用户是否存在
                //string token = SiteCommon.GetCookie(SiteCommon.Cookie_TokenName);
                //if (string.IsNullOrWhiteSpace(token))
                //{
                //    var user = CommonBusiness.LoginWX(MallID, OpenID);

                //    if (user.Code == 1 && user.Data != null)
                //    {
                //        var t = user.Data.Token + "," + user.Data.ProjectType;
                //        HttpContextData.Token = t;
                //        //存usertoken
                //        SiteCommon.SetCookie(SiteCommon.Cookie_TokenName, t, BasicWebConfig.CookieCommonDomain);
                //        SiteCommon.SetCookie(SiteCommon.Cookie_UserInfo, "mobile=" + user.Data.Mobile, BasicWebConfig.CookieCommonDomain);
                //        SiteCommon.SetCookie(SiteCommon.Cookie_UID, user.Data.UID.ToString(), BasicWebConfig.CookieCommonDomain);
                //    }
                //}
            }

            // ReSharper disable once Mvc.ViewNotResolved
            return View();
        }

        public ActionResult CheckIn()
        {
            return View();
        }

        public ActionResult Center()
        {
            return View();
        }

        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}