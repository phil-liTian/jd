using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.ClientApp.Service;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 订单
    /// </summary>
    public class OrderController : BaseApiController
    {
        private static ActivityOrderService orderSer = new ActivityOrderService();

        #region 支付完成回调
        /// <summary>
        /// 支付完成回调
        /// </summary>
        /// <param name="payNotify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<CodeEnum>> PayCallback(Mc.PayCenter.Protocol.AppPayNotify payNotify)
        {
            ResponseModel response =await orderSer.PayOrderCallBack(payNotify);
            
            Raven.Rpc.IContractModel.ResponseModel<CodeEnum> notifyResponse = new Raven.Rpc.IContractModel.ResponseModel<CodeEnum>()
            {
                Code =(Mc.Mall.Code.CodeEnum) response.Code,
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
        public async Task<ResponseModel> RefundCallback(Mc.PayCenter.Protocol.AppRefundNotify refundNotify)
        {
            return await orderSer.RefundCallback(refundNotify);
        }
        #endregion

    }
}
