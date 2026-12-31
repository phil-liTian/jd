using Mc.ClientUser.WebAPP.Filters;
using Mc.Mobile.WebSite.Util;
using Mc.Mobile.WebSite.Util.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.WebAPP.Controllers
{
    //[Mobile.WebSite.Util.Filters.GlobalConfig]
    [Mc.Mobile.WebSite.Util.Filters.Theme]
    [GetMPOpenID]
    [GetALiUserID]
    public class BaseController : BasicController
    {
        public bool IsWXCreatUser { get; set; }
        public string OpenID { get; set; }

        /// <summary>
        /// 跳转到注册地址
        /// </summary>
        /// <returns></returns>
        public ActionResult RedirectRegister(string businessSourceID = null, string businessSourceData = null)
        {
            var url = Url.RelativeAction(nameof(UserController.OBC), "User", new
            {
                _ops_id = businessSourceID,
                _ops_data = System.Web.HttpUtility.UrlEncode(businessSourceData),
                callbackUrl = System.Web.HttpUtility.UrlEncode(SiteCommon.GetAbsoluteUri(Request))
            }, Request);

            //return RedirectToAction(nameof(UserController.OBC), "User", new
            //{
            //    callbackUrl = HttpUtility.UrlEncode(SiteCommon.GetAbsoluteUri(Request))
            //});
            return Redirect(url);
        }
        
    }
}