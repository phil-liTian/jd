using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Dto;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Util;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers.BatchCustom
{
    /// <summary>
    /// 批量定制单 导入明细
    /// </summary>
    public class BCOrderImportController : BaseController
    {
        // GET: BCOrderImport
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        public ActionResult Index(string orderNo,long mallId)
        {
            ViewBag.MallID = mallId;
            ViewBag.OrderNo = orderNo;
            return View();
        }


        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        public ActionResult History(long mallId) {
            ViewBag.MallID = mallId;
            return View();
        }

        /// <summary>
        /// 批量定制单excel 导入
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        [HttpPost]
        public JsonResult ImportExcel(BCOrderImportRequest request) {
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
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.OrderNo))
            {
                result.Code = CodeEnum.Error;
                result.Message = "参数错误";
                return Json(result);
            }
            var param = new Dictionary<string, string>();
            param.Add(nameof(request.MallID), request.MallID.ToString());
            param.Add(nameof(request.OrderNo), request.OrderNo);
            param.Add(nameof(request.IsReset), request.IsReset.ToString());
            result = FileStreamUitl.PostFileStream(WebConfig.SiteDomain_CMSService + CMSAPIUrlConfig.BatchCustom_Import,
               files, name, Request.Cookies, param);
            return Json(result);
        }


        /// <summary>
        /// 获取批量定制订单导入列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        [HttpPost]
        public JsonResult GetPageList(GetBCImportDetailRequest request)
        {
            var result = CMSAPIClient._client.Post<GetBCImportDetailRequest, PageResult<List<GetBCImportDetailDto>>>(CMSAPIUrlConfig.BatchCustom_GetImportList, request);
            return Json(result);
        }

        /// <summary>
        /// 获取定制活动的酒标与酒标背景
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        public JsonResult GetWineLabel(long mallID) {
            var dict = new Dictionary<string, string>();
            dict.Add("mallID", mallID.ToString());
            var result = CMSAPIClient._client.Post<Result<GetWineLabelDto>>(CMSAPIUrlConfig.BatchCustom_GetWineLabel, new Dictionary<string,string>(), dict);
            return Json(result);
        }
                
        /// <summary>
        /// 更新数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        public JsonResult UpdBCImportDetailQty(UpdBCImportDetailQtyRequest request) {
         
            var result = CMSAPIClient._client.Post< UpdBCImportDetailQtyRequest,Result>(CMSAPIUrlConfig.BatchCustom_UpdBCImportDetailQty, request);
            return Json(result);
        }

        /// <summary>
        /// 更新导入明细 寄语相关
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        [ValidateInput(false)]
        public JsonResult UpdateBCWish(BCUpdateWishRequest request) {
         
            var result = CMSAPIClient._client.Post<BCUpdateWishRequest, Result>(CMSAPIUrlConfig.BatchCustom_UpdateBCWish, request);
            return Json(result);
        }

        /// <summary>
        /// 更新导入明细 收货地址相关
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        public JsonResult UpdBCImportDetailAddr(UpdBCImportDetailAddrRequest request) {
            var result = CMSAPIClient._client.Post<UpdBCImportDetailAddrRequest, Result>(CMSAPIUrlConfig.BatchCustom_UpdBCImportDetailAddr, request);
            return Json(result);
        }

        /// <summary>
        /// 更新导入记录的酒标或酒标背景
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        public JsonResult UpdBCImportDetailLabel(UpdBCImportDetailLabelRequest request) {
            var result = CMSAPIClient._client.Post<UpdBCImportDetailLabelRequest, Result>(CMSAPIUrlConfig.BatchCustom_UpdBCImportDetailLabel, request);
            return Json(result);
        }
         
        /// <summary>
        /// 更新导入记录的酒标或酒标背景
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        public JsonResult GetImportHistory(GetImportHistoryRequest request) {
            var result = CMSAPIClient._client.Post<GetImportHistoryRequest, PageResult<List<GetImportHistoryDto>>>(CMSAPIUrlConfig.BatchCustom_ImportHistory, request);
            return Json(result);
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        public JsonResult Export(GetBCImportDetailRequest request)
        {
            var result = CMSAPIClient._client.Post<GetBCImportDetailRequest, Result>(CMSAPIUrlConfig.BatchCustom_ImportExport, request);
            return Json(result);
        }

    }
}