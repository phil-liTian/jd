using Microsoft.AspNetCore.Mvc;

namespace Mc.Tuan.ClientApp.WebSite.Controllers
{
    public class RefundController : BaseController
    {
        /// <summary>
        /// 退款详情
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 申请退款
        /// </summary>
        /// <returns></returns>
        public ActionResult Apply()
        {
            return View();
        }
        /// <summary>
        /// 退款申请详情，支付中心退款单专用
        /// </summary>
        /// <returns></returns>
        public ActionResult ApplyDetail()
        {
            return View();
        }
    }
}