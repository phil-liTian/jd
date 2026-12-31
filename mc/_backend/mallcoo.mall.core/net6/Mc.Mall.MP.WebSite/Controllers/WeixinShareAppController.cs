using Mc.Mall.Entity;
using Mc.Mall.MP.Business;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using MallCoo.Framework.MongoDB;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class WeixinShareAppController : BaseController
    {
        #region 初始化
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private WeixinShareAppRepo weixinShareAppRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WeixinShareAppRepo>();
            }
        }
        private ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }
        #endregion


        [CheckPermission(PermissionList.WeixinShareApp)]
        public async Task<ActionResult> WeixinShareAppList()
        {
            ViewBag.mallList = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal, null, t => t.ID, SortType.Ascending);
            return View();
        }

        [CheckPermission(PermissionList.WeixinShareApp)]
        public async Task<ActionResult> ListView(long? mallID, long? appMallID, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var count = await weixinShareAppRepo.GetCount(mallID, appMallID);
            var list = await weixinShareAppRepo.GetListAsync(mallID, appMallID, sf, sd, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            var mallList = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal, null, t => t.ID, SortType.Ascending);
            var mallDict = mallList.ToDictionary(t => t.ID);

            ViewBag.List = list;
            ViewBag.mallDict = mallDict;
            ViewBag.prjDict = await GetProjectDict(mallList);
            ViewBag.pager = pager;

            return View();
        }

        private async Task<Dictionary<long,string>> GetProjectDict(List<Entity.Mall> mallList)
        {
            var prjDict = new Dictionary<long, string>();
            var prjList = await projectConfigRepo.GetListAsync(t => t.Status == Enum.Status.Normal);
            foreach(var mall in mallList)
            {
                var key = mall.ID;
                var prj = prjList.FirstOrDefault(t => t.IDList.Contains(key));
                var val = prj?.Name;
                prjDict.Add(key, val);
            }
            return prjDict;
        }

        [CheckPermission(PermissionList.WeixinShareApp)]
        public async Task<ActionResult> WeixinShareAppEdit(long? id)
        {
            WeixinShareApp model = new WeixinShareApp();
            if (id.HasValue)
            {
                model = await weixinShareAppRepo.GetAsync(id.Value);
            }
            ViewBag.Model = model;
            var mallList = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal, null, t => t.ID, SortType.Ascending);
            ViewBag.mallList = mallList;
            string mallName = "";
            if (model != null && model.MallID > 0)
            {
                var mall = await mallRepo.GetAsync(t => t.ID == model.MallID);
                mallName = mall?.Name;
            }
            ViewBag.mallName = mallName;

            var prjConfigList = await projectConfigRepo.GetListAsync(x => x.Status == Enum.Status.Normal, null, t => t.ID, SortType.Descending);
            var prjConfig = model != null && model.MallID > 0 ? prjConfigList.FirstOrDefault(t => t.IDList.Contains(model.MallID)) : null;
            ViewBag.prjConfigList = prjConfigList;
            ViewBag.firstMallList = prjConfig != null ? mallList.Where(t => prjConfig.IDList.Contains(t.ID)).ToList() : new List<Entity.Mall>();
            ViewBag.prjConfigID = prjConfig != null ? prjConfig.ID : 0;

            return View();
        }

        [CheckPermission(PermissionList.WeixinShareApp)]
        public async Task<JsonResult> DoEdit(WeixinShareApp model)
        {
            var flag = false;
            var err = "";
            try
            {
                var bExists = await weixinShareAppRepo.Exists(model.ID, model.MallID);
                if (bExists)
                {
                    return Json(new { success = flag, err = "此商场已存在！" });
                }

                var userID = Identity.CMSUser.ID;
                var userName = Identity.CMSUser.Name;
                await WeixinShareAppBusiness.UpdateOne(model, userID, userName);

                // 调用opservice清除共用微信公众号cache（opservice会在需要时重新从db读取放到cache）
                await Mc.OPService.Client.APIClient.GetInstance.RemoveWeixinShareAppCacheAsync(new OPService.ContractModel.WeixinShareAppCacheRemoveRequest
                {
                    MallID = model.MallID
                });

                flag = true;
                return Json(new { success = flag, err = err });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinShareApp)]
        public async Task<JsonResult> ChangeStatus(long id, long appMallID, OPService.Enum.Status status)
        {
            var flag = false;
            try
            {
                var userID = Identity.CMSUser.ID;
                var userName = Identity.CMSUser.Name;
                if (status == OPService.Enum.Status.Deleted)
                {
                    var model = await weixinShareAppRepo.GetAsync(id);
                    if (model != null)
                    {
                        await WeixinShareAppBusiness.DeleteAsync(id, userID, userName);

                        // 调用opservice清除共用微信公众号cache
                        await Mc.OPService.Client.APIClient.GetInstance.RemoveWeixinShareAppCacheAsync(new OPService.ContractModel.WeixinShareAppCacheRemoveRequest
                        {
                            MallID = model.MallID
                        });
                    }
                }
                flag = true;
                return Json(new { success = flag });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }
    }
}