using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MemberPro.ClientApp.WebSite.Controllers
{
    public class RedeemCodeController : BaseController
    {
        /// <summary>
        /// 确认订单页
        /// </summary>
        /// <returns></returns>
        [CheckLogin(businessSourceID: "18", businessSourceData: "RedeemCode")]
        public ActionResult Index()
        {
            return View();
        }
    }
}