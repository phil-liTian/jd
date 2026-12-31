using Mc.Content.Entity;
using Mc.Content.Enum;
using Mc.Content.MP.Business;
using Mc.Content.MP.Repository;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Models;
using Mc.Content.MP.WebSite.Util;
using Mc.Mall.Enum;
using Mc.Mall.SharedRepository;
using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Client.Framing.Impl;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml;
using System.Xml.Serialization;

namespace Mc.Content.MP.WebSite.Controllers
{
    public class ServiceModuleController : BaseController
    {
        #region 基础服务模块
        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ServiceModuleList)]
        public async Task<ActionResult> ServiceModuleList(long mallID)
        {
            var model = new ServiceModuleListModel();
            var Templist = await ServiceModuleBusiness.GetListAsync(45);
            model.ServiceModuleListTemplateVM = Templist.OrderByDescending(x => x.Sort).ToList();
            var list = await ServiceModuleBusiness.GetListAsync(mallID);
            model.ServiceModuleListVM = list.OrderByDescending(x => x.Sort).ToList();
            model.IsAdmin = Identity.CMSUser.IsSupperAdmin;
            return View(model);
        }
        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ServiceModuleEdit)]
        public async Task<ActionResult> ServiceModuleEdit(long? id, long mallID)
        {
            var model = new ServiceModuleModel();
            if (id.HasValue)//编辑
            {
                model.ServiceModuleVM = await ServiceModuleBusiness.GetAsync(id.Value);
            }
            var mall = new MallRepo().Get(mallID);
            if (mall != null && mall.Status == Mall.Enum.Status.Normal)
            {
                model.MallVM = mall;
            }
            List<Mc.Content.Entity.Photo> photoList = await new PhotoRepo().GetListAsync(0, PhotoType.ServicePhoto);
            if (photoList != null)
            {
                model.PhotoListVM = photoList;
            }
            model.IsAdmin = Identity.CMSUser.IsSupperAdmin;
            
            return View(model);
        }

        public async Task<JsonResult> GetMallMapFacility(long mallID)
        {
            var list = await ServiceModuleBusiness.GetFacilityByMallID(mallID: mallID);

            return JsonSuccess(obj:list);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ServiceModuleEdit)]
        public async Task<ActionResult> ServiceItemEidt(long? id, long mallID)
        {
            var model = new ServiceModuleModel();
            if (id.HasValue)//编辑
            {
                model.ServiceModuleVM = await ServiceModuleBusiness.GetAsync(id.Value);
            }
            /*#region 查询商场配置
            try
            {
                var mallConfigResult = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(new Mall.Service.ContractModel.GetMallConfigRequest()
                {
                    MallID = mallID
                });
                if(mallConfigResult != null && mallConfigResult.Code == 1 && mallConfigResult.Data != null)
                {
                    model.IsUseBlockMap = mallConfigResult.Data.IsUseBlockMap;
                }
            }
            catch
            {

            }
            #endregion*/

            #region 判断是否高阶版地图
            try
            {
                var mallConfig = await new SPMallConfigRepo().GetByMallId(mallID);
                model.IsAdvancedMap = mallConfig?.ProductModuleList?
                    .Any(x => x.ModuleCode == "AdvancedMap") == true;
            }
            catch
            {
            }
            #endregion

            #region 查询街区
            try
            {
                var mallRequest = new Mall.Service.ContractModel.GetMallInfoRequest()
                {
                    MallID = mallID
                };
                var mallBlockItemList = new List<MallBlockItem>();
                var mallResult = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(mallRequest);
                if (mallResult != null && mallResult.Code == 1 && mallResult.Data != null)
                {
                    if (mallResult.Data.BlockList != null && mallResult.Data.BlockList.Count > 0)
                    {
                        if (mallResult.Data.BlockList.Exists(x => x.FloorList != null && x.FloorList.Count > 0))
                        {
                            model.IsUseBlockMap= true; // 说明有配置街区，并且存在街区下面有楼层  20240704 调整为“街区楼层配置”处，是否存在街区楼层
                        }

                        foreach (var item in mallResult.Data.BlockList)
                        {
                            var blockItem = new MallBlockItem()
                            {
                                ID = item.ID,
                                Name = item.Name.Replace("'", "").Replace("\"", "").Replace(" ", "").Replace("\r\n", ""),
                                BlockFloorItems = new List<MallFloorItem>()
                            };
                            if (item.FloorList != null && item.FloorList.Count > 0)
                            {
                                foreach (var childItem in item.FloorList)
                                {
                                    blockItem.BlockFloorItems.Add(new MallFloorItem()
                                    {
                                        ID = childItem.ID,
                                        Name = childItem.Name.Replace("'", "").Replace("\"", "").Replace(" ", "").Replace("\r\n", "")
                                    });
                                }
                            }
                            mallBlockItemList.Add(blockItem);
                        }
                    }

                }
                model.BlockItems = mallBlockItemList;
            }
            catch
            {

            }
            #endregion

            #region 查询商场的正常-上架的商户列表数据
            try
            {
                var shopRequest = new Mall.Service.ContractModel.GetShopListRequest() { 
                    MallID = mallID                    
                };
                var shopResult = Mc.Mall.Client.APIClient.GetInstance.GetShopList(shopRequest);
                if(shopResult != null && shopResult.Code == 1 && shopResult.Data != null && shopResult.Data.Count>0)
                {
                    foreach(var item in shopResult.Data)
                    {
                        var shopItem = new ShopItem()
                        {
                            ID = item.ShopID,
                            Name = item.ShopName.Replace("'", "").Replace("\"", "").Replace(" ", "").Replace("\t", "").Replace("\n", ""),
                            IsHasCoordinate = false
                        };
                        if(item.ShopFloorList != null && item.ShopFloorList.Count > 0)
                        {
                            shopItem.IsHasCoordinate = item.ShopFloorList.Exists(x => x.InnerLocationX > 0 && x.InnerLocationY > 0);
                        }
                        model.ShopItems.Add(shopItem);
                    }
                }
            }
            catch
            {

            }
            #endregion

            var mall = new MallRepo().Get(mallID);
            if (mall != null && mall.Status == Mall.Enum.Status.Normal)
            {
                model.MallVM = mall;
                #region 查询楼层
                //FloorList
                if (!model.IsUseBlockMap && mall.FloorList != null && mall.FloorList.Count>0)
                {
                    var floors = new List<MallFloorItem>();
                    foreach(var item in mall.FloorList)
                    {
                        floors.Add(new MallFloorItem()
                        {
                            ID= item.ID,
                            Name = item.Name
                        });
                    }
                    model.FloorItems = floors;
                }
                #endregion
            }
            List<Mc.Content.Entity.Photo> photoList = await new PhotoRepo().GetListAsync(0, PhotoType.ServicePhoto);
            if (photoList != null)
            {
                model.PhotoListVM = photoList;
            }
            model.IsAdmin = Identity.CMSUser.IsSupperAdmin;
            var list = await ServiceModuleBusiness.GetFacilityByMallID(mallID: mallID);
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    model.MallMapFacilityItems.Add(new MallMapFacilityItem(itemKey: item.ClassID, itemValue: item.Name));
                }
            }
            return View(model);
        }

        /// <summary>
        /// 获取编辑数据
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ServiceModuleEdit)]
        public async Task<ActionResult> ServiceModuleEditGetData(long id)
        {
            var model = await ServiceModuleBusiness.GetAsync(id);
            return JsonResult(model);
        }

        /// <summary>
        /// 编辑保存
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ServiceModuleEdit)]
        public async Task<ActionResult> ServiceModuleDoEdit(ServiceModule model)
        {
            bool success = false;
            try
            {
                if (model.ID > 0)
                {
                    var serviceModule = await ServiceModuleBusiness.GetAsync(model.ID);
                    serviceModule.Title = model.Title;
                    serviceModule.TitleImage = model.TitleImage;
                    serviceModule.ListDesc = model.ListDesc;
                    serviceModule.DetailDesc = model.DetailDesc;
                    serviceModule.DetailImage = model.DetailImage;
                    serviceModule.ServiceLineList = model.ServiceLineList;
                    serviceModule.LocationList = model.LocationList;
                    serviceModule.RelatedServiceType = model.RelatedServiceType;
                    serviceModule.RelatedServiceContent = model.RelatedServiceContent;
                    serviceModule.Updator = Identity.CMSUser.Name;
                    serviceModule.UpdatorID = Identity.CMSUser.ID;
                    serviceModule.UpdateTime = DateTime.Now;

                    success = await ServiceModuleBusiness.UpdateAsync(serviceModule);
                }
                else
                {
                    model.Creator = Identity.CMSUser.Name;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.Status = Mall.Enum.Status.Freezed;
                    success = await ServiceModuleBusiness.InsertAsync(model);
                }

                return Json(new { success = success });
            }
            catch (Exception ex)
            {
                return Json(new { success = success, err = ex.Message });
            }
        }

        /// <summary>
        /// 排序保存
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ServiceModuleEdit)]
        public async Task<ActionResult> SaveServiceModuleSort(List<long> ids)
        {
            bool success = false;
            try
            {
                for (int i = 0; i < ids.Count; i++)
                {
                    var serviceModule = await ServiceModuleBusiness.GetAsync(ids[i]);
                    serviceModule.Sort = ids.Count - i;
                    success = await ServiceModuleBusiness.UpdateAsync(serviceModule);
                }

                return Json(new { success = success });
            }
            catch (Exception ex)
            {
                return Json(new { success = success, err = ex.Message });
            }
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ServiceModuleEdit)]
        public async Task<ActionResult> ChangeStatus(long id, Mall.Enum.Status status)
        {
            var flag = false;

            try
            {
                flag = await ServiceModuleBusiness.ChangeStatus(id, status);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 按模板创建保存
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ServiceModuleEdit)]
        public async Task<ActionResult> SaveDataByTemp(List<long> ids,long mallID)
        {
            bool success = false;
            try
            {
                for (int i = 0; i < ids.Count; i++)
                {
                    var model = new ServiceModule();
                    var serviceModule = await ServiceModuleBusiness.GetAsync(ids[i]);
                    model.MallID = mallID;
                    model.Title = serviceModule.Title;
                    model.TitleImage = serviceModule.TitleImage;
                    model.ListDesc = "";
                    model.DetailDesc = serviceModule.ListDesc + serviceModule.DetailDesc;
                    model.RelatedServiceType = serviceModule.RelatedServiceType;
                    model.RelatedServiceContent = serviceModule.RelatedServiceContent;
                    model.Creator = Identity.CMSUser.Name;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.Status = Mall.Enum.Status.Freezed;
                    success = await ServiceModuleBusiness.InsertAsync(model);
                }

                return Json(new { success = success });
            }
            catch (Exception ex)
            {
                return Json(new { success = success, err = ex.Message });
            }
        }
        #endregion

        /// <summary>
        /// 同步落位至高阶地图（空壳，待接入）
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionList.AdvancedMapConfig)]
        public JsonResult SyncToAdvancedMap(long mallID)
        {
            // TODO: 接入高阶地图同步接口
            return Json(new { success = false, mess = "接口待接入" });
        }

        #region add
        [HttpPost]
        [CheckPermission(PermissionList.ServiceModuleAddPhoto)]
        public async Task<JsonResult> SavePhoto(string url, int type = 0, string name = "",string desc = "",int sort = 0)
        {
            if (string.IsNullOrEmpty(url))
            {
                return Json(new { success = false });
            }
            if (type == 0)
            {
                if(!string.IsNullOrEmpty(name) || !string.IsNullOrEmpty(desc)){

                    return Json(new { success = false, mess = "参数错误" }) ;
                }
                var photo = new Entity.Photo();
                photo.Type = PhotoType.ServicePhoto;
                photo.RID = 45;
                photo.Width = 132;
                photo.Height = 132;
                photo.Status = Status.Normal;
                photo.Url = url;
                photo.CreateTime = DateTime.Now;
                await new PhotoRepo().InsertAsync(photo);
                return Json(new { success = true, mess = $"{Identity.CMSUser.Name}【{Identity.CMSUser.ID}】", da = $"当前：{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}" });
            }
            else
            {
                var serviceModule = new ServiceModule() { 
                    Title = name,
                    TitleImage = url,
                    ListDesc = "",
                    DetailDesc = desc,
                    DetailImage = "",
                    RelatedServiceType = RelateServiceType.Text,
                    RelatedServiceContent = "",
                    Status = Status.Normal,
                    MallID = 45l,
                    Sort = sort,
                    CreatorID = 0,
                    CreateTime = DateTime.Now,
                    UpdatorID = 0,
                    UpdateTime = DateTime.Now

                };
                await ServiceModuleBusiness.InsertAsync(serviceModule);
                return Json(new { success = true, mess = $"{Identity.CMSUser.Name}【{Identity.CMSUser.ID}】" });
            }
        }


        [HttpPost]
        [CheckPermission(PermissionList.ServiceModuleAddPhoto)]
        public async Task<JsonResult> UpdateSort(long id,int sort,string name="")
        {
            await ServiceModuleBusiness.ChangeSort(id: id, sort: sort,name:name);
            return Json(new { success = true, mess = $"{Identity.CMSUser.Name}【{Identity.CMSUser.ID}】" });
        }
        /// <summary>
        /// 删除之前模板
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ServiceModuleAddPhoto)]
        public async Task<JsonResult> UpdateStatus(long id)
        {
            await ServiceModuleBusiness.ChangeStatus(id: id,status: Status.Deleted);
            return Json(new { success = true,mess=$"{Identity.CMSUser.Name}【{Identity.CMSUser.ID}】" });
        }
        #endregion




    }

}