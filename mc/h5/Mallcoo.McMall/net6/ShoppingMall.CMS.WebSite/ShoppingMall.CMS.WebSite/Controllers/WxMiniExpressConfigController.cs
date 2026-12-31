using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.Entity.Agreement;
using ShoppingMall.CMS.BusinessModel.WxMiniExpress;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 微信物流助手配置
    /// </summary>
    public class WxMiniExpressConfigController : BaseController
    {
        public ActionResult Index()
        {
            ViewBag.MallID = MallID;
            ViewBag.ShopID = ShopID;
            return View();
        }


        public ActionResult Shop()
        {
            ViewBag.MallID = MallID;
            ViewBag.ShopID = ShopID;
            return View("Index");
        }

        #region 商场层
        /// <summary>
        /// 获取列表--商场层
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        public JsonResult GetList(GetWxMiniExpressConfigRequest request)
        {
            return Json(CMSAPIClient._client.Post<GetWxMiniExpressConfigRequest, PageResult<List<WxMiniExpressConfig>>>(CMSAPIUrlConfig.WxMiniExpressConfig_GetList, request));
        }

        /// <summary>
        /// 保存配置--商场层
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        public JsonResult SaveConfig(WxMiniExpressConfig request)
        {
            return Json(CMSAPIClient._client.Post<WxMiniExpressConfig, Result>(CMSAPIUrlConfig.WxMiniExpressConfig_SaveConfig, request));
        }



        /// <summary>
        /// 更新状态--商场层
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        public JsonResult UpdConfigStatus(UpdWxMiniExpressConfigRequest request)
        {
            return Json(CMSAPIClient._client.Post<UpdWxMiniExpressConfigRequest, Result>(CMSAPIUrlConfig.WxMiniExpressConfig_UpdConfigStatus, request));
        }
        /// <summary>
        /// 更新状态--商场层
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetMallWxAppID()
        {
            return Json(CMSAPIClient._client.Post<Object, Result<List<string>>>(CMSAPIUrlConfig.WxMiniExpressConfig_GetMallWxAppID + "?mallId=" + MallID, null));
        }


        /// <summary>
        /// 获取物流公司
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        public JsonResult GetExpressCompany()
        {
            return Json(CMSAPIClient._client.Post<Object, Result<List<WxDeliveryModel>>>(CMSAPIUrlConfig.WxMiniExpressConfig_GetExpressCompany + "?mallId=" + MallID + "&shopId=" + ShopID, null));
        }

        #endregion

        #region 商户层

        /// <summary>
        /// 获取列表--商户层
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        public JsonResult GetListForShop(GetWxMiniExpressConfigRequest request)
        {
            return Json(CMSAPIClient._client.Post<GetWxMiniExpressConfigRequest, PageResult<List<WxMiniExpressConfig>>>(CMSAPIUrlConfig.WxMiniExpressConfig_GetListForShop, request));
        }


        /// <summary>
        /// 保存配置--商户层
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        public JsonResult SaveConfigForShop(WxMiniExpressConfig request)
        {
            return Json(CMSAPIClient._client.Post<WxMiniExpressConfig, Result>(CMSAPIUrlConfig.WxMiniExpressConfig_SaveConfigForShop, request));
        }


        /// <summary>
        /// 更新状态--商场层
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        public JsonResult UpdConfigStatusForShop(UpdWxMiniExpressConfigRequest request)
        {
            return Json(CMSAPIClient._client.Post<UpdWxMiniExpressConfigRequest, Result>(CMSAPIUrlConfig.WxMiniExpressConfig_UpdConfigStatusForShop, request));
        }
        #endregion

        /// <summary>
        /// 获取已配置物流公司信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        public JsonResult GetConfigDelivery()
        {
            return Json(CMSAPIClient._client.Post<object, Result<List<WxDeliveryCompanyModel>>>(CMSAPIUrlConfig.WxMiniExpressConfig_GetConfigDelivery + "?shopid=" + ShopID + "&mallId=" + MallID, new object()));
        }


        /// <summary>
        /// 绑定打印人员
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        public JsonResult BindPrinter(WxMiniExpressUpdatePrinterRequest request)
        {
            return Json(CMSAPIClient._client.Post<WxMiniExpressUpdatePrinterRequest, Result>(CMSAPIUrlConfig.WxMiniExpressConfig_BindPrinter, request));
        }

        /// <summary>
        /// 解绑打印人员
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        public JsonResult UnBindPrinter(WxMiniExpressUpdatePrinterRequest request)
        {
            return Json(CMSAPIClient._client.Post<WxMiniExpressUpdatePrinterRequest, Result>(CMSAPIUrlConfig.WxMiniExpressConfig_UnBindPrinter, request));
        }

        /// <summary>
        /// 获取打印人员列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        public JsonResult GetPrinterList()
        {
            return Json(CMSAPIClient._client.Post<object, Result<List<WxMiniExpressPrinter>>>(CMSAPIUrlConfig.WxMiniExpressConfig_GetPrinterList + "?shopid=" + ShopID + "&mallId=" + MallID, new object()));
        }

    }
}