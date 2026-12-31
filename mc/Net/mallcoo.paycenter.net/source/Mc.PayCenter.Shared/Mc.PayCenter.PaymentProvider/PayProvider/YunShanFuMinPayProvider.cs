using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.SDK.YunShanFuPay;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    /// <summary>
    /// 云闪付小程序支付
    /// </summary>
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.YunShanFuMinPay)]
    public class YunShanFuMinPayProvider : ProviderBase<YunShanFuPayAccount>
    {

        readonly IPayParamsHistoryRepository _payParamsPayHistoryRep;
        public YunShanFuMinPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(YunShanFuMinPayProvider)),_services)
        {
            _payParamsPayHistoryRep = ObjectFactory.GetInstance<IPayParamsHistoryRepository>(_services);
        }

        /// <summary>
        /// 获取支付参数
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        protected override async Task<PayParams> GetPayParams(PaymentOrder order, YunShanFuPayAccount account, string openid, string returnUrl, string flowId)
        {
            YunShanFuUnifiedResult result = null;
            var tempBody = order.Body;//临时保存body
            //判断是否存在支付参数记录
            var payParams = await _payParamsPayHistoryRep.GetByUserIdOrderIdChannel(order.UserId, order.Id, (int)PayChannel.UmsMinPay);
            if (payParams != null && !string.IsNullOrEmpty(payParams.ResponseInfo))
            {
                result = Newtonsoft.Json.JsonConvert.DeserializeObject<YunShanFuUnifiedResult>(payParams.ResponseInfo);
            }
            else
            {
                var requestInfo = "";
                var responseInfo = "";
                //统一下单，获取支付参数
                var tupleResult = await YunShanFuPayUtil.UnifiedOrder(order, account, openid);

                result = YunShanFuDataBuilder.FromString<YunShanFuUnifiedResult>(tupleResult.Item2);
                requestInfo = tupleResult.Item1;
                responseInfo = tupleResult.Item2;

                //如果统一下单接口调用失败，直接将错误信息返回
                if (!"00".Equals(result.respCode))
                {
                    _log.Info($"单号：{order.Id},统一下单，{responseInfo}");
                    throw new McPayException(ResponseCode.UnifiedOrderFaild, result.respMsg);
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
                        Channel = (int)PayChannel.YunShanFuMinPay,
                        UserId = order.UserId,
                    };
                    await _payParamsPayHistoryRep.InsertAsync(payHistory);
                }
                catch { }

            }
            //将支付账号版本号传出，以便后续创建订单查询任务时使用
            order.PayAccountVersion = account.Version;
            order.Body = tempBody;

            if (!string.IsNullOrEmpty(result.tn))
            {
                return new PayParams
                {
                    YunShanFuParams = new YunShanFuParams
                    {
                        Tn = result.tn
                    },
                };
            }
            return null;
        }
        /// <summary>
        /// 退款接口
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, YunShanFuPayAccount account)
        {
            var refundResult = new RefundCreateResult { State = ResultState.Watting };
            //取出支付单信息
            var paymentOrder = await _payOrderRepository.GetAsync(order.PayOrderId);

            var response = await YunShanFuPayUtil.DoRefund(order, paymentOrder, account);
            var responseResult = YunShanFuDataBuilder.FromString<YunShanFuMinRefundResult>(response);

            //00表示请求成功，待后续处理
            if (responseResult.respCode == "00")
            {
                refundResult.TransactionId = responseResult.queryId;
                refundResult.State = ResultState.Success;
                return refundResult;
            }
            refundResult.ErrCode = responseResult.respCode;
            refundResult.ErrMsg = responseResult.respMsg;
            refundResult.State = ResultState.Failed;
            return refundResult;
        }
        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task DoRefundQuery(RefundOrder order, YunShanFuPayAccount account)
        {
            var response = await YunShanFuPayUtil.RefundQuery(order, account);

            var responseResult = YunShanFuDataBuilder.FromString<YunShanFuMinRefundQueryResult>(response);
            //退款成功 
            if (responseResult.respCode == "00")
            {
                if (responseResult.origRespCode == "00")
                {
                    //结果转为通知
                    var notify = responseResult.ToNotify();
                    if (string.IsNullOrEmpty(notify.AppId))
                        notify.AppId = account.MerId;
                    //完成退款单
                    await _payProcess.RefundCompleted(order, notify);
                    order.State = RefundState.Refunded;
                    return;
                }
                //需再次发起交易状态查询交易
                else if (responseResult.origRespCode == "03" || responseResult.origRespCode == "04" || responseResult.origRespCode == "05")
                {
                    return;
                }
            }
            //如果查询退款结果未成功，待下次查询
            else if (responseResult.respCode == "03" || responseResult.respCode == "04" || responseResult.respCode == "05")
            {
                return;
            }
            await _payProcess.RefundFailed(order, responseResult.origRespCode, responseResult.origRespMsg);
        }
        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, YunShanFuPayAccount account)
        {
            //调起接口，查询订单
            var response = await YunShanFuPayUtil.OrderQuery(order, account);

            var result = YunShanFuDataBuilder.FromString<YunShanFuMinQueryResult>(response);
            //返回成功处理
            if (result.respCode == "00" && result.origRespCode == "00")
            {
                var notify = result.ToPaymentNotify(order.Channel);
                return notify;
            }
            return null;
        }
        /// <summary>
        /// 获取通知报文
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        protected override IPayNotify GetPayNotify(string notify, int channel)
        {
            return YunShanFuDataBuilder.FromString<YunShanFuPayNotify>(notify);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override string Succuess(YunShanFuPayAccount account)
        {
            return "success";
        }
        /// <summary>
        /// 验证退款账号
        /// </summary>
        /// <param name="account"></param>
        /// <param name="currentAccount"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        protected override bool ValidateRefundAccount(YunShanFuPayAccount account, YunShanFuPayAccount currentAccount, out ResponseCode code)
        {
            code = ResponseCode.AccountChanged;
            return currentAccount?.Version == account.Version || currentAccount?.MerId == account.MerId;
        }
        /// <summary>
        /// 验签
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override bool ValidateSign(string notify, YunShanFuPayAccount account)
        {
            return YunShanFuPayUtil.ValidateSign(notify, Convert.ToBase64String(account.PubCert));
        }
        /// <summary>
        /// 验证交易状态
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            var result = notify as YunShanFuPayNotify;
            code = result.respCode;
            msg = result.respMsg;
            return result.respCode == "00";
        }
    }
}
