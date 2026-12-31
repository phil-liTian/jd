
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml;
using Mc.Content.MP.WebSite.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Content.MP.WebSite.Areas.Seller.Controllers
{
    /// <summary>
    /// 选择商家数据
    /// </summary>
    [Area("Seller")]
    public class SelBusinessController : BaseController
    {

        /// <summary>
        /// 获取商户数据
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="tpstid">类型</param>
        /// <returns></returns>
        public ActionResult Index(long? mallId,string tpstid="")
        {
            if(mallId.HasValue && mallId.Value>0)
            {
                ViewBag.SellerMallID = mallId.Value;
            }
            else
            {
                ViewBag.SellerMallID = 0;
            }
            ViewBag.TPSTID = tpstid;
            return View();
        }

    }
}