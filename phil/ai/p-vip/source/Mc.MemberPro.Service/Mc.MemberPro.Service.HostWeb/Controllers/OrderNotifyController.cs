using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Mc.MemberPro.ContractModel.Service.V1.Order;
using Microsoft.AspNetCore.Mvc;

namespace Mc.MemberPro.Service.HostCore.Controllers
{
    /// <summary>
    /// 订单回调Controller
    /// </summary>
    [Route("Order/Notify/v1")]
    public class OrderNotifyController : BaseApiController
    {
        private readonly OrderPayService orderPayService;

        public OrderNotifyController(OrderPayService orderPayService)
        {
            this.orderPayService = orderPayService;
        }

        #region 订单支付完成回调
        /// <summary>
        /// 订单支付完成回调通知
        /// </summary>
        /// <param name="payNotify">通知实体</param>
        /// <returns></returns>
        [HttpPost]
        [Route("Payed")]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<CodeEnum>> Payed(Mc.PayCenter.Protocol.Std.AppPayNotify payNotify)
        {
            ResponseModel response = await orderPayService.Payed(payNotify);
            //支付中心要的是完整的名称
            Raven.Rpc.IContractModel.ResponseModel<CodeEnum> notifyResponse = new Raven.Rpc.IContractModel.ResponseModel<CodeEnum>()
            {
                Code = (CodeEnum)response.Code,
                Message = response.Message
            };
            return notifyResponse;
        }

        #endregion

        #region 订单退款完成回调
        /// <summary>
        /// 订单退款完成回调
        /// </summary>
        /// <param name="refundNotify">通知实体</param>
        /// <returns></returns>
        [HttpPost]
        [Route("Refund")]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<CodeEnum>> Refund(Mc.PayCenter.Protocol.Std.AppRefundNotify refundNotify)
        {
            ResponseModel response = await orderPayService.Refund(refundNotify);
            //支付中心要的是完整的名称
            Raven.Rpc.IContractModel.ResponseModel<CodeEnum> notifyResponse = new Raven.Rpc.IContractModel.ResponseModel<CodeEnum>()
            {
                Code = (CodeEnum)response.Code,
                Message = response.Message
            };
            return notifyResponse;
        }
        #endregion

        #region 批量关闭指定的待支付订单
        /// <summary>
        /// 批量关闭指定的待支付订单
        /// </summary>
        /// <param name="payNotify">通知实体</param>
        /// <returns></returns>
        [HttpPost]
        [Route("BulkClose/ExpiredOrders")]
        public async Task<ResponseModel> BulkCloseExpiredOrders(BCExpiredOrdersRequest request)
        {
            return await orderPayService.BulkCloseExpiredOrders(request);
        }

        #endregion

        #region 兑换码，支付金额为0的订单完成
        /// <summary>
        /// 兑换码，支付金额为0的订单完成
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Released")]
        public async Task<ResponseModel> Released(ReleasedRequest request)
        {
            return await orderPayService.Released(request);
        }

        #endregion


    }
}