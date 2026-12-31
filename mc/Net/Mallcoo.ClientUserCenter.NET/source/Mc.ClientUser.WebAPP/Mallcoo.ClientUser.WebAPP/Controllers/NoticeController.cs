using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.WebAPP.Controllers
{
    /// <summary>
    /// 消息
    /// </summary>
    public class NoticeController : BaseController
    {
        /// <summary>
        /// 消息列表
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 消息详情
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult Detail()
        {
            return View();
        }
    }
}