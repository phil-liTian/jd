using Mc.Gift.MP.Business;
using Mc.Gift.MP.WebSite.Controllers;
using Mc.Gift.MP.WebSite.Filter;
using Mc.Gift.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Xml;

namespace Mc.Gift.MP.WebSite.Areas.Gift.Controllers
{
    [Cors]
    public class GiftPopController : BaseController
    {
        /// <summary>
        /// 弹框列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ActionResult> PopList(long mallID)
        {
            ViewBag.GiftCategoryList = await GiftCategoryBusiness.GetGiftCategoryListByMallID(mallID);
            return View();
        }
        /// <summary>
        /// 弹框列表视图
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> PopListView(long mallId, string keyword, string jsFunc, long categoryId = 0,int pageIndex = 1, int pageSize = 10) 
        {
            var tupleItem = await GiftInfoBusiness.GetPopList(mallId, keyword, categoryId, pageIndex, pageSize);
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tupleItem.Item2, jsFunc + "({0})");
            return View(tupleItem.Item1);
        }
    }
}