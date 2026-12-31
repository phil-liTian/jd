using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.ImportExcel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Enum;
using ShoppingMall.CMS.WebSite.Util;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// Excel 导入相关
    /// </summary>
    public class ImportExcelController : BaseController
    {
        /// <summary>
        /// 发货导入
        /// </summary>
        /// <returns></returns>
        [CheckPermission(permission: 0, pclPermission: PermissionType.PCL_OrderList)]
        public ActionResult Delivery()
        {
            if (IsPCLUser)
            {
                ViewBag.IsPCL = 1;
            }
            ViewBag.MallID = MallID;
            ViewBag.ShopID = ShopID;
            return View();
        }


        /// <summary>
        /// 发货导入
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallSendBatch)]
        public ActionResult MallDelivery()
        {
            ViewBag.IsPCL = 0;
            ViewBag.MallID = MallID;
            ViewBag.ShopID = 0;
            return View("Delivery");
        }

        /// <summary>
        /// 发货导入
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopSendBatch)]
        public ActionResult ShopDelivery()
        {
            ViewBag.IsPCL = 0;
            ViewBag.MallID = MallID;
            ViewBag.ShopID = ShopID;
            return View("Delivery");
        }



        /// <summary>
        /// 发货导入记录
        /// </summary>
        /// <returns></returns>
        public ActionResult DeliveryView(ImportDeliveryRecordsSearch search)
        {

            if (IsPCLUser)
            {
                ViewBag.IsPCL = 1;
            }
            try
            {
                var data = CMSAPIClient._client.Post<ImportDeliveryRecordsSearch, Result<PageResult<List<ImportDeliveryTask>>>>(CMSAPIUrlConfig.Delivery_ImportExcel, search);
                ViewBag.tasks = data.Data?.Data ?? new List<ImportDeliveryTask>();
                ViewBag.pageView = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, data.Data?.Count ?? 0, "list.getList({0})");
                return View();
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        [HttpPost]
        [CheckPermission(permission: PermissionType.OrderList)]
        public ActionResult ImportExcel(long mallId, long posId)
        {
            var result = new Result();
            HttpPostedFileBase files = Request.Files["cusFile"];
            if (files == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "请选择文件";
                return Json(result);
            }
            string name = files.FileName;
            //判断是不是Excel文件
            string currFileExtension = name.Substring(name.LastIndexOf("."));
            if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
            {
                result.Code = CodeEnum.Error;
                result.Message = "请上传Excel文件";
                return Json(result);
            }
            result = FileStreamUitl.PostFileStream(WebConfig.SiteDomain_CMSService + "ImportExcel/ImportExcelData?mallId=" + mallId + "&posId=" + posId,
                files, name, Request.Cookies);
            return Json(result);
        }


        #region 商品导入

        /// <summary>
        /// 商品导入页面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(permission: PermissionType.PCL_OperateTool)]
        public ActionResult ProdcutImport()
        {
            return View();
        }

        /// <summary>
        /// 批量导入商品
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(permission: PermissionType.PCL_OperateTool)]
        public ActionResult ProductImportExcel(long mallId)
        {
            var result = new Result();
            if (Request.Files.Count == 0) {
                result.Code = CodeEnum.Error;
                result.Message = "请选择文件";
                return Json(result);
            }
            HttpPostedFileBase files = Request.Files[0];
           
            string name = files.FileName;
            //判断是不是Excel文件
            string currFileExtension = name.Substring(name.LastIndexOf("."));
            if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
            {
                result.Code = CodeEnum.Error;
                result.Message = "请上传Excel文件";
                return Json(result);
            }
            result = FileStreamUitl.PostFileStream(WebConfig.SiteDomain_CMSService + "ImportExcel/ProductImport?mallId=" + mallId,
                files, name, Request.Cookies);
            return Json(result);
        }


        /// <summary>
        /// 批量导入商品
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(permission: PermissionType.PCL_OperateTool)]
        public ActionResult ProductImportExcelUpdate(long mallId)
        {
            var result = new Result();
            if (Request.Files.Count == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "请选择文件";
                return Json(result);
            }
            HttpPostedFileBase files = Request.Files[0];

            string name = files.FileName;
            //判断是不是Excel文件
            string currFileExtension = name.Substring(name.LastIndexOf("."));
            if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
            {
                result.Code = CodeEnum.Error;
                result.Message = "请上传Excel文件";
                return Json(result);
            }
            result = FileStreamUitl.PostFileStream(WebConfig.SiteDomain_CMSService + "ImportExcel/ProductImportUpdate?mallId=" + mallId,
                files, name, Request.Cookies);
            return Json(result);
        }
        #endregion
    }
}