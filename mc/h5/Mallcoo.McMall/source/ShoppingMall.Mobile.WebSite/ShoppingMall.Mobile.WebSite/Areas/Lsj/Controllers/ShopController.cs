using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.Mobile.WebSite.Areas.Lsj.Controllers
{
    public class ShopController : WebSite.Controllers.BaseController
    {
        /// <summary>
        /// 商户列表
        /// </summary>
        /// <returns></returns>
        public ActionResult ShopList()
        {
            return View();
        }
    }
}