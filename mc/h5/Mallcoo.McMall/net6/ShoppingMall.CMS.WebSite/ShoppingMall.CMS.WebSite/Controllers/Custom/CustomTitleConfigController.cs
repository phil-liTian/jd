using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers.Custom
{
    /// <summary>
    /// 定制管理  主题配置
    /// </summary>
    public class CustomTitleConfigController : BaseController
    {
        /// <summary>
        /// 主题配置列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.TitleList)]
        public ActionResult Index()
        {
            ViewBag.MallID = MallID;
            return View();
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.TitleOperate)]
        public ActionResult Add()
        {
            ViewBag.MallID = MallID;
            ViewBag.Id = 0;
            ViewBag.IsEdit = true;
            return View("Edit");
        }

        /// <summary>
        /// 主题配置列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.TitleOperate)]
        public ActionResult Edit(long id = 0)
        {
            ViewBag.MallID = MallID;
            ViewBag.Id = id;
            ViewBag.IsEdit = true;
            return View();
        }

        /// <summary>
        /// 主题配置列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.TitleDetail)]
        public ActionResult Detail(long id = 0)
        {
            ViewBag.MallID = MallID;
            ViewBag.Id = id;
            ViewBag.IsEdit = false;
            return View("Edit");
        }

        /// <summary>
        /// 获取主题配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleList)]
        public JsonResult GetPageList(GetCustomTitleRequest request)
        {
            var result = CMSAPIClient._client.Post<GetCustomTitleRequest, PageResult<List<GetCustomTitleModel>>>(CMSAPIUrlConfig.Custom_Title_GetList, request);
            return Json(result);
        }

        /// <summary>
        /// 获取主题详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleList)]
        public JsonResult GetInfo(GetTitleConfigRequest request)
        {
            var result = CMSAPIClient._client.Post<GetTitleConfigRequest, Result<GetTitleConfigModel>>(CMSAPIUrlConfig.Custom_Title_GetInfo, request);
            return Json(result);
        }

        /// <summary>
        /// 主题配置保存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleOperate)]
        public JsonResult Save(SaveCustomTitleRequest request)
        {
            var result = CMSAPIClient._client.Post<SaveCustomTitleRequest, Result>(CMSAPIUrlConfig.Custom_Title_Save, request);
            return Json(result);
        }

        /// <summary>
        /// 上架
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleOperate)]
        public JsonResult Online(GetTitleConfigRequest request)
        {
            var result = CMSAPIClient._client.Post<GetTitleConfigRequest, Result>(CMSAPIUrlConfig.Custom_Title_Online, request);
            return Json(result);
        }

        /// <summary>
        ///下架
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleOperate)]
        public JsonResult Offline(GetTitleConfigRequest request)
        {
            var result = CMSAPIClient._client.Post<GetTitleConfigRequest, Result>(CMSAPIUrlConfig.Custom_Title_Offline, request);
            return Json(result);
        }

        /// <summary>
        ///删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleOperate)]
        public JsonResult Del(GetTitleConfigRequest request)
        {
            var result = CMSAPIClient._client.Post<GetTitleConfigRequest, Result>(CMSAPIUrlConfig.Custom_Title_Delete, request);
            return Json(result);
        }

        /// <summary>
        /// 获取主题酒标信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleOperate)]
        public JsonResult GetLabelConfigs(GetLabelConfigRequest request)
        {
            var result = CMSAPIClient._client.Post<GetLabelConfigRequest,Result<List<GetLabelConfigModel>>>(CMSAPIUrlConfig.Custom_Title_GetLabelConfigs, request);
            return Json(result);
        }

        /// <summary>
        /// 获取主题酒标背景信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleOperate)]
        public JsonResult GetLabelBackConfigs(GetLabelConfigRequest request)
        {
            var result = CMSAPIClient._client.Post<GetLabelConfigRequest,Result<List<GetLabelConfigModel>>>(CMSAPIUrlConfig.Custom_Title_GetLabelBackConfigs, request);
            return Json(result);
        }

        #region 主题模板

        /// <summary>
        /// 主题模板
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.TitleList)]
        public ActionResult Template(long titleId)
        {
            ViewBag.MallID = MallID;
            ViewBag.TitleID = titleId;
            return View();
        }

        /// <summary>
        /// 主题新增
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.TitleOperate)]
        public ActionResult TemplateAdd(long titleId)
        {
            ViewBag.MallID = MallID;
            ViewBag.TitleID = titleId;
            ViewBag.Id = 0;
            ViewBag.IsEdit = true;
            return View();
        }


        /// <summary>
        /// 主题模板 编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.TitleOperate)]
        public ActionResult TemplateEdit(long titleId,long id)
        {
            ViewBag.MallID = MallID;
            ViewBag.TitleID = titleId;
            ViewBag.Id = id;
            ViewBag.IsEdit = true;
            return View("TemplateAdd");
        }
        /// <summary>
        /// 主题模板 查看
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.TitleDetail)]
        public ActionResult TemplateDetail(long titleId,long id)
        {
            ViewBag.MallID = MallID;
            ViewBag.TitleID = titleId;
            ViewBag.Id = id;
            ViewBag.IsEdit = false;
            return View("TemplateAdd");
        }


        /// <summary>
        /// 获取主题模板配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleList)]
        public JsonResult GetTempleList(GetTitleTempleListRequest request)
        {
            var result = CMSAPIClient._client.Post<GetTitleTempleListRequest, PageResult<List<GetTitleTempleListModel>>>(CMSAPIUrlConfig.Custom_Template_GetList, request);
            return Json(result);
        }

        /// <summary>
        /// 获取主题模板详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleList)]
        public JsonResult GetTemplateInfo(GetTitleTempleRequest request)
        {
            var result = CMSAPIClient._client.Post<GetTitleTempleRequest, Result<GetTitleTempleModel>>(CMSAPIUrlConfig.Custom_Template_GetInfo, request);
            return Json(result);
        }

        /// <summary>
        /// 主题模板配置保存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [CheckPermission(PermissionType.TitleOperate)]
        public JsonResult TemplateSave(SaveTitleTempleRequest request)
        {
            var result = CMSAPIClient._client.Post<SaveTitleTempleRequest, Result>(CMSAPIUrlConfig.Custom_Template_Save, request);
            return Json(result);
        }

        /// <summary>
        ///模板删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleOperate)]
        public JsonResult TemplateDel(GetTitleTempleRequest request)
        {
            var result = CMSAPIClient._client.Post<GetTitleTempleRequest, Result>(CMSAPIUrlConfig.Custom_Template_Delete, request);
            return Json(result);
        }

        /// <summary>
        ///模板上架
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleOperate)]
        public JsonResult TemplateOnline(GetTitleTempleRequest request)
        {
            var result = CMSAPIClient._client.Post<GetTitleTempleRequest, Result>(CMSAPIUrlConfig.Custom_Template_Online, request);
            return Json(result);
        }
        
        /// <summary>
        ///模板下架
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleOperate)]
        public JsonResult TemplateOffline(GetTitleTempleRequest request)
        {
            var result = CMSAPIClient._client.Post<GetTitleTempleRequest, Result>(CMSAPIUrlConfig.Custom_Template_Offline, request);
            return Json(result);
        }

        #endregion

    }
}