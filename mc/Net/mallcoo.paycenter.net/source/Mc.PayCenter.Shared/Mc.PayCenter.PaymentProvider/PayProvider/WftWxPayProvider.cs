using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.SDK.WftPay.WeiXin;
using Mc.PayCenter.SDK.WftPay.WeiXin.Response;
using Mc.PayCenter.Util;
using Newtonsoft.Json;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.WftWx)]
    public class WftWxPayProvider : ProviderBase<WftWxAccount>
    {
        public WftWxPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(WftWxPayProvider)), _services)
        {
        }

        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, WftWxAccount account)
        {
            //调起微信支付接口，查询订单
            var result = await WftWxPayUtil.OrderQuery(order, account);
            //返回成功处理
            if (result?.TradeState?.ToLower() == "success")
            {
                var notify = result.ToNotify();
                return notify;
            }
            return null;
        }

        protected override async Task<PayParams> GetPayParams(PaymentOrder order, WftWxAccount account, string openid, string returnUrl, string flowId)
        {
            var result = await WftWxPayUtil.UnifiedOrder(order, account, openid);
            //如果统一下单接口调用失败，直接将错误信息返回
            if (!"0".Equals(result?.ResultCode))
            {
                _log.Info($"单号：{order.Id},统一下单，{Newtonsoft.Json.JsonConvert.SerializeObject(result)}");
                throw new McPayException(ResponseCode.UnifiedOrderFaild, result?.ErrMsg ?? result?.Message);
            }

            var param = JsonConvert.DeserializeObject<WxParams>(result.PayInfo);
            return new PayParams
            {
                WxParams = param
            };
        }

        protected override async Task DoRefundQuery(RefundOrder order, WftWxAccount account)
        {
            //调用微信接口查询退款状态
            var result = await WftWxPayUtil.RefundQuery(order, account);
            if (!"0".Equals(result.Status))
                return;
            //如果返回状态处理中，则不做处理
            if (result.RefundStatus == "PROCESSING")
                return;
            //如果返回状态为成功，则将退款单状态改为已退并返回给应用端
            if (result.RefundStatus == "SUCCESS")
            {
                await _payProcess.RefundCompleted(order, result.ToNotify());
                return;
            }
            //其它状态都作退款失败处理
            await _payProcess.RefundFailed(order, result.ErroCode, result.ErrMsg);
        }

        protected override IPayNotify GetPayNotify(string notify, int channel)
        {
            return XmlExtension.FromXml<WftWxNotify>(notify);
        }

        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            var result = notify as WftWxNotify;
            code = result.ErroCode;
            msg = result.ErrMsg;
            return result.Status == "0" && result.ResultCode == "0" && result.PayResult == "0";
        }

        protected override bool ValidateSign(string notify, WftWxAccount account)
        {
            return WftWxPayUtil.ValidateSign(notify, account.PayKey);
        }

        protected override string Succuess(WftWxAccount account)
        {
            return "success";
        }

        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, WftWxAccount account)
        {
            //取订单支付日期
            var payOrder = await _payOrderRepository.GetAsync(order.PayOrderId);
            if (payOrder == null)
            {
                _log.Error("退款时未找到支付单,退款单号:{0},支付单号:{1}", order.Id, order.PayOrderId);
                return null;
            }
            //调起微信退款接口
            var result = await WftWxPayUtil.Refund(order, account);
            var refundResult = new RefundCreateResult { State = ResultState.Watting };
            //通信失败，等待下次执行
            if (result == null || result.Status != "0")
                return refundResult;
            //退款创建成功 
            if (result.ResultCode == "0")
            {
                refundResult.State = ResultState.Success;
                refundResult.TransactionId = result.RefundId;
                return refundResult;
            }
            refundResult.State = ResultState.Failed;
            refundResult.ErrCode = result.ErroCode;
            refundResult.ErrMsg = result.ErrMsg;
            return refundResult;
        }

        protected override bool ValidateRefundAccount(WftWxAccount account, WftWxAccount currentAccount, out ResponseCode code)
        {
            code = ResponseCode.Error;
            //如果账号有变更，且商户号不一致，则这笔退款单无法处理，直接作失败处理
            if (currentAccount?.Version != account.Version && currentAccount?.MchId != account.MchId)
            {
                code = ResponseCode.AccountChanged;
                return false;
            }
            return true;
        }
    }
}
