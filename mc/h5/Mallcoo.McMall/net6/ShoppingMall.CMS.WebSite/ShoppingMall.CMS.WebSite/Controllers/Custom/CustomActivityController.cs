using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Pgae;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Web.Util;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers.Custom
{
    public class CustomActivityController : BaseController
    {
        /// <summary>
        /// 定制商品活动
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult Index()
        {
            ViewBag.MallID = MallID;
            return View();
        }

        /// <summary>
        /// 活动配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult Config(long id = 0)
        {
            ViewBag.MallID = MallID;
            ViewBag.Id = id;
            ViewBag.IsEdit = true;
            return View();
        }

        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult ConfigEidt(long id)
        {
            ViewBag.MallID = MallID;
            ViewBag.Id = id;
            ViewBag.IsEdit = true;
            return View("Config");
        }

        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult ConfigView(long id)
        {
            ViewBag.MallID = MallID;
            ViewBag.Id = id;
            ViewBag.IsEdit = false;
            return View("Config");
        }



        /// <summary>
        /// 商品码配置页面
        /// </summary>
        /// <param name="productId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult BarCodeConfig(long productId)
        {
            ViewBag.MallID = MallID;
            ViewBag.ProductID = productId;
            return View();
        }

        /// <summary>
        /// 获取商品的所有商品 不包括公共商品库商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult GetProductList(ProductSearch request)
        {
            request.OnSaleStatus = 1;
            request.MallID = MallID;
            request.IsMall = true;
            request.ExcludePublic = true;
            var result = CMSAPIClient._client.Post<ProductSearch, Result<Page<ProductModel>>>(CMSAPIUrlConfig.MallProduct_SearchSpu + "?mallid=" + MallID, request);
            return Json(result);
        }

        /// <summary>
        /// 获取商品sku相关信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult GetProductSku(long productId)
        {
            var url = $"{CMSAPIUrlConfig.MallProduct_GetProductSku}";
            GetProductSkuRequest request = new GetProductSkuRequest();
            request.MallID = MallID;
            request.ProductId = productId;
            var result = CMSAPIClient._client.Post<GetProductSkuRequest, Result<ProductSkuDto>>(url, request);
            return Json(result);
        }


        /// <summary>
        /// 活动保存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult SaveActivity(SaveCustomActivityRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<SaveCustomActivityRequest, Result>(CMSAPIUrlConfig.Custom_ActivitySave, request);
            return Json(result);
        }



        /// <summary>
        /// 获取单个活动信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult GetInfo(GetCustomActivityRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<GetCustomActivityRequest, Result<GetCustomActivityDto>>(CMSAPIUrlConfig.Custom_ActivityGetInfo, request);
            return Json(result);
        }

        /// <summary>
        /// 获取定制活动列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult GetPageList(GetCustomActListRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<GetCustomActListRequest, Result<PageResult<List<GetCustomActListDto>>>>(CMSAPIUrlConfig.Custom_ActivityPageList, request);
            return Json(result);
        }

        /// <summary>
        /// 活动上线
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult Online(UpdCustomActRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<UpdCustomActRequest, Result>(CMSAPIUrlConfig.Custom_ActivityOnline, request);
            return Json(result);
        }


        /// <summary>
        /// 活动下线
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult Offline(UpdCustomActRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<UpdCustomActRequest, Result>(CMSAPIUrlConfig.Custom_ActivityOffline, request);
            return Json(result);
        }

        /// <summary>
        /// 活动删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult Del(UpdCustomActRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<UpdCustomActRequest, Result>(CMSAPIUrlConfig.Custom_ActivityDel, request);
            return Json(result);
        }


        /// <summary>
        /// 获取商品SKU信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult GetProductSku(GetProductSkuRequest request)
        {
            var result = CMSAPIClient._client.Post<GetProductSkuRequest, Result<ProductSkuDto>>(CMSAPIUrlConfig.MallProduct_GetProductSku, request);
            return Json(result);
        }


        /// <summary>
        /// 获取当前批次最新的记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult GetNewestRecord(GetNewestRecordRequest request)
        {
            var result = CMSAPIClient._client.Post<GetNewestRecordRequest, Result<GetNewestRecordDto>>(CMSAPIUrlConfig.Custom_GetBarCodeRecord, request);
            return Json(result);
        }

        /// <summary>
        /// 生成商品码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult CreateBarCode(CreateCustomBarCodeRequest request)
        {
            var result = CMSAPIClient._client.Post<CreateCustomBarCodeRequest, Result>(CMSAPIUrlConfig.Custom_CreateBarCode, request);
            return Json(result);
        }

        /// <summary>
        /// 获取导出记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult GetBarCodeList(GetBarCodeRecordRequest request)
        {
            var result = CMSAPIClient._client.Post<GetBarCodeRecordRequest, PageResult<List<CustomBarCodeRecord>>>(CMSAPIUrlConfig.Custom_GetList, request);
            return Json(result);
        }

        /// <summary>
        /// 下载
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        [HttpGet]
        [CheckPermission(PermissionType.JiuCustom)]
        public async Task DownLoadFile(long id, long mallId)
        {
            string url = $"{CMSAPIUrlConfig.Custom_GetInfo}?id={id}&mallId={mallId}";
            var result = CMSAPIClient._client.Get<Result<CustomBarCodeRecord>>(url);
            if (result.Code == CodeEnum.Success && result.Data != null)
            {
                await DownLoadrHelper.DownloadFile(result.Data.Url);
            }
        }

        #region 创世版

        /// <summary>
        /// 活动配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult ConfigSpec(long id = 0, ActTypeEnum type = ActTypeEnum.Creation)
        {
            ViewBag.MallID = MallID;
            ViewBag.Id = id;
            ViewBag.IsEdit = true;
            ViewBag.Type = (int)type;
            return View();
        }

        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult ConfigSpecEidt(long id, ActTypeEnum type = ActTypeEnum.Creation)
        {
            ViewBag.MallID = MallID;
            ViewBag.Id = id;
            ViewBag.IsEdit = true;
            ViewBag.Type = (int)type;
            return View("ConfigSpec");
        }

        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult ConfigSpecView(long id, ActTypeEnum type = ActTypeEnum.Creation)
        {
            ViewBag.MallID = MallID;
            ViewBag.Id = id;
            ViewBag.IsEdit = false;
            ViewBag.Type = (int)type;
            return View("ConfigSpec");
        }



        /// <summary>
        /// 活动保存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        [ValidateInput(false)]
        public JsonResult SaveCreationAct(SaveCreationActRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<SaveCreationActRequest, Result>(CMSAPIUrlConfig.Custom_CreationActSave, request);
            return Json(result);
        }

        #endregion

        /// <summary>
        /// 商品批次号汇总记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult GetProductBatch(long productid, long mallId)
        {
            string url = $"{CMSAPIUrlConfig.Custom_GetProductBatch}?productid={productid}&mallId={mallId}";
            var result = CMSAPIClient._client.Get<Result<List<GetProductBatchDto>>>(url);
            return Json(result);
        }

        [HttpPost]
        public JsonResult GetCustomProducts(long mallID)
        {
            string url = $"{CMSAPIUrlConfig.Custom_GetCustomProducts}?mallId={mallID}";
            var result = CMSAPIClient._client.Get<Result<List<GetCustomProductModel>>>(url);
            return Json(result);
        }

        [HttpPost]
        public JsonResult GetLabelConfigs(long mallID)
        {
            string url = $"{CMSAPIUrlConfig.Custom_GetLabelConfigs}?mallId={mallID}";
            var result = CMSAPIClient._client.Get<Result<List<GetLabelConfigModel>>>(url);
            return Json(result);
        }

        [HttpPost]
        public JsonResult GetLabelBackConfigs(long mallID)
        {
            string url = $"{CMSAPIUrlConfig.Custom_GetLabelBackConfigs}?mallId={mallID}";
            var result = CMSAPIClient._client.Get<Result<List<GetLabelConfigModel>>>(url);
            return Json(result);
        }

        [HttpPost]
        public JsonResult UpdateActWorkShop(UpdateActWorkShopRequest request)
        {
            var result = CMSAPIClient._client.Post<UpdateActWorkShopRequest, Result>(CMSAPIUrlConfig.Custom_UpdateActWorkShop, request);
            return Json(result);
        }
    }
}