using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.PaymentProvider.Providers;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.PayProvider
{
    /// <summary>
    ///银联商务全民付小程序支付
    /// </summary>
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.QmfMinPay)]
    public class QmfPayProvider : ProviderBase<QmfPayAccount>
    {

        readonly IPayParamsHistoryRepository _payParamsPayHistoryRep;

        public QmfPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(QmfPayProvider)), _services)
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
        protected override async Task<PayParams> GetPayParams(PaymentOrder order, QmfPayAccount account, string openid, string returnUrl, string flowId)
        {

            QmfPayResponse result = null;
            var tempBody = order.Body;//临时保存body
            //判断是否存在支付参数记录
            var payParams = await _payParamsPayHistoryRep.GetByUserIdOrderIdChannel(order.UserId, order.Id, (int)PayChannel.QmfMinPay);
            if (payParams != null && !string.IsNullOrEmpty(payParams.ResponseInfo))
            {
                result = Newtonsoft.Json.JsonConvert.DeserializeObject<QmfPayResponse>(payParams.ResponseInfo);
            }
            else
            {
                //统一下单，获取支付参数
                var response = await QmfPayUtil.QmfMinUnifiedOrder(order, account, openid);
                result = Newtonsoft.Json.JsonConvert.DeserializeObject<QmfPayResponse>(response.ResponseInfo);
                var requestInfo = response.RequestInfo;
                var responseInfo = response.ResponseInfo;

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
                        Channel = (int)PayChannel.QmfMinPay,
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

        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, QmfPayAccount account)
        {
            //调起接口，查询订单
            var response = await QmfPayUtil.OrderQuery(order, account);

            var requestInfo = response.RequestInfo;
            var responseInfo = response.ResponseInfo;

            var result = Newtonsoft.Json.JsonConvert.DeserializeObject<QmfQueryResponse>(responseInfo);
            //返回成功处理
            if (result.Status == "TRADE_SUCCESS")
            {
                var notify = result.ToPaymentNotify(order.Channel);
                return notify;
            }
            return null;
        }


        /// <summary>
        /// 退款处理
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, QmfPayAccount account)
        {

            //取出支付单信息
            var paymentOrder = await _payOrderRepository.GetAsync(order.PayOrderId);
            var response = await QmfPayUtil.Refund(order, account, paymentOrder);
            var requestInfo = response.RequestInfo;
            var responseInfo = response.ResponseInfo;
            var result = Newtonsoft.Json.JsonConvert.DeserializeObject<QmfRefundResponse>(responseInfo);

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

        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task DoRefundQuery(RefundOrder order, QmfPayAccount account)
        {
            var response = await QmfPayUtil.RefundQuery(order, account);


            var requestInfo = response.RequestInfo;
            var responseInfo = response.ResponseInfo;

            var result = Newtonsoft.Json.JsonConvert.DeserializeObject<QmfRefundQueryResponse>(responseInfo);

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
        /// <summary>
        /// 获取异步通知报文
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        protected override IPayNotify GetPayNotify(string notify, int channel)
        {
            return QmfPayDataBuilder.FromString<QmfPayNotify>(notify);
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
            var result = notify as QmfPayNotify;
            code = "";
            msg = result.Status;
            return result.Status == "TRADE_SUCCESS";
        }
        /// <summary>
        /// 验签
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override bool ValidateSign(string notify, QmfPayAccount account)
        {
            return QmfPayUtil.ValidateSign(notify, account.PayKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override string Succuess(QmfPayAccount account)
        {
            return "SUCCESS";
        }
     
        /// <summary>
        /// 验证退款账号
        /// </summary>
        /// <param name="account"></param>
        /// <param name="currentAccount"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        protected override bool ValidateRefundAccount(QmfPayAccount account, QmfPayAccount currentAccount, out ResponseCode code)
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
