using Mc.ClientUser.Auth.CacheClient;
using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 意见反馈
    /// </summary>
    [CheckLogin(businessSourceID:"9")]
    public class FeedbackController : BaseController
    {
        /// <summary>
        /// 反馈列表
        /// </summary>
        /// <returns></returns>
        public ActionResult List()
        {
            return View();
        }
    }
}