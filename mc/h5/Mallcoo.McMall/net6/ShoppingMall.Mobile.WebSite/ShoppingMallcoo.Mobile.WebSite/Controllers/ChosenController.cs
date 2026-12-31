using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.Mobile.WebSite.Core.APIClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.Mobile.WebSite.Controllers
{
    public class ChosenController : BaseController
    {
        //
        // GET: /Chosen/
        public ActionResult List(long? cid)
        {
            var resChosenCategory = HomeClient.GetChosenList(cid);
            if (resChosenCategory.Code == CodeEnum.Success)
            {
                ViewBag.ChosenCategoryList = resChosenCategory.Data.ChosenCategoryList;
                ViewBag.ProductcategoryList = resChosenCategory.Data.ProductCategoryList;
                ViewBag.ProductList = resChosenCategory.Data.ProductList;
            }
            return View();
        }

        /// <summary>
        /// 首页精选分类
        /// </summary>
        /// <returns></returns>
        public ActionResult CategoryList()
        {
            #region 精品分类
            var resChosenCategory = HomeClient.GetChosenMoreList();
            if (resChosenCategory.Code == CodeEnum.Success)
            {
                ViewBag.ChosenCategoryList = resChosenCategory.Data;
            }
            #endregion
            return View();
        }
	}
}