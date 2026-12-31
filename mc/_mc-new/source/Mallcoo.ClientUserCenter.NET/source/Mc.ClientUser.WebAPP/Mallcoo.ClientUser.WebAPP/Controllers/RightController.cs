using Mc.ClientUser.WebAPP.Filters;
using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.WebAPP.Controllers
{
    public class RightController : BaseController
    {
        /// <summary>
        /// 升降级规则
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        [CheckHadCard]
        [CheckHadCardForALi]
        public ActionResult LiftRule()
        {
            return View();
        }

        /// <summary>
        /// 会员权益
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        [CheckHadCard]
        [CheckHadCardForALi]
        public ActionResult Privilege()
        {
            return View();
        }

        /// <summary>
        /// 升级攻略
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        [CheckHadCard]
        [CheckHadCardForALi]
        public ActionResult Raiders()
        {
            return View();
        }
    }
}