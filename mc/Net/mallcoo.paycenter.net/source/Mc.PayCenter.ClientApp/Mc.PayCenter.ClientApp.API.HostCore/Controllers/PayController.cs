using Mc.PayCenter.ClientApp.API.ContractModel;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using Mc.Mobile.API.Util.Filters;
using UserConnect.Protocol.Request;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 支付接口
    /// </summary>
    //[CheckSSL]
    public class PayController : ApiControllerBase
    {
        private readonly PayApplication _app;

        public PayController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _app = ObjectFactory.GetInstance<PayApplication>(_services);
        }

        static readonly Log _log=new Log("PayController");
        /// <summary>
        /// 获取支付签名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckUserToken]
        public async Task<PaySignResponse> GetPaySign(PaySignRequest request)
        {
            if (request == null)
            {
                return new PaySignResponse {Code =(int)Enum.ResponseCode.PayParameterEmpty, Message = "参数不能为空：request"};
            }
            return await _app.GetPaySign(request);
        }
        /// <summary>
        /// 查询支付单接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //[HttpPost]
        //[CheckUserToken]
        //public async Task<GetPayOrderResponse> GetPayOrder(GetPayOrderRequest request)
        //{
        //    return await _app.GetPayOrderAndChannel(request, UID);
        //}

        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<PayOrderLogResponse>> GetOrderInfo(OrderLogRequest request)
        {
            request.UserId = UID;
            return await _app.GetPayOrderInfo(request);
        }
        [HttpPost]
        public async Task<ResponseModel<PayOrderLogResponse>> GetOrderInfoWithOutLogin(OrderLogRequest request)
        {
            return await _app.GetPayOrderInfo(request, false);
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<RefundLogResponse>> GetOrderLog(OrderQueryRequest request)
        {
            return await _app.GetRefundLog(request.OrderNo, UID,request.MallId);
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> GetPafServiceUrl(PafUserTokenRequest request)
        {
            try
            {
                request.UserId = UID;
                var response = await _app.GetPafServiceUrl(request);
                return new ResponseModel<string>()
                {
                    Code = response.Code,
                    Data = response.Data,
                    Message = response.Message
                };
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw;
            }
        }


        /// <summary>
        /// 上传支付参数结果
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<UploadPayParamsResultResponse>> UploadPayParamsResult(UploadPayParamsResultRequest request)
        {
            return await _app.UploadPayParamsResult(request);
        }

        /// <summary>
        /// 统一关闭订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<OrderUnifiedClosedResponse>> UnifiedClosedOrder(OrderUnifiedClosedRequest request)
        {
            return await _app.UnifiedClosedOrder(request);
        }

    }
}
