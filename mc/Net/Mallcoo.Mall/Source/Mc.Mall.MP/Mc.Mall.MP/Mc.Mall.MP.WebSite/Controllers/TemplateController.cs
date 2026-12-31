using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Mc.Mall.MP.Repository;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class TemplateController : BaseController
    {
        private static TemplateRepo templateRepo = new TemplateRepo();
        // GET: Template
        public ActionResult List()
        {
            return View();
        }

        public async Task<ActionResult> Edit(long? id)
        {
            var template = new Template();

            if (id.HasValue) {
                template = await templateRepo.GetById(id.Value);
            }
            ViewBag.template = template;
            return View(template);
        }

        /// <summary>
        /// 获取网站模板列表
        /// </summary>
        /// <param name="title">标题</param>
        /// <param name="jsFunc">回调方法</param>
        /// <param name="pageIndex">页数</param>
        /// <param name="pageSize">数量</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.TemplateList)]
        public async Task<ActionResult> ListView(string title,string jsFunc = "", int pageIndex = 1, int pageSize = 20)
        {
            var result = await templateRepo.GetList(title, pageIndex, pageSize);
            var page = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)result.Item2, jsFunc + "({0})");
            ViewBag.List = result.Item1;
            ViewBag.pager = page;

            return View(result);
        }

        /// <summary>
        /// 网站模板新增/编辑-保存
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [CheckPermission(PermissionList.TemplateEdit)]
        public async Task<JsonResult> TemplateDoEdit(Template model,string similarTemplateID)
        {
            var flag = false;
            var updateID = Identity.CMSUser.ID;
            var updateName = Identity.CMSUser.Name;
            Template templateDict = null;

            try
            {
                    if (model.ID > 0)//编辑
                    {
                        if (similarTemplateID=="false") {
                             var isExistsTemplateID = await templateRepo.IsExistsTemplateID(model.TemplateID);
                             if (isExistsTemplateID)
                             {
                                  return Json(new { success = flag, err = "保存失败,模板ID重复" });
                             }
                        }
                        model.UpdatorID = updateID;
                        model.Updator = updateName;
                        model.UpdateTime = DateTime.Now;
                        var result = await templateRepo.ModifyTemplate(model);
                        templateDict = model;
                        flag = true;
                    }
                    else//新增
                    {
                        var isExistsTemplateID = await templateRepo.IsExistsTemplateID(model.TemplateID);
                        if (isExistsTemplateID)
                        {
                            return Json(new { success = flag, err = "保存失败,模板ID重复" });
                        }
                        model.CreaterID = updateID;
                        model.Creater = updateName;
                        model.CreateTime = DateTime.Now;
                        var result = await templateRepo.InsertTemplate(model);
                        flag = true;
                        templateDict = model;
                    }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag, templateDict = templateDict });
        }

        /// <summary>
        /// 逻辑删除，修改状态为-1
        /// </summary>
        /// <param name="id">唯一号ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.TemplateEdit)]
        public async Task<JsonResult> UpdateStatus(long id)
        {
            var updateID = Identity.CMSUser.ID;
            var updateName = Identity.CMSUser.Name;
            var result = await templateRepo.UpdateStatus(id, updateID, updateName);

            return Json(result);

        }

    }
}