using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Custom.dto;
using ShoppingMall.ContractModel.Custom.request;
using ShoppingMall.ContractModel.OrderModel;
using ShoppingMall.Service.BatchCustom;
using ShoppingMall.Service.Custom;
using System.Collections.Generic;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers.BatchCustom
{

    /// <summary>
    /// 批量定制单相关
    /// </summary>
    [RoutePrefix("BatchCustom")]
    public class BatchCustomOrderController : BaseApiController
    {

        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Order/Cancel")]
        public ResponseModel CancelOrder(CancelOrderRequest request)
        {
            return BatchCustomOrderService.GetInstance.CancelOrder(request);
        }

        /// <summary>
        /// 确认打款
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("ReturnOrder/Delivered")]
        public ResponseModel BCustomDelivered(BCustomDeliveredRequest request)
        {
            return BatchCustomOrderService.GetInstance.BCustomDelivered(request);
        }

        /// <summary>
        /// 申请退款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Order/ApplyReturn")]
        public ResponseModel<BatchCustomReturnOrderDto> ApplyReturnOrder(BCApplyReturnOrderRequest request) {
            return BatchCustomOrderService.GetInstance.ApplyReturnOrder(request);
        }
    }
}
