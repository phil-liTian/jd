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
    /// 搜索标签管理
    /// </summary>
    public class KeywordController : BaseController
    {
        /// <summary>
        /// 标签列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.KeywordList)]
        public ActionResult List(long mallid = 10069)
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
        public async Task<ActionResult> ListView(long mallId, BusinessModule? module,Status? status, string keyword,
            string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await KeywordBusiness.GetKeywordList(mallId, module, status, keyword, pageIndex, pageSize);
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
        public async Task<ActionResult> EditKeyword(long mallid, long? id)
        {
            var keyword = new Keyword {
                MallID = mallid
            };
            if (id.HasValue && id.Value > 0)
            {
                keyword = await KeywordBusiness.GetKeywordById(id.Value);
            }
            // 查询对应的Funcs
            var mallModule = await CustomModuleBusiness.GetMallModuleByMallID(mallid);
            var funcList = new List<ModuleFunc>();
            if (mallModule != null && mallModule.MallModuleList != null)
            {
                funcList = mallModule.MallModuleList.FirstOrDefault(e => e.Url.Contains("keyword/list"))?.FuncList;
            }
            if (funcList == null)
            {
                funcList = new List<ModuleFunc>();
            }
            ViewBag.FuncList = funcList;
            return View(keyword);
        }

        public async Task<JsonResult> DoKeywordEdit(string formData)
        {
            var flag = false;

            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = Newtonsoft.Json.JsonConvert.DeserializeObject<Keyword>(formData);

                    if (model.ID > 0)//编辑
                    {
                        var keyword = await KeywordBusiness.GetKeywordById(model.ID);
                        if (keyword == null)
                        {
                            return Json(new { success = flag, err = "编辑的标签不存在" });
                        }

                        keyword.Name = model.Name;
                        keyword.Order = model.Order;
                        keyword.FuncCode = model.FuncCode;
                        keyword.FuncName = model.FuncName;
                        keyword.Url = model.Url;
                        keyword.Description = model.Description;
                        keyword.Icon = model.Icon;
                        keyword.UpdateTime = DateTime.Now;
                        keyword.UpdatorID = Identity.CMSUser.ID;
                        keyword.Updator = Identity.CMSUser.Name;

                        await KeywordBusiness.Update(keyword);
                        flag = true;
                    }
                    else//新增
                    {
                        model.Status = Mall.Enum.Status.Normal;
                        model.UpdateTime = model.CreateTime = DateTime.Now;
                        model.UpdatorID = model.CreatorID = Identity.CMSUser.ID;
                        model.Updator = model.Creator = Identity.CMSUser.Name;

                        await KeywordBusiness.Insert(model);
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
        public async Task<JsonResult> UpdateKeywordStatus(long id, int status)
        {
            var keyword = await KeywordBusiness.GetKeywordById(id);
            if (keyword == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }
            keyword.UpdatorID = Identity.CMSUser.ID;
            keyword.Updator = Identity.CMSUser.Name;
            keyword.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                keyword.Status = Mall.Enum.Status.Normal;
            }
            else if (status == 0)
            {
                keyword.Status = Mall.Enum.Status.Freezed;
            }
            else if (status == -1)
            {
                keyword.IsDel = true;
            }
            await KeywordBusiness.UpdateKeywordStatus(keyword);
            return JsonResult(new { success = true });
        }
    }
}