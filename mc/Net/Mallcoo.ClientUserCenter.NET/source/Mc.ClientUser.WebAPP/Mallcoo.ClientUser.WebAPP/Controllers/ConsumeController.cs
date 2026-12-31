using Mc.ClientUser.WebAPP.Filters;
using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.WebAPP.Controllers
{
    /// <summary>
    /// 消费
    /// </summary>
    public class ConsumeController : BaseController
    {
        /// <summary>
        /// 消费金额列表
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        [CheckHadCard]
        [CheckHadCardForALi]
        public ActionResult List()
        {
            return View();
        }
        
    }
}