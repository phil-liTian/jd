using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers
{
    /// <summary>
    /// 微信小程序认证数据配置
    /// </summary>
    public class WxMiniAppConfigController : BaseController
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