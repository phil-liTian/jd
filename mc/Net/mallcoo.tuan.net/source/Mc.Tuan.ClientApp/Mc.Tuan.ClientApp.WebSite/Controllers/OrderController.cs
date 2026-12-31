using Mc.Tuan.ClientApp.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Tuan.ClientApp.WebSite.Controllers
{
    public class OrderController : BaseController
    {
        /// <summary>
        /// 订单列表
        /// </summary>
        /// <returns></returns>
        [TuanCheckLogin]
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 确认订单
        /// </summary>
        /// <returns></returns>
        [TuanCheckLogin]
        public ActionResult Confirm()
        {
            return View();
        }

        /// <summary>
        /// 创建订单
        /// </summary>
        /// <returns></returns>
        [TuanCheckLogin]
        public ActionResult Create()
        {
            return View();
        }

        /// <summary>
        /// 订单支付（未支付：正常未支付 订单超时 订单超时但用户已支付）
        /// </summary>
        /// <returns></returns>
        [TuanCheckLogin]
        public ActionResult Payment()
        {
            return View();
        }
        /// <summary>
        /// 支付结果页
        /// </summary>
        /// <returns></returns>
        [TuanCheckLogin]
        public ActionResult PayResult()
        {
            return View();
        }

        /// <summary>
        /// 支付成功
        /// </summary>
        /// <returns></returns>
        [TuanCheckLogin]
        public ActionResult Success()
        {
            return View();
        }

        /// <summary>
        /// 支付失败
        /// </summary>
        /// <returns></returns>
        [TuanCheckLogin]
        public ActionResult Failure()
        {
            return View();
        }

        /// <summary>
        /// 订单详情（已支付 退款）
        /// </summary>
        /// <returns></returns>
        [TuanCheckLogin]
        public ActionResult Detail()
        {
            return View();
        }

        /// <summary>
        /// 券包详情
        /// </summary>
        /// <returns></returns>
        public ActionResult Coupon()
        {
            return View();
        }

        /// <summary>
        /// 团购单详情
        /// </summary>
        /// <returns></returns>
        [TuanCheckLogin]
        public ActionResult TuanDetail()
        {
            return View();
        }
    }
}