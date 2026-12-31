using Mallcoo.LiteApp.MP.Core;
using Mallcoo.LiteApp.MP.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers
{
    /// <summary>
    /// 组件提供Controller
    /// 对外提供的组件，本组件目前整体不设权限，所以只能提供查询功能，
    /// 不能做实际上面的变更，注意相关的接口也是这样的功能
    /// </summary>
    //[CrossDomainMVC]
    public class ComponentController : Controller
    {
        /// <summary>
        /// 提供通用码查询的功能点
        /// </summary>
        /// <returns></returns>
        public ActionResult CommonCode(long mallId,long business)
        {
            ViewBag.MallId = mallId;
            ViewBag.Business = business;
            return View();
        }
    }
}