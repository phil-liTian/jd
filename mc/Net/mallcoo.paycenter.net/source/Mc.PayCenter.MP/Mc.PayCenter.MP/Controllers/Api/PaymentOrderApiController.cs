using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Models.Api.Model;
using Mc.PayCenter.MP.Models.Api.Params;
using Mc.PayCenter.MP.Models.RefundOrder;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Service;
using Mc.PayCenter.Service.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.MP.Controllers.Api
{
    /// <summary>
    /// 支付订单功能相关api接口
    /// </summary>
    [CheckPermissionWebApi(PayCenterPermissionList.PayChannelEdit)]
    public class PaymentOrderApiController : BasicApiController
    {
        private static PaymentOrderService paymentOrderSer = SingleInstance<PaymentOrderService>.Instance;

        private static PayAccountService payAccountService = SingleInstance<PayAccountService>.Instance;
        private static RefundOrderService refunOrderSer = SingleInstance<RefundOrderService>.Instance;

        /// <summary>
        /// 获取订单统计金额
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<GetStatisticsAmountMoneyResponse>> GetOrderStatisticsAmount(GetStatisticsAmountMoneyRequest request)
        {
            GetStatisticsAmountMoneyResponse result = new GetStatisticsAmountMoneyResponse()
            {
                Amount = 0
            };
            var payAccounts = await payAccountService.GetPayAccountConfigsByMallId(request.MallID);

            //转换支付渠道
            List<int> payChannels = new List<int>();
            if (!string.IsNullOrEmpty(request.Channel) && request.Channel != "0")
            {
                var ary = request.Channel.Split(',');
                foreach (var c in ary)
                {
                    int chan;
                    if (int.TryParse(c, out chan))
                    {
                        payChannels.Add(chan);
                    }
                }
            }
            var accountId = string.Empty;
            //通过收款方查询accountId
            if (!string.IsNullOrEmpty(request.Payee))
            {
                //先去查payAccountConfig
                var payAccount = payAccounts.FirstOrDefault(l => l.DisplayName == request.Payee);
                if (payAccount != null)
                {
                    accountId = payAccount.ID;
                }
                else
                {
                    //再查shopAccount
                    var shopAccount = await payAccountService.GetShopPayAccountByShopName(request.MallID, request.Payee);
                    if (shopAccount != null)
                    {
                        accountId = "ISV" + "_" + request.MallID + "_" + shopAccount.ID;
                    }
                }
                //找不到数据
                if (string.IsNullOrEmpty(accountId))
                {
                    return PayResponse<GetStatisticsAmountMoneyResponse>.Success(result);
                }
            }
            //支付成功金额
            decimal paymentAmount = 0;
            //支付成功金额
            paymentAmount = await paymentOrderSer.GetOrderStatisticsAmountAsync(mallID: request.MallID, id: request.ID, combineOrderId: request.CombineOrderId, orderno: request.OrderNo, transactionid: request.TransactionId, payState: request.PayState, payChannels: payChannels, payTarget: request.PayTarget, startPaymentTime: request.StartPaymentTime, endPaymentTime: request.EndPaymentTime, startPaymentTime2: request.StartPaymentTime2, endPaymentTime2: request.EndPaymentTime2, accountId: accountId,payeeAccount:request.PayeeAccount);

            result.Amount = paymentAmount;

            return PayResponse<GetStatisticsAmountMoneyResponse>.Success(result);
        }


        /// <summary>
        /// 获取退单统计金额
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<GetRefundOrderStatisticsAmountModel>> GetRefundOrderStatisticsAmount(SearchRefundOrderModel refundModel)
        {
            GetRefundOrderStatisticsAmountModel result = new GetRefundOrderStatisticsAmountModel()
            {
                Amount = 0
            };
            var refundedAmount = await refunOrderSer.GetRefundOrderStatisticsAmount(mallId: refundModel.MallID, id: refundModel.ID, refundno: refundModel.RefundNo, orderno: refundModel.OrderNo, payOrderId: refundModel.PayOrderId,
                 state: refundModel.RefundState, channel: refundModel.Channel, refundType: refundModel.RefundType, payTarget: refundModel.PayTarget, refundTransaction: refundModel.RefundTransaction,
                 startCreateTime: refundModel.StartCreateTime, endCreateTime: refundModel.EndCreateTime);
            result.Amount = refundedAmount;
            return PayResponse<GetRefundOrderStatisticsAmountModel>.Success(result);
        }
    }
}