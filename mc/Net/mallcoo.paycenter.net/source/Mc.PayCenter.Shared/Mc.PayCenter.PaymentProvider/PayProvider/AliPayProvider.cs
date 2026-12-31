using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.AliPay;
using Mc.PayCenter.SDK.AliPay.AliResult;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    /// <summary>
    /// 支付宝支付服务
    /// </summary>
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.AliWapPay, (int)PayChannel.AliAppPay)]
    public class AliPayProvider : ProviderBase<AliPayAccount>
    {


        public AliPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(AliPayProvider)), _services)
        {

        }
        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, AliPayAccount account)
        {
            //调用支付宝订单查询接口
            var result = await AliPayUtil.OrderQuery(order, account);
            //返回状态 TRADE_SUCCESS 表示支付成功 
            if (result.TradeStatus == "TRADE_SUCCESS" || result.TradeStatus == "TRADE_FINISHED")
            {
                //将查询结果转为支付通知
                var notify = result.ToPaymentNotify(order.Channel);
                notify.SellerId = account.SellerId;
                return notify;
            }
            //未成功的情况，不做处理，待下一次继续执行
            return null;
        }

        protected override async Task<PayParams> GetPayParams(PaymentOrder order, AliPayAccount account, string openid, string returnUrl, string flowId)
        {
            //调用支付宝SDK（自己处理的）生成支付链接
            var result = AliPayUtil.UnifiedOrder(order, account, order.Channel == (int)PayChannel.AliAppPay, returnUrl);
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

        protected override async Task DoRefundQuery(RefundOrder order, AliPayAccount account)
        {
            //调用支付宝接口查询退款
            var result = await AliPayUtil.RefundQuery(order, account);
            //退款成功 
            if (result.Code == "10000")
            {
                //结果转为通知
                var notify = result.ToNotify();
                if (string.IsNullOrEmpty(notify.AppId))
                    notify.AppId = account.AppId;
                //完成退款单
                await _payProcess.RefundCompleted(order, notify);
                order.State = RefundState.Refunded;
            }
            //如果查询退款结果未成功，待下次查询
        }

        protected override IPayNotify GetPayNotify(string notify,int channel)
        {
            return AliPayDataBuilder.FromString<AliNotify>(notify);
        }

        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            var result = notify as AliNotify;
            code = result.TradeStatus;
            msg = result.TradeStatus;
            return result.TradeStatus == "TRADE_SUCCESS" || result.TradeStatus == "TRADE_FINISHED";
        }

        protected override bool ValidateSign(string notify, AliPayAccount account)
        {
            return AliPayUtil.ValidateSign(notify, account.PublicKey);
        }

        protected override string Succuess(AliPayAccount account)
        {
            return "success";
        }



        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, AliPayAccount account)
        {
            //调起支付宝退款接口
            var result = await AliPayUtil.Refund(order, account);
            var refundResult = new RefundCreateResult { State = ResultState.Watting };
            //10000表示成功，待后续处理,
            if (result.Code == "10000" || result.SubCode.Contains("ACQ.DISCORDANT_REPEAT_REQUEST"))
            {
                refundResult.State = ResultState.Success;
                refundResult.TransactionId = result.TradeNo;
                return refundResult;
            }
            //ACQ.SYSTEM_ERROR 表示系统错误，如果系统错误，不做操作，等待下一次退款请求
            if (!result.SubCode.Contains("ACQ.SYSTEM_ERROR"))
            {
                refundResult.State = ResultState.Failed;
                refundResult.ErrMsg = result.SubMsg;
                refundResult.ErrCode = result.SubCode;
                return refundResult;
            }
            return refundResult;
        }

        protected override bool ValidateRefundAccount(AliPayAccount account, AliPayAccount currentAccount, out ResponseCode code)
        {
            code = ResponseCode.Error;
            //如果账号有变更，且商户号不一致，则这笔退款单无法处理，直接作失败处理
            if (currentAccount?.Version != account.Version && currentAccount?.AppId != account.AppId)
            {
                code = ResponseCode.AccountChanged;
                return false;
            }
            return true;
        }
    }
}
