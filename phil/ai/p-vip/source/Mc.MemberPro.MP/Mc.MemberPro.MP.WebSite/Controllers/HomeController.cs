using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.MemberPro.MP.WebSite.Core;
using Microsoft.AspNetCore.Mvc;

namespace Mc.MemberPro.MP.WebSite.Controllers
{
    public class HomeController : BaseController
    {
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult AppStoreIntroduce(int status)
        {
            ViewBag.grantLabel = "您还未开通此服务";
            ViewBag.Title = "付费会员服务未开通";
            if (status == 0)
            {
                ViewBag.grantLabel = "您的服务已过期，请续费订购后再重试。";
                ViewBag.Title = "付费会员服务已过期"; 
            }

            ViewBag.PluginMarketUrl = WebConfig.Site_Plugin+ "/AppStore/AppDetail?serialNo=" + WebConfig.PluginNo;
            return View();
        }
    }
}