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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.PaymentProvider.PayProvider
{

    /// <summary>
    /// 全民付微信公众号支付
    /// </summary>
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.QmfWxPay)]
    public class QmfWxPayProvider : ProviderBase<QmfWxPayAccount>
    {
        readonly IPayParamsHistoryRepository _payParamsPayHistoryRep;

        public QmfWxPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(QmfWxPayProvider)), _services)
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
        protected override async Task<PayParams> GetPayParams(PaymentOrder order, QmfWxPayAccount account, string openid, string returnUrl, string flowId)
        {
            QmfWxPayResponse result = null;
            var tempBody = order.Body;//临时保存body
            //判断是否存在支付参数记录
            var payParams = await _payParamsPayHistoryRep.GetByUserIdOrderIdChannel(order.UserId, order.Id, (int)PayChannel.QmfWxPay);
            if (payParams != null && !string.IsNullOrEmpty(payParams.ResponseInfo))
            {
                result = Newtonsoft.Json.JsonConvert.DeserializeObject<QmfWxPayResponse>(payParams.ResponseInfo);
            }
            else
            {
                //统一下单，获取支付参数
                var response = await QmfWxPayUtil.QmfWxUnifiedOrder(order, account, openid);
                result = Newtonsoft.Json.JsonConvert.DeserializeObject<QmfWxPayResponse>(response.ResponseInfo);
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
                        Channel = (int)PayChannel.QmfWxPay,
                        UserId = order.UserId,
                    };
                    await _payParamsPayHistoryRep.InsertAsync(payHistory);
                }
                catch { }
            }

            //将支付账号版本号传出，以便后续创建订单查询任务时使用
            order.PayAccountVersion = account.Version;
            order.Body = tempBody;

            var paramer = result.JsPayRequest;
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
        /// 退款处理
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, QmfWxPayAccount account)
        {
            //取出支付单信息
            var paymentOrder = await _payOrderRepository.GetAsync(order.PayOrderId);
            var response = await QmfWxPayUtil.Refund(order, account, paymentOrder);
            var requestInfo = response.RequestInfo;
            var responseInfo = response.ResponseInfo;
            var result = Newtonsoft.Json.JsonConvert.DeserializeObject<QmfWxRefundResponse>(responseInfo);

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
        protected override async Task DoRefundQuery(RefundOrder order, QmfWxPayAccount account)
        {
            var response = await QmfWxPayUtil.RefundQuery(order, account);

            var requestInfo = response.RequestInfo;
            var responseInfo = response.ResponseInfo;

            var result = Newtonsoft.Json.JsonConvert.DeserializeObject<QmfWxRefundQueryResponse>(responseInfo);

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
        }
        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, QmfWxPayAccount account)
        {
            //调起接口，查询订单
            var response = await QmfWxPayUtil.OrderQuery(order, account);

            var requestInfo = response.RequestInfo;
            var responseInfo = response.ResponseInfo;

            var result = Newtonsoft.Json.JsonConvert.DeserializeObject<QmfWxQueryResponse>(responseInfo);
            //返回成功处理
            if (result.Status == "TRADE_SUCCESS")
            {
                var notify = result.ToPaymentNotify(order.Channel);
                return notify;
            }
            return null;
        }
        /// <summary>
        /// 获取异步通知报文
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        protected override  IPayNotify GetPayNotify(string notify, int channel)
        {
            return QmfPayDataBuilder.FromString<QmfWxPayNotify>(notify);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override  string Succuess(QmfWxPayAccount account)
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
        protected override bool ValidateRefundAccount(QmfWxPayAccount account, QmfWxPayAccount currentAccount, out ResponseCode code)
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

        /// <summary>
        /// 验签
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override bool ValidateSign(string notify, QmfWxPayAccount account)
        {
            return QmfWxPayUtil.ValidateSign(notify, account.PayKey);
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
            var result = notify as QmfWxPayNotify;
            code = "";
            msg = result.Status;
            return result.Status == "TRADE_SUCCESS";
        }
    }
}
