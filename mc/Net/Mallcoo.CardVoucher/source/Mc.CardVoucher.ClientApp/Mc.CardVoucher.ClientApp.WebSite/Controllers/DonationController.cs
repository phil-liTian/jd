using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 券转赠controller
    /// </summary>
    public class DonationController : BaseController
    {
        /// <summary>
        /// 领取转赠页面
        /// </summary>
        /// <param name="donationNo">转赠标识编号</param>
        /// <returns></returns>
        public ActionResult Receive(string donationNo)
        {
            return View();
        }
    }
}