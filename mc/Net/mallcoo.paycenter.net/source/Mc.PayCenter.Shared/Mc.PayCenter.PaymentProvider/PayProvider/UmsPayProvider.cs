using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.SDK.UmsPay;
using Mc.PayCenter.SDK.UmsPay.Contract;
using Mc.PayCenter.SDK.UnionPay.PayUtils;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    /// <summary>
    /// 
    /// </summary>
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.UmsWxPay, (int)PayChannel.UmsAliPay)]
    public class UmsPayProvider : ProviderBase<UmsWxPayAccount>
    {
        static readonly UnionPayDataBuilder Builder = new UnionPayDataBuilder();
        public UmsPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(UmsPayProvider)), _services)
        {
        }

        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, UmsWxPayAccount account)
        {
            //调起微信支付接口，查询订单
            var result = await UmsPayUtil.OrderQuery(order, account);
            //返回成功处理
            if (result.Status == "TRADE_SUCCESS")
            {
                var notify = result.ToPaymentNotify(order.Channel);
                return notify;
            }
            return null;
        }

        protected override async Task<PayParams> GetPayParams(PaymentOrder order, UmsWxPayAccount account, string openid, string returnUrl, string flowId)
        {
            //调用支付宝SDK（自己处理的）生成支付链接
            var result = await UmsPayUtil.UnifiedOrder(order, account, returnUrl);
            //这里将支付账号的版本号赋值给支付单，以便在外层创建支付查询任务时使用
            order.PayAccountVersion = account.Version;
            //_log.Info($"支付宝支付请求字符串:{result}");
            return new PayParams
            {
                AliParams = new AliParams
                {
                    Sn = result,
                },
            };
        }

        protected override async Task DoRefundQuery(RefundOrder order, UmsWxPayAccount account)
        {
            var result = await UmsPayUtil.RefundQuery(order, account);
            //退款成功 
            if (result.RefundStatus == "SUCCESS")
            {
                //结果转为通知
                var notify = result.ToNotify();
                if (string.IsNullOrEmpty(notify.AppId))
                    notify.AppId = account.MerId;
                //完成退款单
                await _payProcess.RefundCompleted(order, notify);
                order.State = RefundState.Refunded;
            }
            //退款失败处理
            else if (result.RefundStatus == "FAIL")
            {
                await _payProcess.RefundFailed(order, result.ErrCode, result.ErrMsg);
            }
            //如果查询退款结果未成功，待下次查询
        }

        protected override IPayNotify GetPayNotify(string notify, int channel)
        {
            return Builder.FromString<UmsPayNotify>(notify);
        }

        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            var result = notify as UmsPayNotify;
            code = "";
            msg = result.Status;
            return result.Status == "TRADE_SUCCESS";
        }

        protected override bool ValidateSign(string notify, UmsWxPayAccount account)
        {
            return UmsPayUtil.ValidateSign(notify, account.PayKey);
        }

        protected override string Succuess(UmsWxPayAccount account)
        {
            return "SUCCESS";
        }

        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, UmsWxPayAccount account)
        {
            var result = await UmsPayUtil.Refund(order, account);
            var refundResult = new RefundCreateResult();
            //00表示请求成功，待后续处理
            if (result.RefundStatus == "SUCCESS" || result.RefundStatus == "UNKNOWN" || result.RefundStatus == "PROCESSING")
            {
                refundResult.TransactionId = result.SeqId;
                refundResult.State = ResultState.Success;
                return refundResult;
            }
            refundResult.ErrCode = result.ErrCode;
            refundResult.ErrMsg = result.ErrMsg;
            refundResult.State = ResultState.Failed;
            return refundResult;
        }

        protected override bool ValidateRefundAccount(UmsWxPayAccount account, UmsWxPayAccount currentAccount, out ResponseCode code)
        {
            code = ResponseCode.Error;
            //如果账号有变更，且商户号不一致，则这笔退款单无法处理，直接作失败处理
            if (currentAccount?.Version != account.Version && currentAccount?.MerId != account.MerId)
            {
                code = ResponseCode.AccountChanged;
                return false;
            }
            return true;
        }
    }
}
