using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.SharingProfitProvider
{

    /// <summary>
    /// 聚合支付宝支付
    /// </summary>
    [DependencyIoc(typeof(ISharingProfitProvider), (int)PayChannel.JdaAliPay)]
    public class JdaAliPayShareProvider : BaseSharingProfitProvider<JdaPayAccount>
    {

        public JdaAliPayShareProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {

        }

        /// <summary>
        /// 创建分账单
        /// </summary>
        /// <param name="orderExtends"></param>
        /// <param name="combineOrder"></param>
        /// <returns></returns>
        public override async Task<CommonRspResult> CreateSharingProfitOrderInfo(List<PayOrderExtend> orderExtends, CombinePaymentOrder combineOrder)
        {
            CommonRspResult result = new CommonRspResult()
            {
                IsSuccess = true,
                Message = "成功"
            };
            return result;
        }

        public override Task<ChannelCommonRspResult> ActiveShareReceiver(ShopAccount shopAccount, SharingReceiverPayAccount receiverPayAccount, JdaPayAccount account)
        {
            throw new System.NotImplementedException();
        }

        public override Task<ChannelCommonRspResult> AddSharePayAccount(AddShopPayAccountRequest request, JdaPayAccount account)
        {
            throw new System.NotImplementedException();
        }

        public override Task<CommonRspResult> CreateSharingProfitReturnOrderInfo(RefundOrder refundOrder, RefundOrderExtend refundOrderExtend, PaymentOrder payOrder, List<SharingProfitOrder> shareOrders, List<SharingProfitReturnOrder> sharingReturnedOrders = null)
        {
            throw new System.NotImplementedException();
        }

        public override Task<ChannelCommonRspResult> DeleteShareReceiver(ShopAccount shopAccount, SharingReceiverPayAccount receiverPayAccount, JdaPayAccount account)
        {
            throw new System.NotImplementedException();
        }

        public override Task<SharingReturnResult> DoOrderSharingRefund(SharingProfitReturnOrder returnOrder, JdaPayAccount account)
        {
            throw new System.NotImplementedException();
        }

        public override Task<FinishSharingResult> FinishOrderSharing(FinishSharingOrderTask sharingOrder, PayOrderExtend orderExtend, JdaPayAccount account)
        {
            throw new System.NotImplementedException();
        }

        public override Task<SharingOrderStatus> FinishOrderSharingQuery(FinishSharingOrderStatusQueryTask orderQueryTask, JdaPayAccount account)
        {
            throw new System.NotImplementedException();
        }

        public override Task<SharingQueryResult> OrderSharingQuery(SharingProfitOrder shareOrder, JdaPayAccount account)
        {
            throw new System.NotImplementedException();
        }

        public override Task<SharingReturnResult> OrderSharingReturnQuery(SharingProfitReturnOrder order, JdaPayAccount account)
        {
            throw new System.NotImplementedException();
        }

        public override Task<bool> ReturnOrderProcessShareData(SharingProfitReturnOrder shareReturnOrder)
        {
            throw new System.NotImplementedException();
        }

        public override Task<SharingResult> OrderSharingExcute(ShopAccount shopAccount, SharingProfitOrder shareOrder, JdaPayAccount account, string shareFlowId = "")
        {
            throw new System.NotImplementedException();
        }
    }
}
