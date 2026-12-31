using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.OrderModel;
using ShoppingMall.ContractModel.ShoppingService.Order;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers
{
    [Route("[controller]")]
    public class OrderController : BaseApiController
    {
        #region 获取‘交易完成’的订单信息

        /// <summary>
        /// 获取‘交易完成’的订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetCompletedOrders")]
        public ResponseModel<OrderResponse> GetCompletedOrders(GetCompletedOrderRequest request)
        {
            return OrderService.GetInstance.GetCompletedOrders(request);
        }

        #endregion

        /// <summary>
        /// 批量获取订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetOrderInfoBatch")]
        public ResponseModel<OrderResponse> GetOrderInfoBatch(GetOrderInfoBatchRequest request)
        {
            return OrderService.GetInstance.GetOrderInfoBatch(request);
        }

        /// <summary>
        /// 订单取消接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Cancel")]
        public ResponseModel CancelOrder(CancelOrderRequest request)
        {
            return OrderService.GetInstance.CancelOrder(request);
        }


        /// <summary>
        /// 自提核销查询订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Verify/Query")]
        public async Task<ResponseModel<VerifyQueryModel>> VerifyQuery(GetPickUpOrderInfoRequest request)
        {
            return await OrderService.GetInstance.VerifyQuery(request);
        }


        /// <summary>
        /// 自提码验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("PickUp/Verify")]
        public async Task<ResponseModel<List<OrderPickUpResult>>> Verify(PickUpOrderVerifyRequest request)
        {
            return await OrderService.GetInstance.VerifyForThird(request);
        }

    }
}
