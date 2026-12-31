using ShoppingMall.CMS.BusinessModel.Category.Request;
using ShoppingMall.CMS.BusinessModel.Category.Response;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.BusinessModel.Api.Pgae;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Category;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 分类
    /// </summary>
    public class CategoryController : BaseController
    {

        /// <summary>
        /// 分类
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.TakeOutProduct)]
        public ActionResult Index(long shopId)
        {
            ViewBag.ShopID = shopId;
            ViewBag.MallID = MallID;
            return View();
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.TakeOutProduct)]
        [HttpPost]
        public JsonResult GetList(GetCategoryListRequest request)
        {
            var result = CMSAPIClient._client.Post<GetCategoryListRequest, Result<Page<GetCategoryListDto>>>(CMSAPIUrlConfig.Category_GetList, request);
            return Json(result);
        }

        /// <summary>
        /// 保存分类数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.TakeOutProduct)]
        [HttpPost]
        public JsonResult SaveData(SaveCategoryRequest request)
        {
            var result = CMSAPIClient._client.Post<SaveCategoryRequest, Result>(CMSAPIUrlConfig.Category_Save, request);
            return Json(result);
        }

        /// <summary>
        /// 启用上线
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.TakeOutProduct)]
        [HttpPost]
        public JsonResult Online(UpdCategoryStatusRequest request)
        {
            var result = CMSAPIClient._client.Post<UpdCategoryStatusRequest, Result>(CMSAPIUrlConfig.Category_Online, request);
            return Json(result);
        }

        /// <summary>
        /// 禁用下线
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.TakeOutProduct)]
        [HttpPost]
        public JsonResult Offline(UpdCategoryStatusRequest request)
        {
            var result = CMSAPIClient._client.Post<UpdCategoryStatusRequest, Result>(CMSAPIUrlConfig.Category_Offline, request);
            return Json(result);
        }

        /// <summary>
        /// 获取分类下拉选择
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.TakeOutProduct)]
        [HttpPost]
        public JsonResult GetCategorySelect(GetCategorySelectRequest request) {
            var result = CMSAPIClient._client.Post<GetCategorySelectRequest, Result<List<GetCategorySelectDto>>>(CMSAPIUrlConfig.Category_GetCategorySelect, request);
            return Json(result);
        }
    }
}