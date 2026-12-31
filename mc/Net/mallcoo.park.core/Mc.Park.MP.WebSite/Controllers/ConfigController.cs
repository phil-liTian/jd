//using Mc.Mall.SharedRepository;
using Mc.MPUserIdentity.Enum;
using Mc.Park.BaseRepository;
using Mc.Park.Enum;
using Mc.Park.MP.WebSite.Filters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using MongoDB.Bson;
using Mc.Park.MP.Repository;
using Mc.Mall.Service.ContractModel;
using MongoDB.Driver;
using Mc.Park.Entity;
using Microsoft.AspNetCore.Mvc;
using Mc.Park.MP.WebSite.Filter;
using Mc.Park.MP.WebSite.Util;

namespace Mc.Park.MP.WebSite.Controllers
{
    public class ConfigController : BaseController
    {
        //private static MallRepo mallRepo = RepositoryContainer.Resolve<MallRepo>();
        private static InterfaceConfigRepo configRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        private static VerSionConfigRepo verSionConfigRepo = RepositoryContainer.Resolve<VerSionConfigRepo>();
        private static ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
        /// <summary>
        /// 商场版本配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ConfigEdit)]
        [MallPermission]
        public async Task<ActionResult> VerSionEdit()
        {
            var verSionConfig = await verSionConfigRepo.GetAsync(x => x.MallID == Identity.MallID);
            if (verSionConfig == null) verSionConfig = new Entity.VerSionConfig(Identity.MallID);

            ViewBag.VerSionConfig = verSionConfig;
            return View();
        }

        /// <summary>
        /// 编辑商场版本配置
        /// </summary>
        /// <param name="verSion"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ConfigEdit)]
        [HttpPost]
        [MallPermission]
        public async Task<ActionResult> DoVerSionEdit(long mallID, VerSionNumber verSion, bool openEs)
        {
            var flag = true;
            VerSionNumber oldVerSion = VerSionNumber.VerSion_2;
            try
            {
                var verSionConfig = await verSionConfigRepo.GetAsync(x => x.MallID == mallID);
                if (verSionConfig == null)
                {
                    oldVerSion= VerSionNumber.VerSion_2;
                    await verSionConfigRepo.InsertAsync(new Entity.VerSionConfig(Identity.MallID, verSion, Identity.CMSUser.Name, Identity.CMSUser.ID, openEs));
                }
                else
                {
                    oldVerSion = verSionConfig.VerSion ;
                    var model = await verSionConfigRepo.FindOneAndUpdateAsync(x => x.ID == verSionConfig.ID && x.MallID == mallID, x => 
                    x.Set(m => m.VerSion, verSion)
                    .Set(m => m.OpenEs, openEs)
                    );
                    if (model == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = Util.CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                }

                //统一替换ButtonUrl
                var parklist =await parkRepo.GetListAsync(x => x.MallID == Identity.MallID && x.Status == Enum.Status.Normal);
                foreach (var item in parklist)
                {
                    if (item.ParkingButtonList != null && item.ParkingButtonList.Count > 0)
                    {
                        if (oldVerSion != verSion)
                        {
                            //去掉3.0到2.0的URL变化
                            if (verSion == VerSionNumber.VerSion_3)
                            {
                                item.ParkingButtonList.ForEach(x => x.ButtonUrl = x.ButtonUrl.Replace("mallcoo.cn/a/park/", "mallcoo.cn/a/parking/"));
                            }
                            await parkRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, item);
                        }
                    }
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
        /// 接口配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ConfigEdit)]
        [MallPermission]
        public async Task<ActionResult> Edit(long pid =0)
        {
            var parkList = await parkRepo.GetListAsync(x => x.MallID == Identity.MallID && x.Status == Enum.Status.Normal);
            if (!parkList.Exists(x => x.ID == pid))
            {
                pid = 0;
            }
            var config = await configRepo.GetAsync(x => x.MallID == Identity.MallID && x.PID == pid);
            if (config == null) config = new Entity.InterfaceConfig(Identity.MallID);
            if (config.FuseConfig == null)
            {
                config.FuseConfig = new Entity.FuseConfig(60, 10, config.NotifyPerson);
            }

            ViewBag.parkList = parkList;
            ViewBag.Config = config;
            ViewBag.pid = pid;
            return View();
        }

        /// <summary>
        /// 更新所有的接口配置的PID=0，相当于全局配置
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> UpdateInterfaceConfig()
        {
            await configRepo.UpdateManyAsync(x => x.MallID > 0, x => x.Set(u => u.PID, 0).Set(u => u.UpdateTime, DateTime.Now));
            return Json(new { success = false });
        }
        /// <summary>
        /// 接口配置修改
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ConfigEdit)]
        [HttpPost]
        public async Task<JsonResult> DoEdit(string formData)
        {
            var flag = true;
            //try
            //{
            if (!string.IsNullOrEmpty(formData))
            {
                var config = JsonConvert.DeserializeObject<Entity.InterfaceConfig>(HttpUtility.UrlDecode(formData), settings);
                config.FuseConfig.NotifyPerson = config.FuseConfig.NotifyPerson.Replace("，", ",");
                //var mall = mallRepo.Get(Identity.MallID);
                //config.MallName = mall != null ? mall.Name : "";
                if (config != null && string.IsNullOrEmpty(config.AssemblyName.Trim()))
                {
                    return Json(new { success = false, err = "请把配置填写完整再保存！" });
                }
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(config.MallID, Identity.CMSUser))
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }
                var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new GetMallInfoRequest() { MallID = config.MallID });
                config.MallName = mall.Code == 1 && mall.Data != null ? mall.Data.MallName : "";

