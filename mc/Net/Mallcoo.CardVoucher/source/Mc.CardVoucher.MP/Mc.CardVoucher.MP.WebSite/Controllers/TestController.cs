using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    /// <summary>
    /// test controller
    /// </summary>
    public class TestController : Controller
    {
        /// <summary>
        /// invoke
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}