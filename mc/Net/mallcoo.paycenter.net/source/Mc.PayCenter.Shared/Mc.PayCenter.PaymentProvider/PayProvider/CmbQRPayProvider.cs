using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK.CmbPay;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.CmbQRPay)]
    public class CmbQRPayProvider : CmbPayprovider
    {

        public CmbQRPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            
        }


        /// <summary>
        /// 获取支付参数
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        protected override async Task<PayParams> GetPayParams(PaymentOrder order, CmbPayAccount account, string openid, string returnUrl, string flowId)
        {
            var submitHtml = CmbPayUtil.QRPayUnifiedOrder(account, order, returnUrl);
            PayParams result = new Protocol.PayParams()
            {
                CmbParams = new CmbParams()
                {
                    SubmitHtml = submitHtml
                }
            };
            return result;
        }


        /// <summary>
        /// 进行退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, CmbPayAccount account)
        {
            //取出支付单信息
            var paymentOrder = await _payOrderRepository.GetAsync(order.PayOrderId);
            var result = await CmbPayUtil.RefundV2(order, account, paymentOrder);
            var refundResult = new RefundCreateResult { State = ResultState.Watting };
            if (result.rspData.rspCode == "SUC0000")//支付成功
            {
                refundResult.State = ResultState.Success;
                refundResult.TransactionId = result.rspData.bankSerialNo;
            }
            else
            {
                refundResult.State = ResultState.Failed;
                refundResult.ErrCode = result.rspData.rspCode;
                refundResult.ErrMsg = result.rspData.rspMsg;
            }
            return refundResult;
        }

        /// <summary>
        /// 退款接口
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task DoRefundQuery(RefundOrder order, CmbPayAccount account)
        {
            var result = await CmbPayUtil.RefundQueryV2(order, account);
            bool state = false;
            RefundOrderQueryResultEntity entity = null;
            if (Convert.ToInt32(result.rspData.dataCount) > 0 && !string.IsNullOrEmpty(result.rspData.dataList))
            {
                var list = CmbDataBuilder.ConvertToList(result.rspData.dataList);
                if (list.Any(l => l.bankSerialNo == order.RefundTransactionId))
                {
                    entity = list.FirstOrDefault(l => l.bankSerialNo == order.RefundTransactionId);
                    if (entity.orderStatus == "210")
                    {
                        state = true;
                    }
                }
            }
            if (state)
            {
                RefundNotify notify = new RefundNotify()
                {
                    AppId = "",
                    Buyer = account.MerchantNo,
                    RefundNo = entity.bankSerialNo,
                    RefundAmount = Convert.ToDecimal(entity.amount),
                    TimeEnd = DateTime.ParseExact(entity.bankDate + entity.bankTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                    TransactionId = entity.bankSerialNo,
                };
                await _payProcess.RefundCompleted(order, notify);
                return;
            }
            //其余情况直接return
            return;

        }
    }
}
