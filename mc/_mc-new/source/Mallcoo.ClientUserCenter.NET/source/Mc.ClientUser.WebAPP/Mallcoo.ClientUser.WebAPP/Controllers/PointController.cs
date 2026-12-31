using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.WebAPP.Filters;
using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.WebAPP.Controllers
{
    /// <summary>
    /// 积分
    /// </summary>
    public class PointController : BaseController
    {
        /// <summary>
        /// 积分查询
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        [CheckHadCard]
        [CheckHadCardForALi]
        public ActionResult List()
        {
            return View();
        }
        /// <summary>
        ///  积分详细 2017-01-02 20.20.20
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [CheckLogin]
        [CheckHadCard]
        [CheckHadCardForALi]
        [HttpGet]
        public ActionResult listDetails(BonusHistoryCModel model)
        {
            return View(model);
        }

        [CheckLogin]
        [CheckHadCard]
        [CheckHadCardForALi]
        public ActionResult PointTest()
        {
            // ReSharper disable once Mvc.ViewNotResolved
            return View();
        }




    }
}