                if (!string.IsNullOrWhiteSpace(config.ID))//编辑
                {
                    var oldConfig = await configRepo.GetAsync(x => x.ID == config.ID && x.MallID == config.MallID);
                    if (oldConfig == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    config.UpdateTime = DateTime.Now;
                    config.UpdatorID = Identity.CMSUser.ID;
                    config.Updator = Identity.CMSUser.Name;
                    await configRepo.UpdateAsync(config.ID, config, oldConfig.ToBsonDocument());
                }
                else//新增
                {
                    config.CreateTime = DateTime.Now;
                    config.CreatorID = Identity.CMSUser.ID;
                    config.Creator = Identity.CMSUser.Name;
                    await configRepo.InsertAsync(config);
                }
            }
            //}
            //catch (Exception ex)
            //{
            //    return Json(new
            //    {
            //        success = !flag,
            //        err = ex.Message
            //    });
            //}
            return Json(new { success = flag });
        }

        /// <summary>
        /// 接口配置修改
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ConfigEdit)]
        [HttpPost]
        [MallPermission]
        public async Task<JsonResult> DoClone(long mallID, long mapMallID, long pid, string mapMallIDStr)
        {
            var flag = true;
            try
            {
                var mapConfig = await configRepo.GetAsync(x => x.MallID == mapMallID);
                // 兼容可以复制某单独车场配置，mapMallID的结构为 mallid,parkid
                long mapPid = 0;
                if (!string.IsNullOrWhiteSpace(mapMallIDStr) && mapMallIDStr.Contains(','))
                {
                    mapMallID = long.Parse(mapMallIDStr.Split(',')[0]);
                    mapPid = long.Parse(mapMallIDStr.Split(',')[1]);
                    mapConfig = await configRepo.GetAsync(x => x.MallID == mapMallID && x.PID == mapPid);
                }
                if (mapConfig == null || string.IsNullOrWhiteSpace(mapConfig.AssemblyName))
                {
                    return Json(new { success = false, err = mapMallID.ToString() + "商场配置不完整，克隆失败！" });
                }
                var parklist = await parkRepo.GetListAsync(x => x.MallID == mallID);
                if (pid != 0 && (parklist == null || !parklist.Exists(x => x.ID == pid)))
                {
                    return Json(new { success = false, err = "当前页面的PID有误，请点击菜单的【接口配置】重新进入页面！" });
                }
                var config = await configRepo.GetAsync(x => x.MallID == mallID && x.PID == pid);
                //var mall = mallRepo.Get(Identity.MallID);
                var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new GetMallInfoRequest() { MallID = mallID });

                mapConfig.ID = null;
                mapConfig.MappingMallID = 0;
                mapConfig.MallID = mallID;
                mapConfig.PID = pid;
                mapConfig.MallName = mall.Code == 1 && mall.Data != null ? mall.Data.MallName : "";
                mapConfig.CreateTime = DateTime.Now;
                mapConfig.CreatorID = Identity.CMSUser.ID;
                mapConfig.Creator = Identity.CMSUser.Name;
                mapConfig.UpdateTime = DateTime.Now;
                mapConfig.UpdatorID = Identity.CMSUser.ID;
                mapConfig.Updator = Identity.CMSUser.Name;

                if (config != null)
                {
                    await configRepo.UpdateAsync(config.ID, mapConfig, config.ToBsonDocument());
                }
                else
                {
                    await configRepo.InsertAsync(mapConfig);
                }

                //如果Pid=0的没有配置，顺便也得Pid=0的也配置上去
                var config0 = await configRepo.GetAsync(x => x.MallID == mallID && x.PID == 0);

                if (config0 != null && string.IsNullOrWhiteSpace(config0.AssemblyName))
                {
                    mapConfig.PID = 0;
                    await configRepo.UpdateAsync(config0.ID, mapConfig, config0.ToBsonDocument());
                }
                if (config0 == null)
                {
                    mapConfig.PID = 0;
                    await configRepo.InsertAsync(mapConfig);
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
        /// 更新服务名称
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ConfigEdit)]
        [HttpPost]
        public async Task<JsonResult> UpdateAssemblyName()
        {
            var flag = true;
            try
            {
                var config = await configRepo.GetAsync(x => x.MallID == Identity.MallID);
                if(config.AssemblyName.Contains("."))
                {
                    config.AssemblyName = config.AssemblyName.Substring(0,config.AssemblyName.IndexOf('.')) + $".Update{DateTime.Now.ToString("yyyyMMdd")}";
                }
                else
                {
                    config.AssemblyName = config.AssemblyName + $".Update{DateTime.Now.ToString("yyyyMMdd")}";
                }
                await configRepo.UpdateAsync(config.ID, config, config.ToBsonDocument());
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

        private static AliMYMallIDSetsRepo aliMYMallIDSetsRepo = RepositoryContainer.Resolve<AliMYMallIDSetsRepo>();

        /// <summary>
        /// 阿里蚂蚁森林mallid设置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActionResult> AliMYMallIDSet(string id)
        {
            AliMYMallIDSets model = new AliMYMallIDSets();
            if (!string.IsNullOrWhiteSpace(id))
            {
                model = await aliMYMallIDSetsRepo.GetAsync(x => x.ID == id);
            }
            else
            {
                var list = await aliMYMallIDSetsRepo.GetListAsync();
                model = list.FirstOrDefault();
            }
            if (model == null)
            {
                model = new AliMYMallIDSets()
                { MallIDList = new List<long>() };
            }
            ViewBag.model = model;
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> AliMYMallIDSetSave(AliMYMallIDSets model)
        {
            var flag = false;

            try
            {
                if (!string.IsNullOrWhiteSpace(model.ID))
                {
                    var entity = await aliMYMallIDSetsRepo.GetAsync(x => x.ID == model.ID);
                    if (entity != null)
                    {
                        await aliMYMallIDSetsRepo.FindOneAndUpdateAsync(x => x.ID == model.ID, x => x.Set(m => m.MallIDList, model.MallIDList).Set(m => m.UpdateTime, DateTime.Now));
                    }
                }
                else
                {
                    AliMYMallIDSets info = new AliMYMallIDSets();
                    info.MallIDList = model.MallIDList;
                    await aliMYMallIDSetsRepo.InsertAsync(info);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }


        #region ES配置全局编辑

        public static async Task<bool> getGlobalESOpenStatus()
        {
            long mallID = 0;
            var verSionConfig = await verSionConfigRepo.GetAsync(x => x.MallID == mallID);
            return verSionConfig != null && verSionConfig.OpenEs;
        }

        [CheckPermission(ParkPermission.ConfigEdit)]
        public async Task<ActionResult> VerSionESEdit()
        {
            long mallID = 0;
            var verSionConfig = await verSionConfigRepo.GetAsync(x => x.MallID == mallID);
            if (verSionConfig == null) verSionConfig = new Entity.VerSionConfig(mallID);
            ViewBag.VerSionConfig = verSionConfig;
            return View();
        }

        [CheckPermission(ParkPermission.ConfigEdit)]
        [HttpPost]
        public async Task<ActionResult> DoVerSionESEdit(bool openEs)
        {
            var flag = true;
            long mallID = 0;
            VerSionNumber verSion = VerSionNumber.VerSion_3;
            try
            {
                var verSionConfig = await verSionConfigRepo.GetAsync(x => x.MallID == mallID);
                if (verSionConfig == null)
                {
                    await verSionConfigRepo.InsertAsync(new Entity.VerSionConfig(Identity.MallID, verSion, Identity.CMSUser.Name, Identity.CMSUser.ID, openEs));
                }
                else
                {
                    await verSionConfigRepo.FindOneAndUpdateAsync(x => x.ID == verSionConfig.ID, x =>x.Set(m => m.OpenEs, openEs));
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

        #endregion
    }
}