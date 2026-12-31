using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.BatchCustom;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Dto;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers.BatchCustom
{
    public class BatchCustomOrderController : BaseController
    {
        [CheckPermission(PermissionType.BatchCustomOrderList)]
        public ActionResult Index()
        {
            ViewBag.MallID = MallID;
            return View();
        }

        /// <summary>
        /// 获取批量定制订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BatchCustomOrderList)]
        public JsonResult GetPageList(GetBCustomOrderRequest request)
        {
            var result = CMSAPIClient._client.Post<GetBCustomOrderRequest, PageResult<List<GetBCOrderListDto>>>(CMSAPIUrlConfig.BatchCustom_GetOrderList+"?mallId="+request.MallID, request);
            return Json(result);
        }

        /// <summary>
        /// 获取批量定制配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BatchCustomOrderConfig)]
        public JsonResult GetConfig(long mallId)
        {
            var dict = new Dictionary<string, string>();
            dict.Add("mallId", mallId.ToString());
            var result = CMSAPIClient._client.Post<Result<GetBCustomConfigDto>>(CMSAPIUrlConfig.BatchCustom_Config, new Dictionary<string,string>(), dict);
            return Json(result);
        }
        /// <summary>
        /// 保存批量定制配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BatchCustomOrderConfig)]
        public JsonResult SaveConfig(SaveBCustomConfigRequest request)
        {
            var result = CMSAPIClient._client.Post<SaveBCustomConfigRequest, Result>(CMSAPIUrlConfig.BatchCustom_Config_Save, request);
            return Json(result);
        }

        /// <summary>
        /// 添加生成定制单任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        [HttpPost]
        public JsonResult CreateCustomOrderTask(CreateCustomOrderRequest request) {
            var result = CMSAPIClient._client.Post<CreateCustomOrderRequest, Result>(CMSAPIUrlConfig.BatchCustom_CreateCustomOrderTask, request);
            return Json(result);
        }

        /// <summary>
        /// 线下打款确认收款接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomOrderConfirm)]
        public JsonResult ConfirmRemit(ConfirmRemitRequest request)
        {
            var result = CMSAPIClient._client.Post<ConfirmRemitRequest, Result>(CMSAPIUrlConfig.BatchCustom_ConfirmRemit, request);
            return Json(result);
        }


        /// <summary>
        /// 获取发票信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BatchCustomOrderInvoice)]
        [HttpPost]
        public JsonResult GetInvoice(BCOrderInvoiceRequest request)
        {
            var result = CMSAPIClient._client.Post<BCOrderInvoiceRequest, Result<OrderInvoiceDomain>>(CMSAPIUrlConfig.BatchCustom_GetInvoice, request);
            return Json(result);
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomOrderExprot)]
        public JsonResult Export(GetBCustomOrderRequest request)
        {
            var result = CMSAPIClient._client.Post<GetBCustomOrderRequest, Result>(CMSAPIUrlConfig.BatchCustom_OrderExport, request);
            return Json(result);
        }

        /// <summary>
        /// 标记退款
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomReturnOrderExamine)]
        public JsonResult RemarkReturn(BCApplyReturnOrderRequest request) {
            var result = CMSAPIClient._client.Post<BCApplyReturnOrderRequest, Result>(CMSAPIUrlConfig.BatchCustom_Order_RemarkReturn, request);
            return Json(result);
        }

        /// <summary>
        /// 订单取消
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomOrderCancel)]
        public JsonResult OrderCancel(BCustomOrderCancelRequest request) {
            var result = CMSAPIClient._client.Post<BCustomOrderCancelRequest, Result>(CMSAPIUrlConfig.BatchCustom_Order_OrderCancel, request);
            return Json(result);
        }


        #region 平台代下单

        /// <summary>
        /// 平台代下单
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PlatformAgentOrder)]
        public ActionResult AgentOrder()
        {
            return View();
        }


        /// <summary>
        /// 获取活动列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PlatformAgentOrder)]
        public JsonResult GetActList(long mallID)
        {
            var result = CMSAPIClient._client.Get<Result<List<GetActListForSelectDto>>>(CMSAPIUrlConfig.Custom_ActProductListForSelect + "?mallid=" + MallID);
            return Json(result);
        }

        /// <summary>
        /// 获取酒体说明
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PlatformAgentOrder)]
        [HttpPost]
        public JsonResult WineBodyDesc(GetWineBodyDescRequest request) {
            var result = CMSAPIClient._client.Post<GetWineBodyDescRequest, Result<string>>(CMSAPIUrlConfig.Custom_GetWineBodyDesc, request);
            return Json(result);
        }


        /// <summary>
        /// 平台代下单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PlatformAgentOrder)]
        [HttpPost]
        public JsonResult AgentOrderSubmit(AgentOrderSubmitRequest request)
        {
            var result = CMSAPIClient._client.Post<AgentOrderSubmitRequest, Result>(CMSAPIUrlConfig.BatchCustom_Order_AgentOrderSubmit, request);
            return Json(result);
        }


        #endregion
    }
}