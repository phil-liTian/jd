using Mallcoo.PMS.Client;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Config;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.CMS.WebSite.Service;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 商户配置信息 控制器
    /// </summary>
    public class ShopConfigController : BaseController
    {
        #region 商户列表管理
        /// <summary>
        /// 商户列表页面
        /// </summary>
        /// <returns></returns>
        [CheckMaintBatch(ProdCode, TiktokProdCode)]
        [CheckPermission(PermissionType.ShopShowList)]
        public ActionResult ShopList()
        {
            #region 获取商场关于商户显示的配置
            var getMallConfigUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, MallID);
            var getmallConfigResult = CMSAPIClient._client.Get<Result<MallConfig>>(getMallConfigUrl);
            ViewBag.MallConfig = getmallConfigResult.Data;
            #endregion
            //ViewBag.MaintDesc = GetMallMaint(MallID, ProdCode);

            //获取其对应的商场抽佣账号数据集合
            GetSharePayAccountForDDLRequest sharePayAccountRequest = new GetSharePayAccountForDDLRequest()
            {
                MallID = MallID
            };

            List<GetSharePayAccountForDDLModel> sharePayModelList = CMSAPIClient._client.Post<GetSharePayAccountForDDLRequest, Result<List<GetSharePayAccountForDDLModel>>>(CMSAPIUrlConfig.ShopConfig_GetSharePayAccountForDDL, sharePayAccountRequest).Data;
            if (sharePayModelList == null)
            {
                sharePayModelList = new List<GetSharePayAccountForDDLModel>();
            }
            ViewBag.SharePayAccountList = sharePayModelList;
         
            return View();
        }

        /// <summary>
        /// 商品列表页面表格
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopShowList)]
        public ActionResult ShopListPage(ShopShowConfigSearch search)
        {
            try
            {
                //获取商场下使用积分商城的商户及其配置的商户展示配置信息列表
                var getShowShopListResult = CMSAPIClient._client.Post<ShopShowConfigSearch, Result<ShopShowConfigModel>>(CMSAPIUrlConfig.ShopConfig_GetShowListByMallID, search);
                if (getShowShopListResult.Code == CodeEnum.Success
                    && getShowShopListResult.Data.ShopShowListModelList != null && getShowShopListResult.Data.ShopShowListModelList.Count > 0)
                {
                    getShowShopListResult.Data.Page = new Pager().GetJumperPageForAjax(search.PageIndex, search.PageSize, (int)getShowShopListResult.Data.Count, "shoplist.getShowShopList({0})", "shoplist.listPageChange(this)", new List<int>() { 20, 50, 80 });
                }

                #region 获取商场关于商户显示的配置
                var getMallConfigUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, MallID);
                var getmallConfigResult = CMSAPIClient._client.Get<Result<MallConfig>>(getMallConfigUrl);
                ViewBag.MallConfig = getmallConfigResult.Data;
                #endregion

                //ViewBag.IsBookTiktokMaint = IsBookMallMaint(MallID, TiktokProdCode);

                return View(getShowShopListResult.Data);
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }


        /// <summary>
        /// 商户展示配置修改
        /// </summary>
        /// <param name="ID">主键ID</param>
        /// <param name="status">状态</param>
        /// <returns></returns>
        [IgnoreCheckMall]
        [CheckPermission(PermissionType.ShopShowList)]
        public ActionResult UpdateShopShow(ShopShowConfigUpdateModel request)
        {
            var result = CMSAPIClient._client.Post<ShopShowConfigUpdateModel, Result>(CMSAPIUrlConfig.ShopConfig_AddOrUpdateShopShow, request);

            return Json(result);
        }

        /// <summary>
        /// 修改商户首页展示配置信息
        /// </summary>
        /// <param name="request">接口DTO</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopShowList)]
        public ActionResult UpdateShopShowSetting(UpdateShopShowSettingModel request)
        {
            var result = CMSAPIClient._client.Post<UpdateShopShowSettingModel, Result>(CMSAPIUrlConfig.MallConfig_UpdateShopShowSetting, request);

            return Json(result);
        }

        /// <summary>
        /// 修改商场抽佣比例
        /// </summary>
        /// <param name="mallBrokerageScale"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopShowList)]
        public ActionResult UpdateMallBrokerageScale(UpdateMallBrokerageScaleModel request)
        {
            var result = CMSAPIClient._client.Post<UpdateMallBrokerageScaleModel, Result>(CMSAPIUrlConfig.ShopConfig_UpdateMallBrokerageScale, request);
            return Json(result);
        }

        #endregion

        #region 商户营销活动配置

        #region 商户营销活动配置信息查看及编辑页面
        /// <summary>
        /// 商户营销活动配置信息查看及编辑页面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopMarketingConfig_List)]
        public ActionResult Index()
        {
            //获取所有的会员卡级配置（包括付费会员）
            ViewBag.cardLevelModel = MallCardService.GetInstance.GetCardLevelByMallID(MallID);

            #region 获取商场已配置过的会员卡等级折扣率信息
            var data = new Dictionary<string, string>
            {
                { "mallID", MallID.ToString() },
                { "shopID", ShopID.ToString() }
            };
            var result = CMSAPIClient._client.Get<Result<ShopMarketingConfig>>(CMSAPIUrlConfig.ShopConfig_GetByShopID, data);
            ShopMarketingConfig smConfig = result.Data;
            if (smConfig == null) { smConfig = new ShopMarketingConfig(); }
            if (smConfig.CardLevelDRConfigList == null) { smConfig.CardLevelDRConfigList = new List<CardLevelDRConfig>(); }
            #endregion

            return View(smConfig);
        }
        #endregion

        #region 商户营销活动配置信息编辑保存
        /// <summary>
        /// 商户营销活动配置信息编辑保存
        /// </summary>
        /// <param name="shopConfigModel">页面编辑数据DTO</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopMarketingConfig_Update)]
        [HttpPost]
        public ActionResult AddOrUpdate(ShopConfigUpdateModel shopConfigModel)
        {
            try
            {
                var result = CMSAPIClient._client.Post<ShopConfigUpdateModel, Result>(CMSAPIUrlConfig.ShopConfig_AddOrUpdate, shopConfigModel);
                if (result.Code != CodeEnum.Success)
                {
                    throw result.Throw();
                }
                else
                {
                    return Json(new { });
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }
        #endregion

        #endregion

        #region 分账比例配置

        [CheckPermission(PermissionType.RebateConfig)]
        public ActionResult UpdateRebateConfig(long mallID, long shopID)
        {
            ViewBag.MallID = mallID;
            ViewBag.ShopID = shopID;
            return View();
        }

        /// <summary>
        /// 获取分账比例数据
        /// </summary>
        /// <param name="shopID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.RebateConfig)]
        [HttpPost]
        public JsonResult GetRebateConfig(long mallID, long shopID)
        {
            var api = string.Format(CMSAPIUrlConfig.RebateConfig_Get, mallID, shopID);
            var result = CMSAPIClient._client.Get<Result<RebateConfig>>(api);

            if (result.Code == CodeEnum.Success)
            {
                return Json(new { model = result.Data });
            }
            else
            {
                return Json(new { msg = "查询失败" });
            }
        }

        /// <summary>
        /// 商户营销活动配置信息编辑保存
        /// </summary>
        /// <param name="shopConfigModel">页面编辑数据DTO</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopMarketingConfig_Update)]
        [HttpPost]
        public ActionResult AddOrUpdateRebate(RebateConfigModel model)
        {
            try
            {
                model.MallID = this.MallID;

                var entity = model.ToEntity();

                var result = CMSAPIClient._client.Post<RebateConfig, Result>(CMSAPIUrlConfig.RebateConfig_AddOrUpdate, entity);
                if (result.Code != CodeEnum.Success)
                {
                    throw result.Throw();
                }
                else
                {
                    return Json(new { });
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }
        #endregion

        #region 导出商户列表
        [HttpPost]
        [CheckPermission(PermissionType.ShopShowList)]
        public async Task<JsonResult> ExportShopList(ShopShowConfigSearch search)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<ShopShowConfigSearch, Result>(CMSAPIUrlConfig.ShopConfig_ExportShopList, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        /// <summary>
        /// 更新商户商品上架是否审核字段
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MallProductCheck)]
        public JsonResult UpdProductChangeOnSale(UpdProductChangeOnSaleRequest request)
        {
            var result = CMSAPIClient._client.Post<UpdProductChangeOnSaleRequest, Result>(CMSAPIUrlConfig.ShopConfig_UpdProductChangeOnSale, request);
            return Json(result);
        }

        /// <summary>
        /// 更新客服状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult UpdQwKfStatus(UpdKfStatusRequest request)
        {
            var result = CMSAPIClient._client.Post<UpdKfStatusRequest, Result>(CMSAPIUrlConfig.ShopConfig_UpdQwKfStatus, request);
            return Json(result);
        }
        /// <summary>
        /// 更新企微客服ID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult UpdQwKfID(UpdQwKfUserRequest request)
        {
            var result = CMSAPIClient._client.Post<UpdQwKfUserRequest, Result>(CMSAPIUrlConfig.ShopConfig_UpdQwKfID, request);
            return Json(result);
        }

        #region 微信物流助手

        /// <summary>
        /// 是否开启微信物流助手
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult UpdWxExpressStatus(UpdWxExpressStatusRequest request)
        {
            return Json(CMSAPIClient._client.Post<UpdWxExpressStatusRequest, Result>(CMSAPIUrlConfig.ShopConfig_UpdWxExpressStatus, request));
        }

        /// <summary>
        /// 微信物流助手物流公司配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult UpdWxExpressConfig(UpdWxExpressConfigRequest request)
        {
            return Json(CMSAPIClient._client.Post<UpdWxExpressConfigRequest, Result>(CMSAPIUrlConfig.ShopConfig_UpdWxExpressConfig, request));
        }

        #endregion



        /// <summary>
        /// 批量修改配置
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopShowList)]
        public ActionResult BatchUpdateSettings(ShopConfigBatchSettingsRequest request)
        {
            var result = CMSAPIClient._client.Post<ShopConfigBatchSettingsRequest, Result>(CMSAPIUrlConfig.ShopConfig_BatchUpdateSettings, request);

            return Json(result);
        }
    }
}