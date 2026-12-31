using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using System.Configuration;
using System.Web;

namespace Mc.PayCenter.ServerHost.Controllers
{
    /// <summary>
    /// 退款单操作控制器
    /// </summary>
    [Route("Refund/[action]")]
    public class RefundOrderController : ApiControllerBase
    {
        readonly IRefundOrderService _service;

        public RefundOrderController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _service = ObjectFactory.GetInstance<IRefundOrderService>(_services);
        }

        [HttpPost]
        public async Task<PayResponse<RefundResponse>> CreateRefund(RefundRequest request)
        {
            try
            {
                string errMsg;
                if (!RefundRequest.Validate(request, out errMsg))
                {
                    return PayResponse<RefundResponse>.Error(-1, errMsg);
                }
                var result = await _service.RefundCreate(request);
                return new PayResponse<RefundResponse>(result);
            }
            catch (McPayException ex)
            {
                return PayResponse<RefundResponse>.Error(ex.Code, ex.Msg);
            }
            catch (System.Exception ex)
            {
                return PayResponse<RefundResponse>.Error(-1, ex.Message);
            }
        }

        [HttpPost]
        public async Task<PayResponse<RefundResponse>> RefundQuery(OrderQueryRequest request)
        {
            try
            {
                var result = await _service.RefundQuery(request);
                return new PayResponse<RefundResponse>(result);
            }
            catch (McPayException ex)
            {
                return PayResponse<RefundResponse>.Error(ex.Code, ex.Msg);
            }
            catch (System.Exception ex)
            {
                return PayResponse<RefundResponse>.Error(-1, ex.Message);
            }
        }
        [HttpPost]
        public async Task<PayResponse<RefundLogResponse>> GetRefundLog(OrderLogRequest request)
        {
            try
            {
                var list = await _service.GetRefundLog(request);
                return new PayResponse<RefundLogResponse>(list);
            }
            catch (McPayException ex)
            {
                return PayResponse<RefundLogResponse>.Error(ex.Code, ex.Msg);
            }
            catch (System.Exception ex)
            {
                return PayResponse<RefundLogResponse>.Error(-1, ex.Message);
            }
        }

        /// <summary>
        /// 待手动退款订单数量查询，提供给mp后台
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<ManualRefundOrderResponse>> GetManualRefundOrder(ManualRefundOrderRequest request)
        {
            var response = await _service.GetManualRefundOrder(request);
            if (response.Code == 1 && response.Data != null)
            {
                //提供response redirectUrl
                string redirectUrl = ConfigurationManager.AppSettings["ManualRefundOrderUrl"];
                if (!string.IsNullOrEmpty(redirectUrl))
                {
                    response.Data.RedirectUrl = HttpUtility.UrlDecode(string.Format(redirectUrl, request.MallId));
                }
            }
            return response;
        }

    }
}
