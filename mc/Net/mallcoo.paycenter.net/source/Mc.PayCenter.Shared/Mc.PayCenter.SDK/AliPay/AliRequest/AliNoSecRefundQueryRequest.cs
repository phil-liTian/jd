using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.McNotify;

namespace Mc.PayCenter.SDK.AliPay.AliRequest
{
    public class AliNoSecRefundQueryRequest: AliNoSecPayData<AliNoSecQueryContent>
    {
        public AliNoSecRefundQueryRequest()
        {
            Method = "alipay.eco.mycar.trade.order.query";
        }
        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            var payOrder = order as RefundOrder;
            if (payOrder == null)
                throw new AliPayException($"应传入{nameof(RefundOrder)}的实例");
            base.Init(order, account);
            BizContent = new AliNoSecQueryContent
            {
                OutBizTradeNo = payOrder.PayOrderId,
            };
        }


    }
}
