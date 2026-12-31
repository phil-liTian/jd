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
using Mc.PayCenter.Util;
using System.Text.RegularExpressions;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    /// <summary>
    /// 江苏银行一码付
    /// </summary>
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.JsbWxPay)]
    public class JsbPayProvider : ProviderBase<JsbPayAccount>
    {
        readonly IPayParamsHistoryRepository _payParamsPayHistoryRep;

        public JsbPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(JsbPayProvider)), _services)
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
        protected override async Task<PayParams> GetPayParams(PaymentOrder order, JsbPayAccount account, string openid, string returnUrl, string flowId)
        {
            JsbPayResponse result = null;
            var tempBody = order.Body;//临时保存body
            //判断是否存在支付参数记录
            var payParams = await _payParamsPayHistoryRep.GetByUserIdOrderIdChannel(order.UserId, order.Id, (int)PayChannel.JsbWxPay);
            if (payParams != null && !string.IsNullOrEmpty(payParams.ResponseInfo))
            {
                result = JsbPayDataBuilder.FromString<JsbPayResponse>(payParams.ResponseInfo);
            }
            else
            {
                //统一下单，获取支付参数
                var response = await JsbPayUtil.UnifiedOrder(order, account);
                result = JsbPayDataBuilder.FromString<JsbPayResponse>(response.ResponseInfo);
                var requestInfo = response.RequestInfo;
                var responseInfo = response.ResponseInfo;

                //如果统一下单接口调用失败，直接将错误信息返回
                if (!"000000".Equals(result.respCode) || !"1".Equals(result.orderStatus))
                {
                    _log.Info($"单号：{order.Id},统一下单，{responseInfo}");
                    throw new McPayException(ResponseCode.UnifiedOrderFaild, result?.errCode??result.respMsg);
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
                        Channel = (int)PayChannel.JsbWxPay,
                        UserId = order.UserId,
                    };
                    await _payParamsPayHistoryRep.InsertAsync(payHistory);
                }
                catch { }
            }

            //将支付账号版本号传出，以便后续创建订单查询任务时使用
            order.PayAccountVersion = account.Version;
            order.Body = tempBody;

            return new PayParams
            {
                JsbPayParams = new JsbPayParams
                {
                    SubmitHtml=JsbPayDataBuilder.BuildSubmitForm(result.payUrl)
        },
            };
        }
        /// <summary>
        /// 退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, JsbPayAccount account)
        {
            //取出支付单信息
            var paymentOrder = await _payOrderRepository.GetAsync(order.PayOrderId);
            var response = await JsbPayUtil.DoRefund(order, account, paymentOrder);
            var responseInfo = response.ResponseInfo;

            var result = JsbPayDataBuilder.FromString<JsbRefundResponse>(responseInfo);

            var refundResult = new RefundCreateResult();
            //00表示请求成功，待后续处理
            if (result.respCode == "000000" &&(result.orderStatus == "1" || result.orderStatus == "3"))
            {
                refundResult.TransactionId = result.refundNo;
                refundResult.State = ResultState.Success;
                return refundResult;
            }
            refundResult.ErrCode = result.respCode;
            refundResult.ErrMsg = result.respMsg;
            refundResult.State = ResultState.Failed;
            return refundResult;
        }
        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task DoRefundQuery(RefundOrder order, JsbPayAccount account)
        {
            //调起接口，查询订单
            var response = await JsbPayUtil.RefundQuery(order, account);
            var responseInfo = response.ResponseInfo;

            var result = JsbPayDataBuilder.FromString<JsbRefundQueryResponse>(responseInfo);
            //返回成功处理
            if (result.respCode == "000000")
            {
                if (result.orderStatus == "1")
                {
                    //结果转为通知
                    var notify = result.ToNotify();
                    if (string.IsNullOrEmpty(notify.AppId))
                        notify.AppId = account.MerUuId;
                    //完成退款单
                    await _payProcess.RefundCompleted(order, notify);
                    order.State = RefundState.Refunded;
                }
                else if (result.orderStatus == "3")
                {
                    await _payProcess.RefundFailed(order, result.errCode, result.errMsg);
                }
                //如果查询退款结果未成功，待下次查询
            }
        }
        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, JsbPayAccount account)
        {
            //调起接口，查询订单
            var response = await JsbPayUtil.OrderQuery(order, account);
            var responseInfo = response.ResponseInfo;
           
            var result = JsbPayDataBuilder.FromString<JsbPayQueryResponse>(responseInfo);
            //返回成功处理
            if ( result.respCode== "000000" && result.orderStatus == "1")
            {
                var notify = result.ToPaymentNotify(order.Channel);
                return notify;
            }
            return null;
        }
        /// <summary>
        /// 获取支付结果通知
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        protected override IPayNotify GetPayNotify(string notify, int channel)
        {
            var notifyData = Regex.Split(notify, "##", RegexOptions.IgnoreCase);
            var orderId = notifyData[0];
            var accountVersion = notifyData[1];
            var notifyMessage = System.Web.HttpUtility.UrlDecode(notifyData[2]);       
            var result = JsbPayDataBuilder.FromString<JsbPayNotify>(notifyMessage);
            result.AccountVersion = Convert.ToInt32(accountVersion);
            return result;
        }

        protected override string Succuess(JsbPayAccount account)
        {
            return "success";
        }

        protected override bool ValidateRefundAccount(JsbPayAccount account, JsbPayAccount currentAccount, out ResponseCode code)
        {
            code = ResponseCode.Error;
            //如果账号有变更，且商户号不一致，则这笔退款单无法处理，直接作失败处理
            if (currentAccount?.Version != account.Version && currentAccount?.MerUuId != account.MerUuId)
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
        protected override bool ValidateSign(string notify, JsbPayAccount account)
        {
            var notifyData = Regex.Split(notify, "##", RegexOptions.IgnoreCase);
            var notifyMessage = System.Web.HttpUtility.UrlDecode(notifyData[2]);
            return JsbPayUtil.ValidateSign(notifyMessage, account);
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
            var result = notify as JsbPayNotify;
            code = "";
            msg = result.orderStatus;
            return result.orderStatus == "1";
        }
    }
}
