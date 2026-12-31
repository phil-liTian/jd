using Microsoft.AspNetCore.Mvc;
using Raven.Rpc.Tracing;
using Raven.Rpc.Tracing.Helpers;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.TiktokApplet.Model;
using ShoppingMall.ContractModel.TiktokApplet.Request;
using ShoppingMall.Service.DouYinApplet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;


namespace ShoppingMall.Service.HostCore.Controllers.DouYinApplet
{
    /// <summary>
    /// 抖音小程序
    /// </summary>
    [Route("[controller]/[action]")]
    public class TiktokAppletController : BaseApiController
    {

        /// <summary>
        /// 商品审核通知
        /// </summary>
        [HttpPost]
        public TiktokBaseModel<object> ProductNotify(TiktokProductSyncRequest request)
        {
            var result = TiktokOrderService.GetInstance.ProductNotify(TiktokOrderService.GetInstance.GetHeaderValue(Request), request);
            Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("result", result);
            return result;
        }


        /// <summary>
        /// 预下单节点
        /// </summary>
        [HttpPost]
        public TiktokBaseModel<TiktokPreCreateOrderModel> PreCreateOrder(TiktokNotifyRequest request)
        {
            var result = TiktokOrderService.GetInstance.PreCreateOrder(TiktokOrderService.GetInstance.GetHeaderValue(Request), request);
            Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("result", result);
            return result;
        }

        /// <summary>
        /// 退款扩展点
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public TiktokBaseModel<TiktokRefundCallbackModel> RefundCallback(TiktokNotifyRequest request)
        {
            var result = TiktokOrderService.GetInstance.RefundCallback(TiktokOrderService.GetInstance.GetHeaderValue(Request), request);
            Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("result", result);
            return result;
        }

        /// <summary>
        /// 获取抖音 client_token
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<TiktokClientTokenModel>> GetTiktokClientToken(GetTiktokClientTokenRequest request)
        {
            var result = await TiktokOrderService.GetInstance.GetTiktokClientToken(request);
            Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("result", result);
            return result;
        }


        /// <summary>
        /// 支付通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public TiktokBaseModel<object> PayNotify(TiktokNotifyRequest request)
        {
            var result = TiktokPayService.GetInstance.PayNotify(TiktokOrderService.GetInstance.GetHeaderValue(Request), request);
            Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("result", result);
            return result;
        }


        /// <summary>
        /// 退款通知
        /// 商家未同步退款审核结果，为什么退款成功了？
        /// 退款审核有最后期限，一般是 3 天(从发起退款的时刻开始)，在退款申请回调/查询退款能获取到，商家需要在有效期内同步审核结果。有效期过后，系统将默认审核通过
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TiktokBaseModel<object>> RefundNotify(TiktokNotifyRequest request)
        {
            var result = await TiktokPayService.GetInstance.RefundNotify(TiktokOrderService.GetInstance.GetHeaderValue(Request), request);
            Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("result", result);
            return result;
        }


        /// <summary>
        /// 券码核销通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TiktokBaseModel<object>> VerifyNotify(TiktokNotifyRequest request)
        {
            var result = await TiktokVerifyService.GetInstance.VerifyNotify(TiktokOrderService.GetInstance.GetHeaderValue(Request), request);
            Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("result", result);
            return result;
        }

        /// <summary>
        /// 券码撤销核销通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TiktokBaseModel<object>> VerifyCancelNotify(TiktokNotifyRequest request)
        {
            var result = await TiktokVerifyService.GetInstance.VerifyCancelNotify(TiktokOrderService.GetInstance.GetHeaderValue(Request), request);
            Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("result", result);
            return result;
        }
    }
}
