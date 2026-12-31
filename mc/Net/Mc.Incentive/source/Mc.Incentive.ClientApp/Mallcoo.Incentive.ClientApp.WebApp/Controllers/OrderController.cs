using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.ClientApp.WebSite.Controllers
{
    public class OrderController : BaseController
    {
        /// <summary>
        /// 满赠领取页（确认订单页面）
        /// </summary>
        /// <param name="ibrID">满赠基础规则主键ID</param>
        /// <param name="iarID">满赠详细规则主键ID</param>
        /// <param name="ruleName">规则名</param>
        /// <param name="userBonus">用户当前可用积分</param>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult Confirm(long ibrID, long iarID, string ruleName, double userBonus)
        {
            ViewBag.ibrID = ibrID;
            ViewBag.iarID = iarID;
            ViewBag.ruleName = ruleName;
            ViewBag.userBonus = userBonus;
            return View();
        }

        /// <summary>
        /// 满赠订单列表页
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 满赠订单详情页
        /// </summary>
        /// <param name="id">满赠参与记录主键ID</param>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult Detail(long id)
        {
            ViewBag.ID = id;
            return View();
        }

        /// <summary>
        /// 满赠参与结果页
        /// </summary>
        /// <param name="id">OrderID</param>
        /// <param name="isSuccess">订单是否完全成功（1：是，0：否）</param>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult Info(long id,int isSuccess = 0)
        {
            ViewBag.ID = id;
            ViewBag.IsSuccess = isSuccess;
            return View();
        }
    }
}