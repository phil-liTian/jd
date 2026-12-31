using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Mc.Custom.MP.WebSite.Util;
using Mc.Custom.MP.Business;
using Mc.Custom.Entity.MallExtentionConfig;
using System.Threading.Tasks;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.Common;
using Newtonsoft.Json;
using Mc.Custom.MP.WebSite.Models.MallExtentionConfig;
using Mc.Custom.Extensions;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 商场扩展信息配置
    /// </summary>
    public class MallExtentionConfigController : BaseController
    {

        [CheckPermission(PermissionList.MallExtentionConfigList)]
        public async Task<ActionResult> List(long? mallID)
        {
            var mallids = new List<long>();
            if (mallID.HasValue && mallID.Value > 0)
            {
                mallids.Add(mallID.Value);
                if (!CheckMallPermission(mallID))
                    CommonBLL.GotoError();
            }
            ViewBag.MallList = await CommonCacheUtil.GetMallList(mallids);
            return View();
        }

        public async Task<PartialViewResult> ListView(long? mallID, string keyword, string jsFunc = "List.getList", int pageSize = 10, int pageIndex = 1)
        {
            if (mallID.HasValue && mallID.Value > 0)
            {
                if (!CheckMallPermission(mallID))
                    CommonBLL.GotoError();
            }
            var tuple = await MallExtentionConfigBusiness.GetList(mallID, keyword, pageSize, pageIndex);
            ViewBag.Pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            return PartialView(tuple.Item1);
        }

        [CheckPermission(PermissionList.MallExtentionConfigEdit)]
        public async Task<ActionResult> Edit(long? mallID, string ID)
        {
            var mallids = new List<long>();
            if (mallID.HasValue && mallID.Value > 0)
            {
                mallids.Add(mallID.Value);
                ViewBag.ConfigList = await MallExtentionConfigBusiness.GetListByMallID(mallID.Value);
            }
            ViewBag.MallList = await CommonCacheUtil.GetMallList(mallids);
            return View();
        }
        [CheckPermission(PermissionList.MallExtentionConfigEdit)]
        public async Task<ActionResult> EditV2(long? mallID)
        {
            if (!CheckMallPermission(mallID))
            {
                CommonBLL.GotoError();
            }
            var mallids = new List<long>();
            if (mallID.HasValue && mallID.Value > 0)
            {
                mallids.Add(mallID.Value);
                ViewBag.ConfigList = await MallExtentionConfigBusiness.GetListByMallID(mallID.Value);
            }
            return View();
        }

        [CheckPermission(PermissionList.MallExtentionConfigDelete)]
        public async Task<JsonResult> DeleteConfig(string ID)
        {
            // 检查是否存在
            var model = await MallExtentionConfigBusiness.GetMallExtentionConfig(ID);
            if (model == null)
            {
                return JsonResult(new { success = false, message = "删除的信息不存在" });
            }

            model.Status = Mall.Enum.Status.Normal;
            model.UpdatorID = Identity.CMSUser.ID;
            model.Updator = Identity.CMSUser.Name;
            model.UpdateTime = DateTime.Now;
            await MallExtentionConfigBusiness.RmoveConfig(model);
            return JsonResult(new { success = true });
        }

        [ValidateInput(false)]
        public async Task<JsonResult> Save(string postData)
        {
            try
            {

                var extConfigList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<MallExtentionConfig>>(postData);
                // 校验Key是否已存在
                var isExist = await MallExtentionConfigBusiness.IsExistConfigKey(extConfigList[0].MallID, extConfigList.Where(e => string.IsNullOrEmpty(e.ID)).Select(e => e.ConfigKey).ToList());
                if (isExist)
                {
                    return JsonResult(new { success = false, message = "存在相同的配置项名称,请检查" });
                }
                // 删除
                await MallExtentionConfigBusiness.RemoveConfigList(extConfigList[0].MallID, Identity.CMSUser.ID, Identity.CMSUser.Name, extConfigList.Where(e => !string.IsNullOrEmpty(e.ID)).Select(e => e.ID).ToList());
                foreach (var extConfig in extConfigList)
                {
                    // 新增
                    extConfig.Status = Mall.Enum.Status.Normal;
                    extConfig.UpdatorID = Identity.CMSUser.ID;
                    extConfig.Updator = Identity.CMSUser.Name;
                    extConfig.UpdateTime = DateTime.Now;
                    if (string.IsNullOrEmpty(extConfig.ID))
                    {
                        extConfig.CreatorID = Identity.CMSUser.ID;
                        extConfig.Creator = Identity.CMSUser.Name;
                        extConfig.CreateTime = DateTime.Now;
                        await MallExtentionConfigBusiness.AddConfig(extConfig);
                    }
                    else
                    {
                        // 编辑
                        await MallExtentionConfigBusiness.UpdateConfig(extConfig);
                    }
                }
                return JsonResult(new { success = true });
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, message = ex.ToString() });
            }

        }
        [ValidateInput(false)]
        public async Task<JsonResult> SaveOne(MallExtentionConfig config)
        {
            try
            {
                if (string.IsNullOrEmpty(config.ID))
                {
                    // 校验Key是否已存在
                    var isExist = await MallExtentionConfigBusiness.IsExistConfigKey(config.MallID, new List<string> { config.ConfigKey });
                    if (isExist)
                    {
                        return JsonResult(new { success = false, message = "存在相同的配置项名称,请检查" });
                    }
                }
                config.Status = Mall.Enum.Status.Normal;
                config.UpdatorID = Identity.CMSUser.ID;
                config.Updator = Identity.CMSUser.Name;
                config.UpdateTime = DateTime.Now;
                if (string.IsNullOrEmpty(config.ID))
                {
                    config.CreatorID = Identity.CMSUser.ID;
                    config.Creator = Identity.CMSUser.Name;
                    config.CreateTime = DateTime.Now;
                    await MallExtentionConfigBusiness.AddConfig(config);
                }
                else
                {
                    // 编辑
                    await MallExtentionConfigBusiness.UpdateConfig(config, true, true);
                }
                return JsonResult(new { success = true, data = config });
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, data = config, message = ex.ToString() });
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallExtentionConfigClone)]
        public async Task<ActionResult> Clone()
        {
            ViewBag.MallList = await CommonCacheUtil.GetMallList(null);
            return View();
        }

        [CheckPermission(PermissionList.MallExtentionConfigClone)]
        [HttpPost]
        public async Task<JsonResult> CloneConfig(MallExtentionConfigCloneRequest request)
        {
            if (request.MallID == 0)
            {
                return Json(new { m = 0, e = "请选择商场" });
            }
            if (string.IsNullOrEmpty(request.Keyword))
            {
                return Json(new { m = 0, e = "请输入关键key" });
            }
            if (string.IsNullOrEmpty(request.ToMid))
            {
                return Json(new { m = 0, e = "请输入待克隆的商场" });
            }
            List<string> keys = request.Keyword.Split(',').DistinctBy(s => s).ToList();
            List<long> mallIDs = request.ToMid.Split(',').Select(s => s.ToLong()).DistinctBy(s => s).ToList();
            var tuple = await MallExtentionConfigBusiness.CloneConfig(request.MallID, keys, mallIDs, Identity.CMSUser.Name, Identity.CMSUser.ID);
            return Json(new { m = tuple.Item1 ? 1 : 0, e = tuple.Item2 });
        }

    }
}