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
    public class TiktokAppletController : BaseApiController
    {

        /// <summary>
        /// 商品审核通知
        /// </summary>
        public TiktokBaseModel<object> ProductNotify(TiktokProductSyncRequest request)
        {
            return TiktokOrderService.GetInstance.ProductNotify(TiktokOrderService.GetInstance.GetHeaderValue(Request), request);
        }


        /// <summary>
        /// 预下单节点
        /// </summary>
        [HttpPost]
        public TiktokBaseModel<TiktokPreCreateOrderModel> PreCreateOrder(TiktokNotifyRequest request)
        {
            return TiktokOrderService.GetInstance.PreCreateOrder(TiktokOrderService.GetInstance.GetHeaderValue(Request), request);
        }

        /// <summary>
        /// 退款扩展点
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public TiktokBaseModel<TiktokRefundCallbackModel> RefundCallback(TiktokNotifyRequest request)
        {
            return TiktokOrderService.GetInstance.RefundCallback(TiktokOrderService.GetInstance.GetHeaderValue(Request), request);
        }

        /// <summary>
        /// 获取抖音 client_token
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("TiktokApplet/GetTiktokClientToken")]
        public async Task<ResponseModel<TiktokClientTokenModel>> GetTiktokClientToken(GetTiktokClientTokenRequest request)
        {
            return await TiktokOrderService.GetInstance.GetTiktokClientToken(request);
        }


        /// <summary>
        /// 支付通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public TiktokBaseModel<object> PayNotify(TiktokNotifyRequest request)
        {
            return TiktokPayService.GetInstance.PayNotify(TiktokOrderService.GetInstance.GetHeaderValue(Request), request);
        }


        /// <summary>
        /// 退款通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public TiktokBaseModel<object> RefundNotify(TiktokNotifyRequest request)
        {
            return TiktokPayService.GetInstance.RefundNotify(TiktokOrderService.GetInstance.GetHeaderValue(Request), request);
        }
    }
}
