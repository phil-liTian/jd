using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.SDK.UmsPay;
using Mc.PayCenter.SDK.UmsPay.Contract;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.UmsMinPay)]
    public class UmsMinPayProvider : UmsPayProvider
    {
        readonly IPayParamsHistoryRepository _payParamsPayHistoryRep;

        public UmsMinPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _payParamsPayHistoryRep = ObjectFactory.GetInstance<IPayParamsHistoryRepository>(_services);
        }
        /// <summary>
        /// 获取支付方式
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        protected override async Task<PayParams> GetPayParams(PaymentOrder order, UmsWxPayAccount account, string openid, string returnUrl, string flowId)
        {

            UmsMinPayReponse result = null;
            var tempBody = order.Body;//临时保存body
            //判断是否存在支付参数记录
            var payParams = await _payParamsPayHistoryRep.GetByUserIdOrderIdChannel(order.UserId, order.Id, (int)PayChannel.UmsMinPay);
            if (payParams != null && !string.IsNullOrEmpty(payParams.ResponseInfo))
            {
                result = Newtonsoft.Json.JsonConvert.DeserializeObject<UmsMinPayReponse>(payParams.ResponseInfo);
            }
            else
            {
                var requestInfo = "";
                var responseInfo = "";
                //统一下单，获取支付参数
                var tupleResult = await UmsPayUtil.UmsMinUnifiedOrder(order, account, openid);
                result = tupleResult.Item1;
                requestInfo = tupleResult.Item2;
                responseInfo = tupleResult.Item3;

                //如果统一下单接口调用失败，直接将错误信息返回
                if (!"SUCCESS".Equals(result.ErrCode))
                {
                    _log.Info($"单号：{order.Id},统一下单，{responseInfo}");
                    throw new McPayException(ResponseCode.UnifiedOrderFaild, result.ErrMsg);
                }

                //添加支付参数记录
                try
                {
                    var payHistory = new PayParamsHistory()
                    {
                        MallId = order.MallId,
                        PayOrderId = order.Id,
                        OrderNo = order.OrderNo,
                        CreateTime = DateTime.Now,
                        RequestInfo = requestInfo,
                        ResponseInfo = responseInfo,
                        Channel = (int)PayChannel.UmsMinPay,
                        UserId = order.UserId,
                    };
                    await _payParamsPayHistoryRep.InsertAsync(payHistory);
                }
                catch { }

            }
            //将支付账号版本号传出，以便后续创建订单查询任务时使用
            order.PayAccountVersion = account.Version;
            order.Body = tempBody;

            var paramer = result.MiniPayRequest;
            if (paramer != null)
            {
                return new PayParams
                {
                    WxParams = new WxParams
                    {
                        AppId = paramer.AppId,
                        NoceStr = paramer.NoceStr,
                        PaySign = paramer.PaySign,
                        SignType = paramer.SignType,
                        TimeStamp = paramer.TimeStamp,
                        Package = paramer.Package,
                    },
                };
            }
            return null;
        }
    }
}
