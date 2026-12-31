using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.BusinessModel;

using CMSUserSModel = global::CMS.Auth.ServiceModel.CMSUserSModel;
using System.Web.Security;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 首页
    /// </summary>
    public class HomeController : BaseController
    {
        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            if (IsPCLUser)
            {
                return RedirectToAction("Index", "PCLProduct");
            }

            if (ShopID > 0)
            {
                return RedirectToAction("ProductList", "Product", new { shopID = this.ShopID });
            }
            if (MallID > 0)
            {
                return RedirectToAction("Index", "MallProduct", new { mallID = this.MallID });
            }
            else
            {
                return RedirectToAction("Index", "MallProduct", new { mallID = 1 });
            }
        }

        /// <summary>
        /// 退出登录（cookie时间过期）
        /// </summary>
        /// <returns></returns>
        public RedirectResult LoginOut()
        {
            //if (Request.Cookies[".cms.mallcoo.cn"] != null)
            //{
            //    HttpCookie mycookie = Request.Cookies[".cms.mallcoo.cn"];
            //    TimeSpan ts = new TimeSpan(0, 0, 0, 0);//时间跨度 
            //    mycookie.Expires = DateTime.Now.Add(ts);//立即过期 
            //    Response.Cookies.Remove(".cms.mallcoo.cn");//清除 
            //    Response.Cookies.Add(mycookie);//写入立即过期的*/
            //}

            FormsAuthentication.SignOut();
            AuthAPIClient.GetInstance.Logout();

            return RedirectLogin();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ActionResult IndexError()
        {
            return View();
        }

    }
}