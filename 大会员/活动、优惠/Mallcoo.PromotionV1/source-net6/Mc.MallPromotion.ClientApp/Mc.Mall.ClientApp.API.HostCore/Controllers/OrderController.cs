using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 订单
    /// </summary>
    [Route("[controller]/[action]")]
    [ApiController]
    public class OrderController : BaseApiController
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
        public Raven.Rpc.IContractModel.ResponseModel<CodeEnum> PayCallback(Mc.PayCenter.Protocol.Std.AppPayNotify payNotify)
        {

            //ResponseModel response = await orderSer.PayOrderCallBack(payNotify);

            Raven.Rpc.IContractModel.ResponseModel<CodeEnum> notifyResponse = new Raven.Rpc.IContractModel.ResponseModel<CodeEnum>()
            {
               /* Code = (Mc.Mall.Code.CodeEnum)response.Code,
                Message = response.Message*/
               Code = Mc.Mall.Code.CodeEnum.Toast,
               Message = "当前API支付回调已关闭"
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
        public ResponseModel RefundCallback(Mc.PayCenter.Protocol.Std.AppRefundNotify refundNotify)
        {
            //return await orderSer.RefundCallback(refundNotify);
            return new ResponseModel()
            {
                Code = Mc.Mall.Code.CodeEnum.Toast.GetValue(),
                Message = "当前API退款回调已关闭"
            };
        }
        #endregion
    }
}
