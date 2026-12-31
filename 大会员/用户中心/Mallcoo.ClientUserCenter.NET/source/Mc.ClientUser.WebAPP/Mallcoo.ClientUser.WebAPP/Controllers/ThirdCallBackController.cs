using System.Text.RegularExpressions;
using Mc.Mobile.WebSite.Util.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.WebAPP.Controllers
{
    [Mobile.WebSite.Util.Filters.GlobalConfig]
    /// <summary>
    /// 第三方回调
    /// </summary>
    public class ThirdCallBackController : BasicController
    {
        #region 登陆注册第三方回调提示页
        public ActionResult ThirdCallBackTips(string callbackUrl)
        {
            if (string.IsNullOrWhiteSpace(callbackUrl))
            {
                return RedirectToAction("Center", "User");
            }
            bool isMatched = Regex.IsMatch(callbackUrl, "^[a-zA-Z]{0,10}[:]?(//)?[a-zA-Z0-9-_.]*?(mallcoo.cn|alipay.com|weixin.qq.com)", RegexOptions.IgnoreCase)
                || Regex.IsMatch(callbackUrl, "^alipays://", RegexOptions.IgnoreCase);
            if (isMatched)
            {
                return Redirect(callbackUrl);
            }
            ViewBag.CallbackUrl = callbackUrl;

            return View();
        }
        #endregion
    }
}