using Mallcoo.LiteApp.MP.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Website.Controllers
{
    /// <summary>
    ///京东小程序认证数据配置
    /// </summary>
    public class JdMiniAppConfigController : BaseController
    {
        /// <summary>
        /// 小程序授权登录配置列表
        /// </summary>
        /// <returns></returns>
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 小程序授权登录配置列表新增
        /// </summary>
        /// <returns></returns>
        public ActionResult Add(long configId = 0)
        {
            return View(configId);
        }
    }
}
