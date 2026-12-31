using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.SDK.AliPay;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.AliJsPay)]
    public class AliJsPayProvider : AliPayProvider
    {

        public AliJsPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services )
        {
            
        }

        protected override async Task<PayParams> GetPayParams(PaymentOrder order, AliPayAccount account, string openid, string returnUrl, string flowId)
        {
            var orderExtend = await _OrderExtendRepository.GetAsync(order.Id, MongoDB.Driver.ReadPreference.PrimaryPreferred);
            var parkingId = orderExtend?.ParkingExtend?.ParkingId ?? "";
            var carNumber = orderExtend?.ParkingExtend?.CarNumber ?? "";
            //调用支付宝SDK（自己处理的）生成支付链接
            var result = await AliPayUtil.JsUnifiedOrder(order, account, openid, parkingId, carNumber);
            if (result.Code != "10000")
                throw new McPayException(ResponseCode.UnifiedOrderFaild, result.SubMsg);
            //这里将支付账号的版本号赋值给支付单，以便在外层创建支付查询任务时使用
            order.PayAccountVersion = account.Version;
            //_log.Info($"支付宝支付请求字符串:{result}");
            return new PayParams
            {
                AliParams = new AliParams
                {
                    Sn = result.TradeNo,
                },
            };
        }
    }
}
