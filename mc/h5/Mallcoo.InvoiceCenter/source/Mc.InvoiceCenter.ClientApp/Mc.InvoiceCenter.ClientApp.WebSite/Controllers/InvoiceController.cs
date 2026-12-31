using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.InvoiceCenter.ClientApp.WebSite.Controllers
{
    public class InvoiceController : BaseController
    {
        /// <summary>
        /// 申请开票
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> Apply()
        {
            //if (await GetUID() == 0)
            //{
            //    return RedirectLogin();
            //}
            return View();
        }

        public ActionResult ApplySuccess()
        {
            return View();
        }
        public ActionResult ApplyError()
        {
            return View();
        }

        /// <summary>
        /// 发票列表
        /// </summary>
        /// <returns></returns>
        public ActionResult List()
        {
            ViewBag.RefId = Request.QueryString["refid"];
            return View();
        }

        /// <summary>
        /// 发票详情
        /// </summary>
        /// <returns></returns>
        public ActionResult Detail(string orderNo)
        {
            ViewBag.OrderNo = orderNo;
            return View();
        }
    }
}