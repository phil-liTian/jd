using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ServerHost.Controllers
{
    /// <summary>
    /// 此接口只作为分账功能使用
    /// </summary>
    [Route("Combine/[action]")]
    public class CombineOrderController : ApiControllerBase
    {
        readonly ICombineOrderService _service;
        //readonly IRefundOrderService _refundService;
        static Log _log = new Log(nameof(CombineOrderController));
        public CombineOrderController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _service = ObjectFactory.GetInstance<ICombineOrderService>(_services);
        }

        /// <summary>
        /// 合单订单创建
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<PayOrderResponse>> CreateOrder(CombineOrderRequest request)
        {
            if (!PayOrderRequest.Validate(request, out string errMsg))
            {
                throw new McPayException(ResponseCode.InvalidParam, errMsg);
            }

            var response = await _service.CreatePayOrder(request);
            return new PayResponse<PayOrderResponse>(response);

        }

        [HttpPost]
        public async Task<PayResponse<PayParams>> GetPayParams(PayRequest request)
        {
            var paramers = await _service.GetPayParams(request);
            return new PayResponse<PayParams>(paramers);
        }

        /// <summary>
        /// 创建退款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<RefundResponse>> CreateRefund(NewRefundRequest request)
        {
            if (!RefundRequest.Validate(request, out string errMsg))
            {
                throw new McPayException(ResponseCode.InvalidParam, errMsg);
            }
            var result = await _service.RefundCreate(request);
            return new PayResponse<RefundResponse>(result);
        }

        [HttpPost]
        public async Task<PayResponse<PayOrderResponse>> OrderQuery(OrderQueryRequest request)
        {
            var paramers = await _service.QueryOrder(request);
            return new PayResponse<PayOrderResponse>(paramers);

        }

        /// <summary>
        /// 查询合单的支付状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<NewPayOrderStatus>> OrderStateQuery(OrderQueryRequest request)
        {
            NewPayOrderStatus paramers = await _service.OrderStateQuery(request);
            return new PayResponse<NewPayOrderStatus>(paramers);
        }

        /// <summary>
        /// 获取订单相关信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<PayOrderLogResponse>> GetOrderInfo(OrderLogRequest request)
        {
            var list = await _service.PayOrderInfoQuery(request);
            return new PayResponse<PayOrderLogResponse>(list);
        }


        /// <summary>
        /// 统一订单关闭
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<OrderUnifiedClosedResponse>> UnifiedClosedOrder(OrderUnifiedClosedRequest request)
        {
            await _service.UnifiedClosedOrder(request);
            return PayResponse<OrderUnifiedClosedResponse>.Success(new OrderUnifiedClosedResponse());
        }
    }
}


