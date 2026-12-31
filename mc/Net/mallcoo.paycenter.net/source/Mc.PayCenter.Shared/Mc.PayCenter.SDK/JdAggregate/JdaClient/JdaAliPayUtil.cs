using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.JdAggregate.JdaRequest;
using Mc.PayCenter.SDK.JdAggregate.JdaResult;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.SDK.JdAggregate.JdaClient
{
    /// <summary>
    /// 京东聚合支付宝支付
    /// </summary>
    public class JdaAliPayUtil
    {
        private static readonly string ClientDomain = GlobalConfigContainerUtil.Instance().ClientDomain;
        private static readonly string JavaPayDomain = GlobalConfigContainerUtil.Instance().JavaPayDomain;
        private static readonly string creditFqQueryUrl = $"{JavaPayDomain}PlanCalculate";//支付试算地址

        const string UnifiedOrderUrl = "/v3/order/pay/create";//预下单接口地址
        const string OrderQueryUrl = "/v3/order/query";//订单状态查询接口
        const string DoRefundUrl = "/v3/order/refund/part";//订单发起退款

        /// <summary>
        /// 统一下单接口,目前没有合单支付，所以结构可能有点取舍
        /// </summary>
        /// <returns></returns>
        public static async Task<JdaBaseResult<JdaPayOrderCreateResult>> UnifiedOrder(CombinePaymentOrder order, List<PayOrderExtend> orderExtends, JdaPayAccount account, List<ShopChannelPayAccountConfig> channelPayAccounts, JdaShopApplyMentsInfo applyInfo, string returnUrl, string openId)
        {
            if (order.PaymentOrderList != null && order.PaymentOrderList.Count() > 1)
            {
                throw new McPayException(Enum.ResponseCode.ChannelNotSupportFund);
            }
            var paymentorder = order.PaymentOrderList[0];//这边如果出现异常，就出去
            var orderExtend = orderExtends[0];
            var channelPayAccount = channelPayAccounts[0];
            JdaPayOrderCreateRequest request = new JdaPayOrderCreateRequest()
            {
                agentNum = account.AgentNum,
                customerNum = channelPayAccount.CustomerNum,
                shopNum = channelPayAccount.ShopNum,
                //deviceInfo = "Test",
                bankType = "ALIPAY",
                bankProduct = "ACTIVE",
                requestNum = order.Id,
                amount = order.TotalAmount.ToString(),
                callbackUrl = $"{ClientDomain}api/pay/JdaPay/JdaAliPayCallBack",
                finishPageUrl = returnUrl,
                subOrderType = "NORMAL",
                //extraInfo = "",//这个字段可能需要放入版本号
                //goodsTag = "",//这个字段接口相关的优惠
                tradeTime = order.CreateTime.ToString("yyyyMMddHHmmss"),
                expireTime = ((int)(order.ExpireTime - order.CreateTime).TotalSeconds).ToString(),
                ip = "127.0.0.1",
                remark = "123123",
                authId = openId
            };
            return await JdaPayClient.PostAsync<JdaPayOrderCreateRequest, JdaBaseResult<JdaPayOrderCreateResult>>(request, account, UnifiedOrderUrl);
        }

        /// <summary>
        /// 订单查询接口
        /// </summary>
        /// <param name="combineOrder"></param>
        /// <param name="payOrderExtends"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdaBaseResult<JdaPayOrderQueryResult>> OrderQuery(CombinePaymentOrder order, List<PayOrderExtend> orderExtends, JdaPayAccount account, List<ShopChannelPayAccountConfig> channelPayAccounts)
        {
            if (order.PaymentOrderList != null && order.PaymentOrderList.Count() > 1)
            {
                throw new McPayException(Enum.ResponseCode.ChannelNotSupportFund);
            }
            var paymentorder = order.PaymentOrderList[0];//这边如果出现异常，就出去
            var orderExtend = orderExtends[0];
            var channelAccount = channelPayAccounts[0];

            JdaPayOrderQueryRequest request = new JdaPayOrderQueryRequest()
            {
                agentNum = account.AgentNum,
                customerNum = channelAccount.CustomerNum,
                requestNum = order.Id,
                shopNum = channelAccount.ShopNum
            };
            return await JdaPayClient.PostAsync<JdaPayOrderQueryRequest, JdaBaseResult<JdaPayOrderQueryResult>>(request, account, OrderQueryUrl);
        }


        /// <summary>
        /// 退款订单查询
        /// </summary>
        /// <param name="combineOrder"></param>
        /// <param name="payOrderExtends"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdaBaseResult<JdaPayOrderQueryResult>> refundOrderQuery(CombinePaymentOrder combinePaymentOrder, RefundOrder refundOrder, RefundOrderExtend refundOrderExtend, JdaPayAccount account, ShopChannelPayAccountConfig channelPayAccount)
        {
            JdaPayOrderQueryRequest request = new JdaPayOrderQueryRequest()
            {
                agentNum = account.AgentNum,
                customerNum = channelPayAccount.CustomerNum,
                refundRequestNum = refundOrder.Id,
                requestNum = combinePaymentOrder.Id,
                shopNum = channelPayAccount.ShopNum,
            };
            return await JdaPayClient.PostAsync<JdaPayOrderQueryRequest, JdaBaseResult<JdaPayOrderQueryResult>>(request, account, OrderQueryUrl);
        }

        /// <summary>
        /// 退款接口
        /// </summary>
        /// <returns></returns>
        public static async Task<JdaBaseResult<JdaPayDoRefundResult>> DoRefund(CombinePaymentOrder combinePaymentOrder, RefundOrder order, RefundOrderExtend extend, JdaPayAccount account, ShopChannelPayAccountConfig channelPayAccount)
        {
            JdaPayDoRefundRequest request = new JdaPayDoRefundRequest()
            {
                agentNum = account.AgentNum,
                customerNum = channelPayAccount.CustomerNum,
                refundPartAmount = order.RefundAmount.ToString(),
                refundRequestNum = order.Id,
                requestNum = combinePaymentOrder.Id,
                shopNum = channelPayAccount.ShopNum,
            };
            return await JdaPayClient.PostAsync<JdaPayDoRefundRequest, JdaBaseResult<JdaPayDoRefundResult>>(request, account, DoRefundUrl);
        }
    }
}
