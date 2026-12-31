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
using Microsoft.AspNetCore.Mvc;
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
        [HttpGet]
        [CheckPermission(permission: PermissionType.OrderList)]
        public async Task<ActionResult> ImportExcel([FromQuery]long mallId, [FromQuery] long posId, IFormFile cusFile)
        {
            var result = new Result();
            if (cusFile == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "请选择文件";
                return Json(result);
            }
            string name = cusFile.FileName;
            //判断是不是Excel文件
            string currFileExtension = Path.GetExtension(name);
            if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
            {
                result.Code = CodeEnum.Error;
                result.Message = "请上传Excel文件";
                return Json(result);
            }
            result =await FileStreamUitl.PostFileStreamAsync(WebConfig.SiteDomain_CMSService + "ImportExcel/ImportExcelData?mallId=" + mallId + "&posId=" + posId,
                cusFile, name, Request.Cookies);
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
        public async Task<ActionResult> ProductImportExcel([FromQuery] long mallId, IFormFile file)
        {
            var result = new Result();
            if (file == null) {
                result.Code = CodeEnum.Error;
                result.Message = "请选择文件";
                return Json(result);
            }
           
            string name = file.FileName;
            //判断是不是Excel文件
            string currFileExtension = Path.GetExtension(name);
            if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
            {
                result.Code = CodeEnum.Error;
                result.Message = "请上传Excel文件";
                return Json(result);
            }
            result =await FileStreamUitl.PostFileStreamAsync(WebConfig.SiteDomain_CMSService + "ImportExcel/ProductImport?mallId=" + mallId,
                file, name, Request.Cookies);
            return Json(result);
        }


        /// <summary>
        /// 批量导入商品
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(permission: PermissionType.PCL_OperateTool)]
        public async Task<ActionResult> ProductImportExcelUpdate([FromQuery] long mallId, IFormFile file)
        {
            var result = new Result();
            if (file == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "请选择文件";
                return Json(result);
            }

            string name = file.FileName;
            //判断是不是Excel文件
            string currFileExtension = Path.GetExtension(name);
            if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
            {
                result.Code = CodeEnum.Error;
                result.Message = "请上传Excel文件";
                return Json(result);
            }
            result =await FileStreamUitl.PostFileStreamAsync(WebConfig.SiteDomain_CMSService + "ImportExcel/ProductImportUpdate?mallId=" + mallId,
                file, name, Request.Cookies);
            return Json(result);
        }
        #endregion

        #region 公共商品库
        /// <summary>
        /// 发货导入记录
        /// </summary>
        /// <returns></returns>
        [CheckPermission(permission: PermissionType.PCL_OperateTool)]
        public ActionResult DeliveryViewPCL(ImportDeliveryRecordsSearch search)
        {

            ViewBag.IsPCL = 1;
            try
            {
                var data = CMSAPIClient._client.Post<ImportDeliveryRecordsSearch, Result<PageResult<List<ImportDeliveryTask>>>>(CMSAPIUrlConfig.PCL_Delivery_ImportExcel, search);
                ViewBag.tasks = data.Data?.Data ?? new List<ImportDeliveryTask>();
                ViewBag.pageView = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, data.Data?.Count ?? 0, "list.getList({0})");
                return View("DeliveryView");
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        [HttpPost]
        [HttpGet]
        [CheckPermission(permission: PermissionType.PCL_OperateTool)]
        public async Task<ActionResult> ImportExcelPCL([FromQuery] long mallId, [FromQuery] long posId, IFormFile cusFile)
        {
            var result = new Result();
            if (cusFile == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "请选择文件";
                return Json(result);
            }
            string name = cusFile.FileName;
            //判断是不是Excel文件
            string currFileExtension = Path.GetExtension(name);
            if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
            {
                result.Code = CodeEnum.Error;
                result.Message = "请上传Excel文件";
                return Json(result);
            }
            result = await FileStreamUitl.PostFileStreamAsync(WebConfig.SiteDomain_CMSService + "ImportExcel/ImportExcelDataForPCL?mallId=" + mallId + "&posId=" + posId,
                cusFile, name, Request.Cookies);
            return Json(result);
        }

        #endregion

        #region 集团层

        /// <summary>
        /// 发货导入
        /// </summary>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult GroupDelivery()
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
        [CheckGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult DeliveryViewGroup(ImportDeliveryRecordsSearch search)
        {

            ViewBag.IsPCL = 1;
            try
            {
                var data = CMSAPIClient._client.Post<ImportDeliveryRecordsSearch, Result<PageResult<List<ImportDeliveryTask>>>>(CMSAPIUrlConfig.Group_Delivery_ImportExcel, search);
                ViewBag.tasks = data.Data?.Data ?? new List<ImportDeliveryTask>();
                ViewBag.pageView = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, data.Data?.Count ?? 0, "list.getList({0})");
                return View("DeliveryView");
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        [HttpPost]
        [HttpGet]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public async Task<ActionResult> ImportExcelGroup([FromQuery] long mallId, [FromQuery] long posId, [FromQuery] long mgroupId, IFormFile cusFile)
        {
            var result = new Result();
            if (cusFile == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "请选择文件";
                return Json(result);
            }
            string name = cusFile.FileName;
            //判断是不是Excel文件
            string currFileExtension = Path.GetExtension(name);
            if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
            {
                result.Code = CodeEnum.Error;
                result.Message = "请上传Excel文件";
                return Json(result);
            }
            result = await FileStreamUitl.PostFileStreamAsync(WebConfig.SiteDomain_CMSService + "ImportExcel/ImportExcelDataForGroup?mallId=" + mallId + "&posId=" + posId+"&groupId="+ mgroupId,
                cusFile, name, Request.Cookies);
            return Json(result);
        }
        #endregion
    }
}