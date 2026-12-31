using Mc.Mobile.WebSite.Util.Filters;
using ShoppingMall.Mobile.WebSite.Filters;
using System.Web.Mvc;

namespace ShoppingMall.Mobile.WebSite.Areas.Lsj.Controllers
{
    public class ExpressController : WebSite.Controllers.BaseController
    {
        /// <summary>
        /// 用户订单物流（视图）
        /// </summary>
        /// <param name="orderId">订单Id</param>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult ExpressList(long orderId)
        {
            ViewBag.orderId = orderId;
            return View();
        }
    }
}