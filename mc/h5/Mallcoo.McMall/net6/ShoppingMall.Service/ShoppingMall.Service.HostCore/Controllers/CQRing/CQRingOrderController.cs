using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.CQRing.Request;
using ShoppingMall.ContractModel.CQRing.Response;
using ShoppingMall.Service.CQRing;

namespace ShoppingMall.Service.HostCore.Controllers.CQRing
{
    /// <summary>
    /// 重庆光环 定制接口 （接入开放平台）
    /// </summary>
    [Route("CQRing")]
    public class CQRingOrderController : BaseApiController
    {

        /// <summary>
        /// 获取订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("Order/GetList")]
        public ResponseModel<CQRingGetOrderListModel> GetOrderList([FromBody] CQRingGetOrderListRequest request)
        {
            return CQRingOrderService.GetInstance.GetOrderList(request);
        }


        /// <summary>
        /// 订单发货
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("Order/Deliver")]
        public ResponseModel OrderDeliver([FromBody] CQRingOrderDeliverRequest request)
        {
            return CQRingOrderService.GetInstance.OrderDeliver(request);
        }


        /// <summary>
        /// 获取订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("Get/Order")]
        public ResponseModel<CQRingGetOrderModel> GetOrder([FromBody] CQRingGetOrderRequest request)
        {
            return CQRingOrderService.GetInstance.GetOrder(request);
        }
    }
}
