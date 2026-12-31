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
using System.Web.Http;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers.Custom
{
    public class LineConfigController : BaseController
    {
        public ActionResult Index()
        {
            ViewBag.MallID = MallID;
            return View();
        }

        /// <summary>
        /// 产线配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuLineConfig)]
        public ActionResult ListView(GetLineConfigListRequest request)
        {
            var result = CMSAPIClient._client.Post<GetLineConfigListRequest, Result<GetLineConfigListResponse>>(CMSAPIUrlConfig.Custom_LineConfigList, request);
            if (result.Code != CodeEnum.Success)
            {
                return Json(new { success = false, err = "查询失败" });
            }
            else
            {
                var pager = new Pager().GetJumperForAjax(request.PageIndex, request.PageSize, (int)result.Data.TotalCount, "getList({0})");

                ViewBag.pager = pager;
                ViewBag.Models = result.Data.LineConfigDtos;
                return View();
            }
        }


        /// <summary>
        /// 更改状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuLineConfig)]
        public JsonResult ChangeStatus(ChangeStatusRequest request)
        {
            var result = CMSAPIClient._client.Post<ChangeStatusRequest, Result>(CMSAPIUrlConfig.Custom_ChangeLineStatus, request);
            if (result.Code != CodeEnum.Success)
            {
                return Json(new { success = false, err = string.IsNullOrEmpty(result.Message)?"状态更改失败": result.Message });
            }
            return Json(new
            {
                success = true
            });
        }

        /// <summary>
        /// 保存产线配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuLineConfig)]
        public JsonResult SavePrintProgram(SavePrintProgramRequest request) {
            var result = CMSAPIClient._client.Post<SavePrintProgramRequest, Result>(CMSAPIUrlConfig.Custom_SavePrintProgram, request);
            return Json(result);

        }

        /// <summary>
        /// 保存车间配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuLineConfig)]
        public JsonResult SaveWorkShopConfig(SaveWorkShopRequest request) {
            var result = CMSAPIClient._client.Post<SaveWorkShopRequest, Result>(CMSAPIUrlConfig.Custom_SaveWorkShopConfig, request);
            return Json(result);
        }

        /// <summary>
        /// 获取车间配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuLineConfig)]
        public JsonResult GetWorkShopConfig(GetWorkShopConfigRequest request) {
            var result = CMSAPIClient._client.Post<GetWorkShopConfigRequest, Result<GetWorkShopConfigModel>>(CMSAPIUrlConfig.Custom_GetWorkShopConfig, request);
            return Json(result);
        }

        #region 打印机相关

        /// <summary>
        /// 打印机
        /// </summary>
        /// <param name="printProgramID"></param>
        /// <returns></returns>
        public ActionResult Printer(long printProgramID)
        {
            ViewBag.MallID = MallID;
            ViewBag.PrintProgramID = printProgramID;
            return View();
        }


        /// <summary>
        /// 获取产线打印机
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuLineConfig)]
        public JsonResult GetPrinters(GetPrinterRequest request)
        {
            var result = CMSAPIClient._client.Post<GetPrinterRequest, Result<List<GetPrinterModel>>>(CMSAPIUrlConfig.Custom_GetPrinters, request);
            return Json(result);
        }

        /// <summary>
        /// 保存产线打印机信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuLineConfig)]
        public JsonResult SavePrinter(SavePrinterRequest request)
        {
            var result = CMSAPIClient._client.Post<SavePrinterRequest, Result>(CMSAPIUrlConfig.Custom_SavePrinter, request);
            return Json(result);
        }

        #endregion
    }
}