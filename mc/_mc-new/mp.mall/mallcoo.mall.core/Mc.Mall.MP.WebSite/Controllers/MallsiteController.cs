using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Mc.Mall.Entity;
using Mallcoo.Lib.Entity;
using System.Text.RegularExpressions;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using Mc.Mall.MP.Repository.Index;
using Mc.Mall.MP.Business;
using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class MallSiteController : BaseController
    {
        private static MallSiteRepo mallSiteRepo => RepositoryContainer.Resolve<MallSiteRepo>();
        // GET: MallSite

        public ActionResult List(long mallID)
        {
            return View();
        }

        /// <summary>
        /// 获取应用列表
        /// </summary>
        /// <param name="jsFunc">回调方法</param>
        /// <param name="pageIndex">页数</param>
        /// <param name="pageSize">数量</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallSiteList)]
        public async Task<ActionResult> ListView (long mallID,string name,int? status, string jsFunc = "", int pageIndex = 1, int pageSize = 10)
        {
            var result = await mallSiteRepo.GetList(mallID,name, status, pageIndex, pageSize);
            var page = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)result.Item2, jsFunc + "({0})");
            ViewBag.MallSiteList = result.Item1;
            ViewBag.pager = page;

            return View(result);
        }

        /// <summary>
        /// 应用列表新增/编辑-保存
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> MallSiteDoEdit(string postData, string similarName,long mallID)
        {
            var flag = false;
            var updateID = Identity.CMSUser.ID;
            var updateName = Identity.CMSUser.Name;
            MallSite MallSiteDict = null;

            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<MallSite>(postData, settings);
                    if (model.ID > 0)//编辑
                    {
                        if (similarName == "false")
                        {
                            var isExistsName = await mallSiteRepo.IsExistsName(model.Name,mallID);
                            if (isExistsName)
                            {
                                return Json(new { success = flag, err = "保存失败,名称重复" });
                            }
                        }
                        model.MallID = mallID;
                        model.UpdatorID = updateID;
                        model.Updator = updateName;
                        model.UpdateTime = DateTime.Now;
                        var result = await mallSiteRepo.ModifyMallSite(model);
                        MallSiteDict = model;
                        flag = true;
                    }
                    else//新增
                    {
                        var isExistsName = await mallSiteRepo.IsExistsName(model.Name,mallID);
                        if (isExistsName)
                        {
                            return Json(new { success = flag, err = "保存失败,名称重复" });
                        }

                        model.MallID = mallID;
                        model.CreatorID = updateID;
                        model.Creator = updateName;
                        model.CreateTime = DateTime.Now;
                        var result = await mallSiteRepo.InsertMallSite(model);
                        flag = true;
                        MallSiteDict = model;
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag, MallSiteDict = MallSiteDict });
        }

        /// <summary>
        /// 逻辑删除，修改状态为-1
        /// </summary>
        /// <param name="id">唯一号ID</param>
        /// <returns></returns>
        public async Task<JsonResult> UpdateStatus(long id)
        {
            var updateID = Identity.CMSUser.ID;
            var updateName = Identity.CMSUser.Name;
            var result = await mallSiteRepo.UpdateStatus(id, updateID, updateName);

            return Json(result);

        }

    }
}