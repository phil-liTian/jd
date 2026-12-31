using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel.TiktokApplet.Model;
using ShoppingMall.ContractModel.TiktokApplet.Request;
using ShoppingMall.Open.Business;
using ShoppingMall.Open.Service.HostWeb.Common;

namespace ShoppingMall.Open.Service.HostWeb.Controllers
{
    /// <summary>
    /// 抖音小程序相关
    /// </summary>
    [Route("[controller]/[action]")]
    public class TiktokAppletController : BaseController
    {

        private TiktokAppletBusiness _tiktokAppletBusiness;

        private readonly ILogger<TiktokAppletController> _logger;

        public TiktokAppletController(TiktokAppletBusiness tiktokAppletBusiness, ILogger<TiktokAppletController> logger)
        {
            this._tiktokAppletBusiness = tiktokAppletBusiness;
            _logger = logger;
        }

        /// <summary>
        /// 商品审核通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [HttpPost]
        public async Task<TiktokBaseModel<string>> ProductNotify(TiktokProductSyncRequest request)
        {
            request.HttpBody = await RequestHelper.GetRequestBody(Request);
            var result= await _tiktokAppletBusiness.ProductNotify(request, Request.GetHeaderDict());
            Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("result", result);
            return result;
        }

        /// <summary>
        /// 预下单节点
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [HttpPost]
        public async Task<TiktokBaseModel<TiktokPreCreateOrderModel>> PreCreateOrder(TiktokNotifyRequest request)
        {
            request.HttpBody = await RequestHelper.GetRequestBody(Request);
            var result = await _tiktokAppletBusiness.PreCreateOrder(request, Request.GetHeaderDict());
            Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("result", result);
            return result;
        }

        /// <summary>
        /// 退款扩展点
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [HttpPost]
        public async Task<TiktokBaseModel<TiktokRefundCallbackModel>> RefundCallback(TiktokNotifyRequest request)
        {
            request.HttpBody = await RequestHelper.GetRequestBody(Request);
            var result = await _tiktokAppletBusiness.RefundCallback(request, Request.GetHeaderDict());
            Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("result", result);
            return result;
        }


        /// <summary>
        /// 支付通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TiktokBaseModel<object>> PayNotify(TiktokNotifyRequest request)
        {
            request.HttpBody = await RequestHelper.GetRequestBody(Request);
            var result = await _tiktokAppletBusiness.PayNotify(request, Request.GetHeaderDict());
            Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("result", result);
            return result;
        }



        /// <summary>
        /// 退款通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TiktokBaseModel<object>> RefundNotify(TiktokNotifyRequest request)
        {
            request.HttpBody = await RequestHelper.GetRequestBody(Request);
            var result = await _tiktokAppletBusiness.RefundNotify(request, Request.GetHeaderDict());
            Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("result", result);
            return result;
        }

        /// <summary>
        /// 核销通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TiktokBaseModel<object>> VerifyNotify(TiktokNotifyRequest request)
        {
            request.HttpBody = await RequestHelper.GetRequestBody(Request);
            var result = await _tiktokAppletBusiness.VerifyNotify(request, Request.GetHeaderDict());
            Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("result", result);
            return result;
        }

        /// <summary>
        /// 撤销核销通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TiktokBaseModel<object>> VerifyCancelNotify(TiktokNotifyRequest request)
        {
            request.HttpBody = await RequestHelper.GetRequestBody(Request);
            var result = await _tiktokAppletBusiness.VerifyCancelNotify(request, Request.GetHeaderDict());
            Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("result", result);
            return result;
        }
    }


}
