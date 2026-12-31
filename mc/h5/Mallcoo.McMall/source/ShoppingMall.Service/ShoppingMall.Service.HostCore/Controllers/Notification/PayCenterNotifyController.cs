using Mallcoo.Transfer.Protocol;
using Mc.PayCenter.Protocol;
using Newtonsoft.Json;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ShoppingService.Order;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Service.HostCore.Filter;
using ShoppingMall.Service.YOD;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers
{
    /// <summary>
    /// 专用于支付中心通知，不可暴露方法到Client中
    /// </summary>
    public class PayCenterNotifyController : BaseApiController
    {
        #region 订单支付完成回调

        /// <summary>
        /// 订单支付完成回调
        /// </summary>
        /// <param name="payNotify"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Notify/PayNotify")]
        public Raven.Rpc.IContractModel.ResponseModel<CodeEnum> PayNotify(AppPayNewNotify payNotify)
        {
            //var test = "{\"PayOrderId\":\"COtde202004081339160000002962\",\"OrderNo\":\"tde_1343BD81029610156261\",\"PaymentTime\":\"2020-04-09T14:04:49\",\"Amount\":0.01,\"PayChannel\":89,\"TransactionId\":\"2020040722001467691435456879\",\"Buyer\":\"2088902490367699\",\"Header\":{}}";
            //test = "{\"OrderPayNotify\":[{\"PayOrderId\":\"POtde202007021454430000006408\",\"OrderNo\":\"tr1343CFE10296100443810000810\",\"Amount\":0.03,\"PayChannel\":33,\"TransactionId\":\"4336700635202007029550555828\"}],\"PayOrderId\":\"COtde202007021454430000006407\",\"OrderNo\":\"tde_1343CFE1029610157748\",\"PaymentTime\":\"2020-07-02T14:55:00+08:00\",\"Amount\":0.03,\"PayChannel\":33,\"TransactionId\":null,\"Buyer\":null}";
            //payNotify = JsonConvert.DeserializeObject<Mc.PayCenter.Protocol.AppPayNewNotify>(test);

            var response = PayCenterService.GetInstance.PayCallBack(payNotify);

            //支付中心要的是完整的名称
            Raven.Rpc.IContractModel.ResponseModel<CodeEnum> notifyResponse = new Raven.Rpc.IContractModel.ResponseModel<CodeEnum>()
            {
                Code = (CodeEnum)response.Code,
                Message = response.Message
            };
            return notifyResponse;
        }


        /// <summary>
        /// 支付回调（验签）
        /// </summary>
        /// <param name="payNotify"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Notify/PayNotifyBySign")]
        public ResponseModel PayNotifyBySign(PayCallBackRequest payNotify)
        {
            return PayCenterService.GetInstance.PayNotifyBySign(payNotify);
        }

        #endregion

        #region 退款完成回调
        /// <summary>
        /// 退款完成回调 - 提供给支付中心回调，不需要签名
        /// </summary>
        /// <param name="refundNotify"></param>
        /// <param name="updateName"></param>
        /// <param name="isLocal"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Notify/RefundNotify")]
        public Raven.Rpc.IContractModel.ResponseModel<CodeEnum> RefundNotify(AppRefundNotify refundNotify)
        {
            //string test = "{\"RefundId\":\"ROtde202007021709120000000924\",\"RefundNo\":\"rfd1343CFE1029610001356\",\"TransactionId\":\"4316600102202007024899518733\",\"RefundTime\":\"2020-07-02T17:09:59.921+08:00\",\"Success\":true,\"ErrMsg\":\"\"}";
            //refundNotify = JsonConvert.DeserializeObject<Mc.PayCenter.Protocol.AppRefundNotify>(test);
            RefundNotifyRequest refundNotifyRequest = new RefundNotifyRequest()
            {
                RefundId = refundNotify.RefundId,
                RefundNo = refundNotify.RefundNo,
                TransactionId = refundNotify.TransactionId,
                RefundTime = refundNotify.RefundTime,
                Success = refundNotify.Success,
                ErrMsg = refundNotify.ErrMsg
            };

            var response = PayCenterService.GetInstance.RefundCallBack(refundNotifyRequest, "支付中心", true);

            //支付中心要的是完整的名称
            Raven.Rpc.IContractModel.ResponseModel<CodeEnum> notifyResponse = new Raven.Rpc.IContractModel.ResponseModel<CodeEnum>()
            {
                Code = (CodeEnum)response.Code,
                Message = response.Message
            };
            return notifyResponse;
        }

        /// <summary>
        /// 退款完成回调 - 提供给其它应用使用，需要签名
        /// </summary>
        /// <param name="refundNotify"></param>
        /// <param name="updateName"></param>
        /// <param name="isLocal"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateSign]
        [Route("Notify/RefundNotifySigned")]
        public ResponseModel<CodeEnum> RefundNotifySigned(RefundNotifyRequest signedRefundNotify)
        {
            return PayCenterService.GetInstance.RefundCallBack(signedRefundNotify, signedRefundNotify.NotifySource.GetDesc(), signedRefundNotify.IsCheckLock, signedRefundNotify.IsOffline);
        }


        #endregion

        #region 分销佣金提现回调

        /// <summary>
        /// 分销佣金提现回调
        /// </summary>
        /// <param name="requst"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Notify/WithDrawSuccessNotify")]
        public Raven.Rpc.IContractModel.ResponseModel<CodeEnum> TransferSuccessNotify(WithDrawSuccessNotifyParam requst)
        {
            var response = TransferService.GetInstance.WithDrawCallBack(requst);

            //TODO: 分佣方回调接口要的是完整的名称: WithDrawSuccessNotifyModel
            Raven.Rpc.IContractModel.ResponseModel<CodeEnum> notifyResponse = new Raven.Rpc.IContractModel.ResponseModel<CodeEnum>()
            {
                Code = (CodeEnum)response.Code,
                Message = response.Message
            };
            return notifyResponse;
        }

        #endregion

        #region 酉无忌 分销佣金提现回调

        /// <summary>
        /// 分销佣金提现回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Notify/Create/TransferOrderSuccess")]
        public Raven.Rpc.IContractModel.ResponseModel<CodeEnum> TransferCreateSuccess(WithDrawSuccessNotifyParam request)
        {
            return YODOrderService.GetInstance.TransferCreateSuccess(request);
        }
        #endregion

        #region 批量定制-支付回调
        /// <summary>
        /// 批量定制-支付回调
        /// </summary>
        /// <param name="payNotify"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Notify/BCustomPayNotify")]
        public Raven.Rpc.IContractModel.ResponseModel<CodeEnum> BCustomPayNotify(AppPayNewNotify payNotify)
        {
            //var test = "{\"PayOrderId\":\"COtde202004081339160000002962\",\"OrderNo\":\"tde_1343BD81029610156261\",\"PaymentTime\":\"2020-04-09T14:04:49\",\"Amount\":0.01,\"PayChannel\":89,\"TransactionId\":\"2020040722001467691435456879\",\"Buyer\":\"2088902490367699\",\"Header\":{}}";
            //test = "{\"OrderPayNotify\":[{\"PayOrderId\":\"POtde202007021454430000006408\",\"OrderNo\":\"tr1343CFE10296100443810000810\",\"Amount\":0.03,\"PayChannel\":33,\"TransactionId\":\"4336700635202007029550555828\"}],\"PayOrderId\":\"COtde202007021454430000006407\",\"OrderNo\":\"tde_1343CFE1029610157748\",\"PaymentTime\":\"2020-07-02T14:55:00+08:00\",\"Amount\":0.03,\"PayChannel\":33,\"TransactionId\":null,\"Buyer\":null}";
            //payNotify = JsonConvert.DeserializeObject<Mc.PayCenter.Protocol.AppPayNewNotify>(test);

            var response = PayCenterService.GetInstance.BatchCustomPayCallBack(payNotify);

            //支付中心要的是完整的名称
            Raven.Rpc.IContractModel.ResponseModel<CodeEnum> notifyResponse = new Raven.Rpc.IContractModel.ResponseModel<CodeEnum>()
            {
                Code = (CodeEnum)response.Code,
                Message = response.Message
            };
            return notifyResponse;
        }


        /// <summary>
        /// 批量定制-支付回调（验签）
        /// </summary>
        /// <param name="payNotify"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Notify/BCustomPayNotifyBySign")]
        public ResponseModel BCustomPayNotifyBySign(PayCallBackRequest payNotify)
        {
            return PayCenterService.GetInstance.BCustomPayNotifyBySign(payNotify);
        }
        #endregion

        #region 批量定制-退单回调

        /// <summary>
        /// 退款完成回调 - 提供给支付中心回调，不需要签名
        /// </summary>
        /// <param name="refundNotify"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Notify/BCustomRefundNotify")]
        public Raven.Rpc.IContractModel.ResponseModel<CodeEnum> BCustomRefundNotify(AppRefundNotify refundNotify)
        {
            var response = PayCenterService.GetInstance.BatchCustomRefundCallBack(refundNotify);

            //支付中心要的是完整的名称
            Raven.Rpc.IContractModel.ResponseModel<CodeEnum> notifyResponse = new Raven.Rpc.IContractModel.ResponseModel<CodeEnum>()
            {
                Code = (CodeEnum)response.Code,
                Message = response.Message
            };
            return notifyResponse;
        }


        /// <summary>
        /// 退款回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateSign]
        [Route("Notify/BCustomRefundNotifySigned")]
        public ResponseModel BCustomRefundNotifySigned(RefundNotifyRequest request)
        {
            return PayCenterService.GetInstance.BCustomRefundNotifySigned(request);
        }


        #endregion
    }
}
