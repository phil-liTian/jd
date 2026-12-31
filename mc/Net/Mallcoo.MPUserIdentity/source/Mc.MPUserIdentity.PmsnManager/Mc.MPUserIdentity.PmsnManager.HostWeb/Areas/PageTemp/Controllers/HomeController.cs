using Mc.MPUserIdentity.PmsnManager.HostWeb.Core;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Areas.PageTemp.Controllers
{
    public class HomeController : Controller
    {
        /// <summary>
        /// 获取模板
        /// </summary>
        /// <param name="folder"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpGet]
        public ContentResult Template(string folder, string name)
        {
            var path = Server.MapPath(string.Format("/Areas/PageTemp/{0}/{1}.html", folder, name));
            string res = System.IO.File.ReadAllText(path);

            XmlNodeList NodeList = CommomBLL.GetCrossDomainHosts();

            for (int i = 0; i < NodeList.Count; i++)
            {
                if (Request.UrlReferrer != null && !string.IsNullOrWhiteSpace(Request.UrlReferrer.Host) && Request.UrlReferrer.Host.EndsWith(NodeList[i].InnerText))
                {
                    //Response.Headers.Add("Access-Control-Allow-Origin", "http://" + Request.UrlReferrer.Host);
                    Response.Headers.Add("Access-Control-Allow-Origin", Request.Headers["Origin"]);
                    break;
                }
            }

            res = res.Replace("[SiteDomain]", WebConfig.SiteDomain);
            res = res.Replace("[SiteDomain_CMS_BZB]",WebConfig.SiteDomain_CMS_BZB);
            res = res.Replace("[SiteDomain_CRM]", WebConfig.SiteDomain_CRM);
            res = res.Replace("[SiteDomain_Voucher]", WebConfig.SiteDomain_Voucher);
            res = res.Replace("[SiteDomain_CMSAuthWebSite]",WebConfig.SiteDomain_CMSAuthWebSite);

            return Content(res);
        }

        /// <summary>
        /// 获取模板
        /// </summary>
        /// <param name="folder"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult Temp(string folder, string name)
        {
            var path =string.Format("~/Areas/PageTemp/Views/{0}/{1}.cshtml", folder, name);

            //XmlNodeList NodeList = CommomBLL.GetCrossDomainHosts();
            //for (int i = 0; i < NodeList.Count; i++)
            //{
            //    if (Request.UrlReferrer != null && !string.IsNullOrWhiteSpace(Request.UrlReferrer.Host) && Request.UrlReferrer.Host.EndsWith(NodeList[i].InnerText))
            //    {
            //        Response.Headers.Add("Access-Control-Allow-Origin", "http://" + Request.UrlReferrer.Host);
            //        break;
            //    }
            //}
            Response.Headers.Add("Access-Control-Allow-Origin", "*");
            return View(path);
        }
    }
}