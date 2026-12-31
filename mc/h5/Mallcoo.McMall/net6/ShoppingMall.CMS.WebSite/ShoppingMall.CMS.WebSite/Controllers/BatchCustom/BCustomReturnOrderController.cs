using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Dto;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers.BatchCustom
{
    /// <summary>
    /// 批量定制 退单
    /// </summary>
    public class BCustomReturnOrderController : BaseController
    {
        [CheckPermission(PermissionType.BatchCustomReturnOrderList)]
        public ActionResult Index()
        {
            ViewBag.MallID = MallID;
            return View();
        }

        /// <summary>
        /// 退单列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomReturnOrderList)]
        public JsonResult GetPageList(GetBCustomReturnOrderRequest request) {
            var result = CMSAPIClient._client.Post<GetBCustomReturnOrderRequest, PageResult<List<GetBCReturnOrderListDto>>>(CMSAPIUrlConfig.BatchCustom_GetReturnOrderList + "?mallId=" + request.MallID, request);
            return Json(result);
        }

        /// <summary>
        /// 审核通过
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomReturnOrderExamine)]
        public JsonResult Approve(BCustomReturnOrderRequest request) {
            var result = CMSAPIClient._client.Post<BCustomReturnOrderRequest, Result>(CMSAPIUrlConfig.BatchCustom_OrderReturn_Approve + "?mallId=" + request.MallID, request);
            return Json(result);
        }

        /// <summary>
        /// 审核驳回
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomReturnOrderExamine)]
        public JsonResult Reject(BCustomReturnOrderRejectRequest request) {
            var result = CMSAPIClient._client.Post<BCustomReturnOrderRejectRequest, Result>(CMSAPIUrlConfig.BatchCustom_OrderReturn_Reject + "?mallId=" + request.MallID, request);
            return Json(result);
        }

        /// <summary>
        /// 确认打款
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomReturnOrderExamine)]
        public JsonResult Delivered(BCustomReturnOrderRequest request)
        {
            var result = CMSAPIClient._client.Post<BCustomReturnOrderRequest, Result>(CMSAPIUrlConfig.BatchCustom_OrderReturn_Delivered + "?mallId=" + request.MallID, request);
            return Json(result);
        }
    }
}