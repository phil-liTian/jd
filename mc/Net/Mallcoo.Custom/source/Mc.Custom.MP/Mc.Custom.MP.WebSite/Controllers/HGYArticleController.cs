using Mc.Custom.Entity.HGY;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class HGYArticleController : BaseController<HGYCustomMemberRightsBusiness>
    {
        // GET: HGYArticle
        [CheckPermission(PermissionList.HGYCustomArticle)]
        public async Task<ActionResult> Index(long mallid)
        {
            ViewBag.MallID = mallid;
            ViewBag.List = await baseBusiness.GetList(mallid);
            return View();
        }

        [CheckPermission(PermissionList.HGYCustomArticle)]
        public async Task<ActionResult> GetCustomMemberRightsById(long mallID , long articleId)
        {
            ViewBag.MallID = mallID;
            var result = await baseBusiness.GetCustomMemberRightsById(articleId, mallID);
            if(string.IsNullOrEmpty(result.Item1.Content)){
                result.Item1.Content = "";
            }
            ViewBag.CardType = result.Item2;
            return View(result.Item1);
        }
        [CheckPermission(PermissionList.HGYCustomArticle)]
        [HttpPost]
        public async Task<JsonResult> Save(HGYCustomMemberRights entity)
        {
            if (entity.ID == 0)
            {
                entity.Creator = Identity.CMSUser.Name;
                entity.CreatorID = Identity.CMSUser.ID;
                entity.CreateTime = DateTime.Now;
            }

            entity.Updator = Identity.CMSUser.Name;
            entity.UpdatorID = Identity.CMSUser.ID;
            entity.UpdateTime = DateTime.Now;
            entity.Content= Server.UrlDecode(entity.Content);
            var result = await baseBusiness.SaveDB(entity);
            if (result.Item1>0)
            {
                return Json(new { success = true, aid = result.Item1 });
            }
            else
            {
                return Json(new { success = false, err = result.Item2 });
            }
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.HGYCustomArticle)]
        public async Task<JsonResult> UpdateArticleStatus(long id, int status)
        {
            var result = await baseBusiness.UpdateStatus(id, status);
            return Json(new { success = result.Item1, err = result.Item2 });
        }
    }
}