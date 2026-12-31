using Mc.PayCenter.IService;
using Mc.PayCenter.OffLineContract.LaKaLa;
using Mc.PayCenter.OffLineContract.Request;
using Mc.PayCenter.OffLineContract.Response;
using Mc.PayCenter.ServerHost.Filters;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ServerHost.Controllers
{
    [ModelValidate]
    [Route("OffLineCallback/[action]")]
    public class OffLineCallbackController : ApiControllerBase
    {
        readonly IOffLineTradeService _service;

        public OffLineCallbackController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _service = ObjectFactory.GetInstance<IOffLineTradeService>(_services);
        }

        [HttpPost]
        public async Task<OffLineResponse> AliTrade(AliOffLineOrderRequest order)
        {
            return await _service.AliOrder(order);
        }

        /// <summary>
        /// 天猫云mall商圈交易通知
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<OffLineResponse> AliTmallTrade(AliTmallOffLineOrderRequest order)
        {
            return await _service.AliTmallOrder(order);
        }

        [HttpPost]
        public async Task<LaResponse<CreateOrderResponse>> LakalaCreate(CreateOrderRequest request)
        {
            return await _service.CreateOrder(request);
        }
        [HttpPost]
        public async Task<LaResponse> LakalaSyncOrder(SyncOrderRequest request)
        {
            return await _service.SyncOrder(request);
        }
        [HttpPost]
        public async Task<LaResponse> LakalaSyncPayResult(SyncPayResultRequest request)
        {
            return await _service.SyncPayResult(request);
        }
        [HttpPost]
        public async Task<LaResponse<OrderQueryResponse>> LakalaOrderQuery(OrderQueryRequest request)
        {
            return await _service.OrderQuery(request);
        }
        [HttpPost]
        public async Task<LaResponse<RefundResponse>> LakalaRefund(RefundRequest request)
        {
            return await _service.Refund(request);
        }
        [HttpPost]
        public async Task<LaResponse> LakalaSyncRefundResult(RefundResultRequest request)
        {
            return await _service.SyncRefund(request);
        }
        [HttpPost]
        public async Task<LaResponse<RefundQueryResponse>> LakalaRefundQuery(RefundQueryRequest request)
        {
            return await _service.RefundQuery(request);
        }
        [HttpPost]
        public async Task<LaResponse> LakalaCancelOrder(CancelOrderRequest request)
        {
            return await _service.CancelOrder(request);
        }

        /// <summary>
        /// 微信商圈
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<OffLineResponse> WxTrade(WxOffLineOrderRequest order)
        {
            return await _service.WxOrder(order);
        }
        /// <summary>
        /// 云闪付消费通知
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Protocol.PayResponse> YunShanFuTrade(Protocol.YunShanFuTradeRequest order)
        {
            return await _service.YunShanFuOrder(order);
        }

        /// <summary>
        /// 美团消费通知
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<OffLineResponse> MeiTuanTrade(MeiTuanOffLineOrderRequest order)
        {
            return await _service.MeiTuanTrade(order);
        }
    }
}
