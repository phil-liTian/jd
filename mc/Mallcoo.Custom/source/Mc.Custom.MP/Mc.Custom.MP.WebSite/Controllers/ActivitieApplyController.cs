using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.Custom.Enum.XC;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Util;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class ActivitieApplyController : BaseController
    {
        public async Task<ActionResult> List(long mallID = 10232)
        {
            ViewBag.MallID = mallID;
            var list = await ApplyBusiness.GetMallActivitieApply(mallID);
            return View(list);
        }

        public async Task<ActionResult> Edit(long mallID, long? articleId)
        {

            //var articleCategory = await CustomMemberRightsBusiness.GetArticleCategory(mallID);
            //if (articleCategory != null)
            //{
            //    ViewData["Category"] = articleCategory;
            //}


            //var customMemberRights = new CustomMemberRights() { MallID = mallID };
            //if (articleId.HasValue && articleId.Value > 0)
            //{
            //    customMemberRights = await CustomMemberRightsBusiness.GetCustomMemberRightsById(articleId.Value);

            //    ViewData["SubCategory"] = await CustomMemberRightsBusiness.GetArticleSubCategory(mallID, customMemberRights.CategoryID);
            //    //customMemberRights.SubCategoryIDs = new List<int> { 359 };

            //}
            //return View(customMemberRights);
            return View();

        }

    }
}