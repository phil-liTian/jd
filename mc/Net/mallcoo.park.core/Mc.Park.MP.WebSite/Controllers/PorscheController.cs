using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.MP.Repository;
using Mc.Park.MP.Repository.dingzhi;
using Mc.Park.MP.WebSite.Filter;
using Mc.Park.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using static Mc.Park.Entity.DZCommonRightSet;

namespace Mc.Park.MP.WebSite.Controllers
{
    public class PorscheController : BaseController
    {
        private static ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
        private static PorscheBaseSetsRepo porscheBaseSetsRepo = RepositoryContainer.Resolve<PorscheBaseSetsRepo>();
        private static PorscheFeeSetsRepo porscheFeeSetsRepo = RepositoryContainer.Resolve<PorscheFeeSetsRepo>();

        /// <summary>
        /// 基础信息
        /// </summary>
        /// <returns></returns>
        [MallPermission]
        public async Task<ActionResult> Index()
        {
            PorscheBaseSets entity = new PorscheBaseSets()
            {
                MallID = Identity.MallID,
                PBParkMapping = new List<PBParkMapping>()
            };
            var parkList = await parkRepo.GetList(Identity.MallID, null, null, Enum.Status.Normal, "", 1, 1000);
            if (parkList?.Count > 0)
            {
                var baseInfo = await porscheBaseSetsRepo.GetAsync(x => x.MallID == Identity.MallID);
                List<PBParkMapping> list = new List<PBParkMapping>();
                if (baseInfo != null)
                {
                    entity.ID = baseInfo.ID;
                    list = baseInfo.PBParkMapping;
                }

                foreach(var item in parkList)
                {
                    var model = list.FirstOrDefault(x => x.MCPID == item.ID);
                    if (model == null)
                    {
                        entity.PBParkMapping.Add(new PBParkMapping()
                        {
                            MCPID = item.ID,
                            MCPName = item.ParkName,
                            MCAddress = item.Address,
                            ThirdParkId = item.ID.ToString()
                        });
                    }
                    else
                    {
                        entity.PBParkMapping.Add(model);
                    }
                }
            }
            ViewBag.entity = entity;
            return View();
        }

        /// <summary>
        /// 基础信息保存
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> BaseInfoSave(string formData)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Entity.dingzhi.PorscheBaseSets>(formData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    #region
                    if (!string.IsNullOrWhiteSpace(model.ID))//编辑
                    {
                       var modelT = await porscheBaseSetsRepo.FindOneAndUpdateAsync(x => x.ID == model.ID && x.MallID == model.MallID, x => x.Set(m => m.PBParkMapping, model.PBParkMapping)
                        .Set(m => m.UpdateTime, DateTime.Now).Set(m => m.UpdatorID, Identity.CMSUser.ID).Set(m => m.Updator, Identity.CMSUser.Name));
                        if (modelT == null)
                        {
                            return Json(new
                            {
                                success = false,
                                err = CommonBLL.GetErrorMallIDRoleText()
                            });
                        }
                    }
                    else//新增
                    {
                        var entity = await porscheBaseSetsRepo.GetAsync(x => x.MallID == model.MallID);
                        if (entity != null)
                        {
                            return Json(new { success = !flag, err = "已经存在，不能重复添加" });
                        }
                        model.UpdateTime = DateTime.Now;
                        model.UpdatorID = Identity.CMSUser.ID;
                        model.Updator = Identity.CMSUser.Name;
                        await porscheBaseSetsRepo.InsertAsync(model);
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = !flag,
                    err = ex.Message
                });
            }
            return Json(new { success = flag });
        }

        /// <summary>
        /// 费用
        /// </summary>
        /// <returns></returns>
        [MallPermission]
        public async Task<ActionResult> FeeSets()
        {
            PorscheFeeSets entity = new PorscheFeeSets()
            {
                MallID = Identity.MallID,
                PorscheFeeMapping = new List<PorscheFeeMapping>()
            };
            var parkList = await parkRepo.GetList(Identity.MallID, null, null,Enum.Status.Normal, "", 1, 1000);
            if (parkList?.Count > 0)
            {
                var baseInfo = await porscheFeeSetsRepo.GetAsync(x => x.MallID == Identity.MallID);
                List<PorscheFeeMapping> list = new List<PorscheFeeMapping>();
                if (baseInfo != null)
                {
                    entity.ID = baseInfo.ID;
                    list = baseInfo.PorscheFeeMapping;
                }

                foreach (var item in parkList)
                {
                    var model = list.FirstOrDefault(x => x.MCPID == item.ID);
                    if (model == null)
                    {
                        entity.PorscheFeeMapping.Add(new PorscheFeeMapping()
                        {
                            MCPID = item.ID,
                            MCPName = item.ParkName,
                            IsOpen = false,
                            ParkMunite = 0,
                            Amount = 0,
                        });
                    }
                    else
                    {
                        model.MCPName = item.ParkName;
                        entity.PorscheFeeMapping.Add(model);
                    }
                }
            }
            ViewBag.entity = entity;
            return View();
        }

        /// <summary>
        ///  费用
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> FeeSetsInfoSave(string formData)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Entity.dingzhi.PorscheFeeSets>(formData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    #region
                    if (!string.IsNullOrWhiteSpace(model.ID))//编辑
                    {
                        var modelT = await porscheFeeSetsRepo.FindOneAndUpdateAsync(x => x.ID == model.ID && x.MallID == model.MallID, x => x.Set(m => m.PorscheFeeMapping, model.PorscheFeeMapping)
                        .Set(m => m.UpdateTime, DateTime.Now).Set(m => m.UpdatorID, Identity.CMSUser.ID).Set(m => m.Updator, Identity.CMSUser.Name));
                        if (modelT == null)
                        {
                            return Json(new
                            {
                                success = false,
                                err = CommonBLL.GetErrorMallIDRoleText()
                            });
                        }
                    }
                    else//新增
                    {
                        var entity = await porscheFeeSetsRepo.GetAsync(x => x.MallID == model.MallID);
                        if (entity != null)
                        {
                            return Json(new { success = !flag, err = "已经存在，不能重复添加" });
                        }
                        model.UpdateTime = DateTime.Now;
                        model.UpdatorID = Identity.CMSUser.ID;
                        model.Updator = Identity.CMSUser.Name;
                        await porscheFeeSetsRepo.InsertAsync(model);
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = !flag,
                    err = ex.Message
                });
            }
            return Json(new { success = flag });
        }
    }
}