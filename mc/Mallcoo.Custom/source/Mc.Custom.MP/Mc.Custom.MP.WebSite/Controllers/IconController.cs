using Mc.Custom.Entity;
using Mc.Custom.Enum;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 图标管理
    /// </summary>
    public class IconController : BaseController
    {
        /// <summary>
        /// 图标列表
        /// </summary>
        /// <returns></returns>
        public ActionResult List(long mallid = 10008)
        {
            return View();
        }

        /// <summary>
        /// partial页面
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="status"></param>
        /// <param name="keyword"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(long mallId, Module? module, Status? status, string keyword,
            string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await IconBusiness.GetIconList(mallId, module, status, keyword, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }


        /// <summary>
        /// 新增/编辑
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActionResult> EditIcon(long mallid, long? id)
        {
            var icon = new IconInfo
            {
                MallID = mallid
            };
            if (id.HasValue && id.Value > 0)
            {
                icon = await IconBusiness.GetIconInfoById(id.Value);
            }
            // 查询对应的Funcs
            var mallModule = await CustomModuleBusiness.GetMallModuleByMallID(mallid);
            var funcList = new List<ModuleFunc>();
            if (mallModule != null && mallModule.MallModuleList != null)
            {
                funcList = mallModule.MallModuleList.FirstOrDefault(e => e.Url.Contains("icon/list"))?.FuncList;
            }
            if (funcList == null)
            {
                funcList = new List<ModuleFunc>();
            }
            ViewBag.FuncList = funcList;
            return View(icon);
        }

        public async Task<JsonResult> DoIconEdit(string formData)
        {
            var flag = false;

            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = Newtonsoft.Json.JsonConvert.DeserializeObject<IconInfo>(formData);

                    if (model.ID > 0)//编辑
                    {
                        var iconInfo = await IconBusiness.GetIconInfoById(model.ID);
                        if (iconInfo == null)
                        {
                            return Json(new { success = flag, err = "编辑的标签不存在" });
                        }

                        iconInfo.Name = model.Name;
                        iconInfo.Order = model.Order;
                        iconInfo.FuncName = model.FuncName;
                        iconInfo.FuncCode = model.FuncCode;
                        iconInfo.Url = model.Url;
                        iconInfo.Description = model.Description;
                        iconInfo.Icon = model.Icon;
                        iconInfo.UpdateTime = DateTime.Now;
                        iconInfo.UpdatorID = Identity.CMSUser.ID;
                        iconInfo.Updator = Identity.CMSUser.Name;

                        await IconBusiness.Update(iconInfo);
                        flag = true;
                    }
                    else//新增
                    {
                        model.Status = Mall.Enum.Status.Normal;
                        model.UpdateTime = model.CreateTime = DateTime.Now;
                        model.UpdatorID = model.CreatorID = Identity.CMSUser.ID;
                        model.Updator = model.Creator = Identity.CMSUser.Name;

                        await IconBusiness.Insert(model);
                        flag = true;
                    }
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<JsonResult> UpdateIconStatus(long id, int status)
        {
            var icon = await IconBusiness.GetIconInfoById(id);
            if (icon == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }
            icon.UpdatorID = Identity.CMSUser.ID;
            icon.Updator = Identity.CMSUser.Name;
            icon.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                icon.Status = Mall.Enum.Status.Normal;
            }
            else if (status == 0)
            {
                icon.Status = Mall.Enum.Status.Freezed;
            }
            else if (status == -1)
            {
                icon.IsDel = true;
            }
            await IconBusiness.UpdateIconStatus(icon);
            return JsonResult(new { success = true });
        }
    }
}