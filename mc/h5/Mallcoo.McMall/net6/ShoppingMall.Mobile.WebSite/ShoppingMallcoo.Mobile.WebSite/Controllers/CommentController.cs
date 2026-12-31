using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Mobile.WebSite.Core;
using ShoppingMall.Mobile.WebSite.Core.APIClient;
using ShoppingMall.Mobile.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.Mobile.WebSite.Controllers
{
    /// <summary>
    /// 评论
    /// </summary>
    public class CommentController : Controller
    {
        /// <summary>
        /// 添加评论
        /// </summary>
        /// <returns></returns>
        [CheckLogin(businessSourceID: "3", businessSourceData: "Comment")]
        public ActionResult Add()
        {
            return View();
        }

        /// <summary>
        /// 评论列表
        /// </summary>
        /// <param name="productID"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public ActionResult List(long productID, int pi = 1, int ps = 10)
        {
            //CommentClient.GetList(productID, pi, ps);
            return View();
        }
    }
}