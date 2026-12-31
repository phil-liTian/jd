using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.AliPay;
using Mc.PayCenter.SDK.AliPay.AliResult;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    /// <summary>
    /// 旧版支付宝支付接口
    /// 只有获取支付参数，以及支付回调时和新版不一致
    /// 其它例如果订单查询、创建退款、退款查询等，一致使用新版接口
    /// </summary>
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.AliAppPayV1, (int)PayChannel.AliWapPayV1)]
    public class AliPayV1Provider : AliPayProvider
    {
        // readonly Log _log;
        public AliPayV1Provider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            //_log = new Log(nameof(AliPayV1Provider));
        }

        /// <summary>
        /// 预下单接口
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        protected override async Task<PayParams> GetPayParams(PaymentOrder order, AliPayAccount account, string openid, string returnUrl, string flowId)
        {
            //调起旧版支付宝SDK，生成支付链接
            var result = AliPayUtil.UnifiedOrderV1(order, account, order.Channel == (int)PayChannel.AliAppPayV1, returnUrl);
            //_log.Info($"支付宝支付请求字符串:{result}");
            //这里将支付账号版本号传出，以便后续添加支付单查询任务时使用
            order.PayAccountVersion = account.Version;
            return new PayParams
            {
                AliParams = new AliParams
                {
                    Sn = result,
                },
            };
        }

        /// <summary>
        /// 解析notify
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        protected override IPayNotify GetPayNotify(string notify,int channel)
        {
            return AliPayDataBuilder.FromString<AliNotifyV1>(notify);
        }

        /// <summary>
        /// 验证订单状态
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            var result = notify as AliNotifyV1;
            code = result.TradeStatus;
            msg = result.TradeStatus;
            return result.TradeStatus == "TRADE_SUCCESS" || result.TradeStatus == "TRADE_FINISHED";
        }
    }
}
