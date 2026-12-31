using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.SDK.PaPay.Models;
using Mc.PayCenter.SDK.PaPay.PayUtils;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.PaPay)]
    public class PaPayProvider : ProviderBase<PaPayAccount>
    {
        public PaPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(PaPayProvider)), _services)
        {
        }

        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, PaPayAccount account)
        {
            var result = await PaPayUtil.OrderQuery(order, account);
            //返回状态 0000 表示支付成功 
            if (result.RespCode == "0000" && result.OrderStatus == "00")
            {
                //将查询结果转为支付通知
                var notify = result.ToPaymentNotify(order.Channel);
                if (string.IsNullOrEmpty(notify.SellerId))
                    notify.SellerId = account.MerId;
                return notify;
            }
            return null;
        }

        protected override async Task<PayParams> GetPayParams(PaymentOrder order, PaPayAccount account, string openid, string returnUrl, string flowId)
        {
            var result = PaPayUtil.UnifiedOrder(order, account, openid, returnUrl);
            //_log.Info($"平安付支付页面：{result}");
            //这里将支付账号的版本号赋值给支付单，以便在外层创建支付查询任务时使用
            order.PayAccountVersion = account.Version;
            //_log.Info($"支付宝支付请求字符串:{result}");
            return new PayParams
            {
                PaPayParams = new PaParams
                {
                    SubmitHtml = result,
                },
            };
        }

        protected override async Task DoRefundQuery(RefundOrder order, PaPayAccount account)
        {
            var result = await PaPayUtil.RefundQuery(order, account);
            //退款成功 
            if (result.RespCode == "0000" && result.OrderStatus == "00")
            {
                //结果转为通知
                var notify = result.ToNotify();
                if (string.IsNullOrEmpty(notify.AppId))
                    notify.AppId = account.MerId;
                //完成退款单
                await _payProcess.RefundCompleted(order, notify);
                order.State = RefundState.Refunded;
            }
            //如果查询退款结果未成功，待下次查询
        }

        protected override IPayNotify GetPayNotify(string notify, int channel)
        {
            return PaPayDataBuilder.FromString<PaPayNotify>(notify);
        }

        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            var result = notify as PaPayNotify;
            code = result.ErrCode;
            msg = result.ErrMsg;
            return result.NotifyType == "00";
        }

        protected override bool ValidateSign(string notify, PaPayAccount account)
        {
            return PaPayUtil.ValidateSign(notify, account.PayKey);
        }

        protected override string Succuess(PaPayAccount account)
        {
            return PaPayUtil.CallbackSuccess(account);
        }

        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, PaPayAccount account)
        {
            var result = await PaPayUtil.Refund(order, account);
            var refundResult = new RefundCreateResult { State = ResultState.Watting };
            //00表示请求成功，待后续处理
            if (result.RespCode == "0000")
            {
                refundResult.TransactionId = result.OrderTraceNo;
                refundResult.State = ResultState.Success;
                return refundResult;
            }
            //如果返回码为0043 表示该订单正在进行支付中，不允许重复落单，不做处理，等待下一次执行
            if (result.RespCode == "0043")
            {
                return refundResult;
            }
            refundResult.ErrCode = result.RespCode;
            refundResult.ErrMsg = result.RespMsg;
            refundResult.State = ResultState.Failed;
            return refundResult;
        }

        protected override bool ValidateRefundAccount(PaPayAccount account, PaPayAccount currentAccount, out ResponseCode code)
        {
            code = ResponseCode.AccountChanged;
            return currentAccount?.Version == account.Version || currentAccount?.MerId == account.MerId;
        }
    }
}
