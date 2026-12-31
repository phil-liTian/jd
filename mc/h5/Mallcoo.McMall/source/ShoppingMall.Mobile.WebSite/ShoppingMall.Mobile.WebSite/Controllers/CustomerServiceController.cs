using Mc.Mobile.WebSite.Util.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.Mobile.WebSite.Controllers
{
    /// <summary>
    /// 客服
    /// </summary>
    public class CustomerServiceController : BaseController
    {
        /// <summary>
        /// 第三方客服
        /// </summary>
        /// <returns></returns>
        [CheckLogin(businessSourceID: "3", businessSourceData: "CustomerService")]
        public ActionResult Index()
        {
            return View();
        }
    }
}