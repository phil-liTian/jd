using Mc.Mall.Service.ContractModel;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.CMS.WebSite.Util;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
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
    /// 定制单相关接口
    /// </summary>
    public class CustomOrderController : BaseController
    {
        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [CheckPermissions(PermissionType.CustomOrderList, PermissionType.JiuCustom)]
        public ActionResult Index(string bcOrderNo = "")
        {
            ViewBag.MallID = MallID;
            ViewBag.BCOrderNo = bcOrderNo;
            return View();
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermissions(PermissionType.CustomOrderList, PermissionType.JiuCustom)]
        public ActionResult ListView(GetCOrderListRequest search)
        {
            try
            {
                var result = CMSAPIClient._client.Post<GetCOrderListRequest, Result<GetCOrderListResponse>>(CMSAPIUrlConfig.Custom_OrderList, search);
                if (result.Code == CodeEnum.Success)
                {
                    ViewBag.Models = result.Data;
                    ViewBag.Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, (int)result.Data.TotalCount, "getList({0})");
                    return View();
                }
                else
                {
                    return Json(new { success = false, err = "查询失败" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = "查询失败" });
            }
        }

        /// <summary>
        /// 明细
        /// </summary>
        [CheckPermissions(PermissionType.CustomOrderDetail, PermissionType.JiuCustom)]
        public ActionResult Detail(long id)
        {
            var api = string.Format(CMSAPIUrlConfig.Custom_OrderDetail, id);
            var result = CMSAPIClient._client.Get<Result<CustomOrderRoot>>(api);

            if (result.Code == CodeEnum.Error)
            {
                return Json(new { success = false, err = "查询失败" });
            }
            else
            {
                return View(result.Data);
            }
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.CustomExport, PermissionType.JiuCustom)]
        public async Task<JsonResult> Export(GetCOrderListRequest search)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<GetCOrderListRequest, Result>(CMSAPIUrlConfig.Custom_OrderListExport, search);
                return Json(null);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 导出对账单
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.CustomExport, PermissionType.JiuCustom)]
        public async Task<JsonResult> AccountStatementExport(GetCOrderListRequest search)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<GetCOrderListRequest, Result>(CMSAPIUrlConfig.Custom_OrderListStatementExport, search);
                return Json(null);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #region 线下支付配置相关

        /// <summary>
        /// 支付配置
        /// </summary>
        /// <returns></returns>

        [CheckPermissions(PermissionType.CustomPayConfig, PermissionType.JiuCustom)]
        public ActionResult PayConfig()
        {
            ViewBag.MallID = MallID;
            return View();
        }

        /// <summary>
        /// 获取线下支付配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermissions(PermissionType.CustomPayConfig, PermissionType.JiuCustom)]
        [HttpPost]
        public JsonResult GetPayConfig(long mallId)
        {
            var url = $"{CMSAPIUrlConfig.PayConfig_Get}?mallId={mallId}";
            var result = CMSAPIClient._client.Get<Result<PayConfig>>(url);
            return Json(result);
        }

        /// <summary>
        /// 保存线下支付配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.CustomPayConfig, PermissionType.JiuCustom)]
        [ValidateInput(false)]
        public JsonResult SavePayConfig(SavePayConfigRequest request)
        {
            var result = CMSAPIClient._client.Post<SavePayConfigRequest, Result>(CMSAPIUrlConfig.PayConfig_Save, request);
            return Json(result);
        }

        /// <summary>
        /// 线下打款确认收款接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.CutomConfirm, PermissionType.JiuCustom)]
        public JsonResult ConfirmRemit(ConfirmRemitRequest request)
        {
            var result = CMSAPIClient._client.Post<ConfirmRemitRequest, Result>(CMSAPIUrlConfig.PayConfig_ConfirmRemit, request);
            return Json(result);
        }

        /// <summary>
        /// 订单取消
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.CustomCancel, PermissionType.JiuCustom)]
        public JsonResult OrderCancel(OrderCancelRequest request)
        {
            var result = CMSAPIClient._client.Post<OrderCancelRequest, Result>(CMSAPIUrlConfig.customOrder_OrderCancel, request);
            return Json(result);
        }
        #endregion

        #region 商户层

        /// <summary>
        /// 商户订单
        /// </summary>
        /// <returns></returns>
        [CheckPermissions(PermissionType.CustomOrderSendExport)]
        public ActionResult ShopOrder()
        {
            ViewBag.MallID = MallID;
            ViewBag.ShopID = ShopID;
            return View();
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.CustomOrderSendExport)]
        public async Task<JsonResult> OrderSendExport(OrderSendExportRequest search)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<OrderSendExportRequest, Result>(CMSAPIUrlConfig.Custom_OrderSendExport, search);
                return Json(null);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        /// <summary>
        /// 保存订单备注信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.CustomOrderNoteSave)]
        public JsonResult SaveOrderNote(SaveOrderNoteRequest request)
        {
            var result = CMSAPIClient._client.Post<SaveOrderNoteRequest, Result>(CMSAPIUrlConfig.Custom_OrderNote_Save, request);
            return Json(result);
        }


        /// <summary>
        /// 退押金
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult ReturnDeposit(ReturnDepositRequest request)
        {
            var result = CMSAPIClient._client.Post<ReturnDepositRequest, Result>(CMSAPIUrlConfig.Custom_ReturnDeposit, request);
            return Json(result);
        }

    }
}