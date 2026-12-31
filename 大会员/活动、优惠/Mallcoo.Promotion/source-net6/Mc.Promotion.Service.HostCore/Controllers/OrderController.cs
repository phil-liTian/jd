using Mc.Mall.Code;
using Mc.Promotion.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Promotion.Service.HostCore.Controllers
{
    /// <summary>
    /// 支付回调
    /// </summary>
    [Route("[controller]/[action]")]
    public class OrderController : BaseController
    {
        #region 业务
        private readonly ActivityOrderService orderSer;
        public OrderController(ActivityOrderService orderSer)
        {
            this.orderSer = orderSer;
        }
        #endregion


        #region 支付完成回调
        /// <summary>
        /// 支付完成回调
        /// </summary>
        /// <param name="payNotify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<CodeEnum>> PayCallback(Mc.PayCenter.Protocol.Std.AppPayNotify payNotify)
        {
            ResponseModel response = await orderSer.PayOrderCallBack(payNotify);

            Raven.Rpc.IContractModel.ResponseModel<CodeEnum> notifyResponse = new Raven.Rpc.IContractModel.ResponseModel<CodeEnum>()
            {
                Code = (Mc.Mall.Code.CodeEnum)response.Code,
                Message = response.Message
            };
            return notifyResponse;
        }


        #endregion

        #region 退款回调
        /// <summary>
        /// 退款回调
        /// </summary>
        /// <param name="refundNotify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> RefundCallback(Mc.PayCenter.Protocol.Std.AppRefundNotify refundNotify)
        {
            return await orderSer.RefundCallback(refundNotify);
        }
        #endregion


    }
}
