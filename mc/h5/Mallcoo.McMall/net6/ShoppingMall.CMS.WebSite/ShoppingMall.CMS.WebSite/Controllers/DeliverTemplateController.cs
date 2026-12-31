using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.Entity;
using ShoppingMall.Entity.VersionFunc;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 运费模板
    /// </summary>
    public class DeliverTemplateController : BaseController
    {
        /// <summary>
        /// 运费模板首页
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.DeliverTemplateList)]
        public ActionResult Index()
        {
            var result = CMSAPIClient.GetRegion();
            return View(result.Data);
        }

        /// <summary>
        /// 运行模板新增
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.DeliverTemplateEdit)]
        public ActionResult Add()
        {
            var result = CMSAPIClient.GetRegion();
            return View(result.Data);
        }

        /// <summary>
        /// 运费模板新增
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DeliverTemplateEdit)]
        public ActionResult Add(DeliverAddModel model)
        {
            try
            {
                model.TierType = ViewBag.IsPCL == 1 ? TierType.Public : TierType.Self;

                var entity = model.ToEntity();
                entity.MallID = ViewBag.IsPCL == 1 ? 0 : MallShopClient.GetShopCompact(entity.ShopID).MallID;//公共商品的运费模板没有MallID
                var result = CMSAPIClient._client.Post<DeliverTemplate, Result>(CMSAPIUrlConfig.DeliverTemplate_AddUpdate, entity);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 运费模板查询列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DeliverTemplateList)]
        public ActionResult ListData(DeliverTemplateSearch search)
        {
            try
            {
                search.TierType = ViewBag.IsPCL == 1 ? TierType.Public : TierType.Self;
                search.MallID = this.MallID;
                var result = CMSAPIClient._client.Post<DeliverTemplateSearch, Result<DeliverTemplateDomain>>(CMSAPIUrlConfig.DeliverTemplate_Search, search);
                if (result.Code == CodeEnum.Success)
                {
                    result.Data.Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, result.Data.Count, "deliver.getdelivery({0})");
                    return View(result.Data);
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }


        /// <summary>
        /// 运费模板更新
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DeliverTemplateEdit)]
        public ActionResult Update(long ID)
        {
            var result = CMSAPIClient.GetRegion();
            if (result.Code == CodeEnum.Success)
            {
                var data = new Dictionary<string, string> { { "ID", ID.ToString() }, { "MallID", MallID.ToString() } };
                var result2 = CMSAPIClient._client.Get<Result<DeliverTemplate>>(CMSAPIUrlConfig.DeliverTemplate_Get, data);
                if (result2.Code == CodeEnum.Success)
                {
                    var model = new DeliverUpdateModel();
                    model.RegionDomain = result.Data;
                    model.DeliverTemplate = result2.Data;
                    return View(model);
                }
                else
                {
                    throw result2.Throw();
                }
            }
            else
            {
                throw result.Throw();
            }
        }

        /// <summary>
        /// 运费模板更新
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DeliverTemplateEdit)]
        public ActionResult Update(DeliverAddModel model)
        {
            try
            {
                var entity = model.ToEntity();
                entity.MallID = ViewBag.IsPCL == 1 ? 0 : MallShopClient.GetShopCompact(entity.ShopID).MallID;//公共商品的运费模板没有MallID
                var result = CMSAPIClient._client.Post<DeliverTemplate, Result>(CMSAPIUrlConfig.DeliverTemplate_AddUpdate, entity);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 获取自提配置列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetStorPickUpConfig(long shopID, long mallID)
        {
            var data = new Dictionary<string, string>();
            data.Add("mallID", mallID.ToString());
            data.Add("shopID", shopID.ToString());
            var result = CMSAPIClient._client.Get<Result<List<StorePickUpConfigResponse>>>(CMSAPIUrlConfig.StorePickUpConfig_List, data);
            return Json(result);

        }

        /// <summary>
        /// 保存自提配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SaveStorPickUpConfig(StorePickUpConfigRequest request)
        {
            request.MallID = Identity.MallID;
            request.ShopID = Identity.ShopID;
            request.OperateID = Identity.CMSUser.ID;
            request.Operator = Identity.CMSUser.Name;
            var result = CMSAPIClient._client.Post<StorePickUpConfigRequest, Result>(CMSAPIUrlConfig.StorePickUpConfig_Save, request);
            return Json(result);
        }

        #region 获取自提预约时间配置

        /// <summary>
        /// 获取自提预约时间配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetShopPickUpTimeConfig(GetShopPickUpTimeConfigRequest request)
        {
            var result = CMSAPIClient._client.Post<GetShopPickUpTimeConfigRequest, Result<GetShopPickUpTimeConfigModel>>(CMSAPIUrlConfig.ShopPickUpTimeConfig_GetConfig, request);
            return Json(result);
        }

        /// <summary>
        /// 保存自提预约时间配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult SaveShopPickUpTimeConfig(SaveShopPickUpTimeConfigRequest request)
        {
            var result = CMSAPIClient._client.Post<SaveShopPickUpTimeConfigRequest, Result>(CMSAPIUrlConfig.ShopPickUpTimeConfig_SaveConfig, request);
            return Json(result);
        }

        #endregion

        #region 自提点删除

        /// <summary>
        /// 校验自提点是否有绑定数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ActionResult PickUpConfigIsBind(PickUpConfigIsBindRequest request)
        {
            var result = CMSAPIClient._client.Post<PickUpConfigIsBindRequest, Result<bool>>(CMSAPIUrlConfig.ShopProduct_PickUpConfigIsBind, request);
            return Json(result);
        }

        /// <summary>
        /// 自提点删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ActionResult DelPickUpConfig(DelPickUpConfigRequest request)
        {
            var result = CMSAPIClient._client.Post<DelPickUpConfigRequest, Result>(CMSAPIUrlConfig.StorePickUpConfig_DelPickUpConfig, request);
            return Json(result);
        }

        #endregion

        #region 公共商品库

        /// <summary>
        /// 运费模板首页
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_DeliverTemplateList)]
        public ActionResult PCLIndex()
        {
            var result = CMSAPIClient.GetRegion();
            return View("Index", result.Data);
        }

        /// <summary>
        /// 运行模板新增
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_DeliverTemplateEdit)]
        public ActionResult PCLAdd()
        {
            var result = CMSAPIClient.GetRegion();
            return View("Add", result.Data);
        }

        /// <summary>
        /// 运费模板新增
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_DeliverTemplateEdit)]
        public ActionResult PCLAdd(DeliverAddModel model)
        {
            try
            {
                model.TierType = ViewBag.IsPCL == 1 ? TierType.Public : TierType.Self;

                var entity = model.ToEntity();
                entity.MallID = ViewBag.IsPCL == 1 ? 0 : MallShopClient.GetShopCompact(entity.ShopID).MallID;//公共商品的运费模板没有MallID
                var result = CMSAPIClient._client.Post<DeliverTemplate, Result>(CMSAPIUrlConfig.PCL_DeliverTemplate_AddUpdate, entity);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 运费模板查询列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DeliverTemplateList, PermissionType.PCL_DeliverTemplateList)]
        public ActionResult ListDataPCL(DeliverTemplateSearch search)
        {
            try
            {
                search.TierType = ViewBag.IsPCL == 1 ? TierType.Public : TierType.Self;

                var result = CMSAPIClient._client.Post<DeliverTemplateSearch, Result<DeliverTemplateDomain>>(CMSAPIUrlConfig.PCL_DeliverTemplate_Search, search);
                if (result.Code == CodeEnum.Success)
                {
                    result.Data.Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, result.Data.Count, "deliver.getdelivery({0})");
                    return View("ListData", result.Data);
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }


        /// <summary>
        /// 运费模板更新
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_DeliverTemplateEdit)]
        public ActionResult PCLUpdate(long ID)
        {
            var result = CMSAPIClient.GetRegion();
            if (result.Code == CodeEnum.Success)
            {
                var data = new Dictionary<string, string> { { "ID", ID.ToString() }, { "MallID", MallID.ToString() } };
                var result2 = CMSAPIClient._client.Get<Result<DeliverTemplate>>(CMSAPIUrlConfig.PCL_DeliverTemplate_Get, data);
                if (result2.Code == CodeEnum.Success)
                {
                    var model = new DeliverUpdateModel();
                    model.RegionDomain = result.Data;
                    model.DeliverTemplate = result2.Data;
                    return View("Update", model);
                }
                else
                {
                    throw result2.Throw();
                }
            }
            else
            {
                throw result.Throw();
            }
        }

        /// <summary>
        /// 运费模板更新
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_DeliverTemplateEdit)]
        public ActionResult PCLUpdate(DeliverAddModel model)
        {
            try
            {
                var entity = model.ToEntity();
                var result = CMSAPIClient._client.Post<DeliverTemplate, Result>(CMSAPIUrlConfig.PCL_DeliverTemplate_AddUpdate, entity);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }


        #endregion

        #region 集团层

        /// <summary>
        /// 运费模板首页
        /// </summary>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupFreight)]
        public ActionResult GroupIndex()
        {
            var result = CMSAPIClient.GetRegion();
            return View("Index", result.Data);
        }

        /// <summary>
        /// 运费模板查询列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupFreight)]
        public ActionResult ListDataGroup(DeliverTemplateSearch search)
        {
            try
            {
                search.TierType = TierType.Group;

                var result = CMSAPIClient._client.Post<DeliverTemplateSearch, Result<DeliverTemplateDomain>>(CMSAPIUrlConfig.Group_DeliverTemplate_Search, search);
                if (result.Code == CodeEnum.Success)
                {
                    result.Data.Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, result.Data.Count, "deliver.getdelivery({0})");
                    return View("ListData", result.Data);
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 运行模板新增
        /// </summary>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupFreight)]
        public ActionResult GroupAdd()
        {
            var result = CMSAPIClient.GetRegion();
            return View("Add", result.Data);
        }

        /// <summary>
        /// 运费模板新增
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupFreight)]
        public ActionResult AddForGroup(DeliverAddModel model)
        {
            try
            {
                model.TierType = TierType.Group;

                var entity = model.ToEntity();
                entity.MallID = 0;
                var result = CMSAPIClient._client.Post<DeliverTemplate, Result>(CMSAPIUrlConfig.Group_DeliverTemplate_AddUpdate, entity);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 运费模板更新
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupFreight)]
        public ActionResult UpdateForGroup(DeliverAddModel model)
        {
            try
            {
                var entity = model.ToEntity();
                model.TierType = TierType.Group;
                entity.MallID = 0;//公共商品的运费模板没有MallID
                var result = CMSAPIClient._client.Post<DeliverTemplate, Result>(CMSAPIUrlConfig.Group_DeliverTemplate_AddUpdate, entity);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 运费模板更新
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupFreight)]
        public ActionResult UpdateForGroup(long ID)
        {
            var result = CMSAPIClient.GetRegion();
            if (result.Code == CodeEnum.Success)
            {
                var data = new Dictionary<string, string> { { "ID", ID.ToString() }, { "groupID", GroupID.ToString() } };
                var result2 = CMSAPIClient._client.Get<Result<DeliverTemplate>>(CMSAPIUrlConfig.Group_DeliverTemplate_Get, data);
                if (result2.Code == CodeEnum.Success)
                {
                    var model = new DeliverUpdateModel();
                    model.RegionDomain = result.Data;
                    model.DeliverTemplate = result2.Data;
                    return View("Update", model);
                }
                else
                {
                    throw result2.Throw();
                }
            }
            else
            {
                throw result.Throw();
            }
        }


        /// <summary>
        /// 获取自提预约时间配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckGroup]
        [CheckPermissions(PermissionType.GroupFreight, PermissionType.GroupProduct)]
        public JsonResult GetShopPickUpTimeConfigForGroup(GetShopPickUpTimeConfigRequest request)
        {
            var result = CMSAPIClient._client.Post<GetShopPickUpTimeConfigRequest, Result<GetShopPickUpTimeConfigModel>>(CMSAPIUrlConfig.Group_ShopPickUpTimeConfig_GetConfig, request);
            return Json(result);
        }

        /// <summary>
        /// 保存自提预约时间配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupFreight)]
        public JsonResult SaveShopPickUpTimeConfigForGroup(SaveShopPickUpTimeConfigRequest request)
        {
            var result = CMSAPIClient._client.Post<SaveShopPickUpTimeConfigRequest, Result>(CMSAPIUrlConfig.Group_ShopPickUpTimeConfig_SaveConfig, request);
            return Json(result);
        }

        /// <summary>
        /// 获取自提配置列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [CheckGroup]
        [CheckPermissions(PermissionType.GroupFreight,PermissionType.GroupProduct)]
        public ActionResult GetStorPickUpConfigForGroup(long shopID, long mallID)
        {
            var data = new Dictionary<string, string>();
            data.Add("mallID", mallID.ToString());
            data.Add("shopID", shopID.ToString());
            data.Add("groupID", GroupID.ToString());
            var result = CMSAPIClient._client.Get<Result<List<StorePickUpConfigResponse>>>(CMSAPIUrlConfig.Group_StorePickUpConfig_List, data);
            return Json(result);

        }

        /// <summary>
        /// 保存自提配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupFreight)]
        public ActionResult SaveStorPickUpConfigForGroup(StorePickUpConfigRequest request)
        {
            request.MallID = Identity.MallID;
            request.ShopID = Identity.ShopID;
            request.OperateID = Identity.CMSUser.ID;
            request.Operator = Identity.CMSUser.Name;
            var result = CMSAPIClient._client.Post<StorePickUpConfigRequest, Result>(CMSAPIUrlConfig.Group_StorePickUpConfig_Save, request);
            return Json(result);
        }


        /// <summary>
        /// 校验自提点是否有绑定数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupFreight)]
        public ActionResult PickUpConfigIsBindForGroup(PickUpConfigIsBindRequest request)
        {
            var result = CMSAPIClient._client.Post<PickUpConfigIsBindRequest, Result<bool>>(CMSAPIUrlConfig.Group_ShopProduct_PickUpConfigIsBind, request);
            return Json(result);
        }

        /// <summary>
        /// 自提点删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupFreight)]
        public ActionResult DelPickUpConfigForGroup(DelPickUpConfigRequest request)
        {
            var result = CMSAPIClient._client.Post<DelPickUpConfigRequest, Result>(CMSAPIUrlConfig.Group_StorePickUpConfig_DelPickUpConfig, request);
            return Json(result);
        }


        #endregion
    }
}