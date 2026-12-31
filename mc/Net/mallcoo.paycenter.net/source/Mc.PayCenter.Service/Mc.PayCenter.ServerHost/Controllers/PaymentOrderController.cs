using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ServerHost.Controllers
{

    [Route("Payment/[action]")]
    public class PaymentOrderController : ApiControllerBase
    {
        readonly IPaymentOrderService _service;
        readonly ICombineOrderService _combineService;
        private IPayChannelService payChannelService;
        static Log _log = new Log(nameof(PaymentOrderController));
        public PaymentOrderController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _service = ObjectFactory.GetInstance<IPaymentOrderService>(_services);
            _combineService = ObjectFactory.GetInstance<ICombineOrderService>(_services);
            payChannelService = ObjectFactory.GetInstance<IPayChannelService>(_services);
        }

        [HttpPost]
        public async Task<PayResponse<PayOrderResponse>> CreateOrder(PayOrderRequest request)
        {
            string errMsg;
            if (!PayOrderRequest.Validate(request, out errMsg))
            {
                return PayResponse<PayOrderResponse>.Error(-1, errMsg);
            }
            var response = await _service.CreatePayOrder(request);
            return new PayResponse<PayOrderResponse>(response);
        }

        /// <summary>
        /// 渠道预下单，获取对应的支付参数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<PayParams>> GetPayParams(PayRequest request)
        {
            PayParams paramers = null;
            var channelInfo = await payChannelService.GetPayChannelInfo(request.Channel);
            if (channelInfo != null && channelInfo.SupportCombine || request.SharingChannel == PayChannel.AllInSharing)
            {
                paramers = await _combineService.GetPayParams(request);
            }
            else
            {
                paramers = await _service.GetPayParams(request);
            }
            return new PayResponse<PayParams>(paramers);

        }
        [HttpPost]
        public async Task<PayResponse<PayOrderResponse>> OrderQuery(OrderQueryRequest request)
        {
            var paramers = await _service.QueryOrder(request);
            return new PayResponse<PayOrderResponse>(paramers);
        }

        [HttpPost]
        public async Task<PayResponse<PayOrderStatus>> OrderStateQuery(OrderQueryRequest request)
        {
            var paramers = await _service.OrderStateQuery(request);
            return new PayResponse<PayOrderStatus>(paramers);
        }
        //[HttpPost]
        //public async Task<PayResponse> CloseOrder(OrderQueryRequest request)
        //{
        //        await _service.CloseOrder(request);
        //        return new PayResponse();
        //}

        [HttpPost]
        public async Task<PayResponse<PayOrderLogResponse>> GetOrderInfo(OrderLogRequest request)
        {
            var list = await _service.PayOrderInfoQuery(request);
            return new PayResponse<PayOrderLogResponse>(list);
        }
        /// <summary>
        /// 支付宝免密支付（仅供车场使用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<AliNoSecResult>> AliNoSecPay(PayOrderRequest request)
        {
            var orderCreateResponse = await _service.CreatePayOrder(request, true);
            var payRequest = new PayRequest
            {
                OrderNo = orderCreateResponse.PayOrderId,
                Channel = (int)PayChannel.AliNoSec
            };
            var payResponse = await _service.GetPayParams(payRequest);
            return new PayResponse<AliNoSecResult>(payResponse.AliNoSec);
        }
        /// <summary>
        /// 微信免密支付（仅供车场使用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<WxNoSecResult>> WxNoSecPay(PayOrderRequest request)
        {
            var orderCreateResponse = await _service.CreatePayOrder(request, true);
            var payRequest = new PayRequest
            {
                OrderNo = orderCreateResponse.PayOrderId,
                Channel = (int)PayChannel.WxNoSec
            };
            var payResponse = await _service.GetPayParams(payRequest);
            return new PayResponse<WxNoSecResult>(payResponse.WxNoSec);
        }
        /// <summary>
        /// 招行免密支付（仅供车场使用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<CmbNoSecResult>> CmbNoSecPay(PayOrderRequest request)
        {
            var orderCreateResponse = await _service.CreatePayOrder(request, true);
            var payRequest = new PayRequest
            {
                OrderNo = orderCreateResponse.PayOrderId,
                Channel = (int)PayChannel.CmbNoSecPay
            };
            var payResponse = await _service.GetPayParams(payRequest);
            return new PayResponse<CmbNoSecResult>(payResponse.CmbNoSec);
        }
        /// <summary>
        /// 京东免密支付（仅供车场使用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<JdNoSecResult>> JdNoSecPay(PayOrderRequest request)
        {
            var orderCreateResponse = await _service.CreatePayOrder(request, true);
            var payRequest = new PayRequest
            {
                OrderNo = orderCreateResponse.PayOrderId,
                Channel = (int)PayChannel.JdNoSecPay
            };
            var payResponse = await _service.GetPayParams(payRequest);
            return new PayResponse<JdNoSecResult>(payResponse.JdNoSec);
        }

        /// <summary>
        /// 微信支付分免密支付（仅供车场使用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<WxPointNoSecResult>> WxPointNoSecPay(PayOrderRequest request)
        {
            var orderCreateResponse = await _service.CreatePayOrder(request, true);
            var payRequest = new PayRequest
            {
                OrderNo = orderCreateResponse.PayOrderId,
                Channel = (int)PayChannel.WxPointNoSec
            };
            var payResponse = await _service.GetPayParams(payRequest);
            return new PayResponse<WxPointNoSecResult>(payResponse.WxPointNoSec);
        }

        /// <summary>
        /// 支付宝小程序一键支付（仅供车场使用）
        /// 先创建支付单，再发起支付宝小程序渠道预下单，返回小程序唤起收银台所需参数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<AliMinOneKeyPayResponse>> AliMinOneKeyPay(AliMinOneKeyPayRequest request)
        {
            string errMsg;
            if (!PayOrderRequest.Validate(request, out errMsg))
            {
                return PayResponse<AliMinOneKeyPayResponse>.Error(-1, errMsg);
            }
            var orderCreateResponse = await _service.CreatePayOrder(request, true);
            var payRequest = new PayRequest
            {
                OrderNo = orderCreateResponse.PayOrderId,
                Channel = (int)PayChannel.AliMinPay,
                OpenId = request.OpenId,
                ReturnUrl = string.IsNullOrEmpty(request.NotifyReturnUrl) ? request.ReturnUrl : request.NotifyReturnUrl,
                LiteAppId = request.LiteAppId,
                PlanSelect = request.PlanSelect,
                SharingChannel = request.SharingChannel
            };
            var payResponse = await _service.GetPayParams(payRequest);
            var result = new AliMinOneKeyPayResponse
            {
                PayOrderId = orderCreateResponse.PayOrderId,
                TradeNo = payResponse?.AliParams?.Sn,
                Sn = payResponse?.AliParams?.Sn,
                PayOrderFlowId = payResponse?.PayOrderFlowId,
                OrderResultUrl = payResponse?.OrderResultUrl
            };
            return new PayResponse<AliMinOneKeyPayResponse>(result);
        }

        /// <summary>
        /// 上传支付参数结果
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<UploadPayParamsResultResponse>> UploadPayParamsResult(UploadPayParamsResultRequest request)
        {
            return await _service.UploadPayParamsResult(request);
        }
    }
}
