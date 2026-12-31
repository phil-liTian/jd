using Mc.ClientUser.Auth.CacheClient;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 评论
    /// </summary>
    public class ChannelStatsController : BaseController
    {
        /// <summary>
        /// 中转页
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            return View();
        }

    }
}