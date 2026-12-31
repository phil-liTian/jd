using Mc.Mobile.WebSite.Util.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 意见反馈
    /// </summary>
    [CheckLogin(businessSourceID:"9")]
    public class FeedbackController : BaseController
    {
        /// <summary>
        /// 反馈列表
        /// </summary>
        /// <returns></returns>
        public ActionResult List()
        {
            return View();
        }
    }
}