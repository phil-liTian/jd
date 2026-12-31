using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 美食
    /// </summary>
    public class FoodController : BaseController
    {
        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        public ActionResult List()
        {
            return Redirect(WebConfig.SiteDomain_Catering + MallID + "/food/list");
        }

        /// <summary>
        /// 详情
        /// </summary>
        /// <returns></returns>
        public ActionResult Detail()
        {
            return View();
        }

        /// <summary>
        /// 排号
        /// </summary>
        /// <returns></returns>
        public ActionResult RankNumber()
        {
            return Redirect(WebConfig.SiteDomain_Catering + MallID + "/food/lineup" + Request.Url.Query);
        }

        /// <summary>
        /// 排号详情
        /// </summary>
        /// <returns></returns>
        public ActionResult RankDetail()
        {
            return Redirect(WebConfig.SiteDomain_Catering + MallID + "/food/lineupdetail" + Request.Url.Query);
        }

        /// <summary>
        /// 排号列表
        /// </summary>
        /// <returns></returns>
        public ActionResult RankList()
        {
            return Redirect(WebConfig.SiteDomain_Catering + MallID + "/food/lineuplist");
        }
    }
}