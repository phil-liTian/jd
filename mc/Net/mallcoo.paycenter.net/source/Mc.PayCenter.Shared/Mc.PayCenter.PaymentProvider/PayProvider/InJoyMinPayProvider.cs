using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.InJoyPay;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System.Text.RegularExpressions;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    /// <summary>
    /// 卓悦汇支付服务
    /// </summary>
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.InJoyWxMinPay)]
    public class InJoyMinPayProvider : ProviderBase<InJoyPayAccount>
    {
        readonly IPayParamsHistoryRepository _payParamsPayHistoryRep;

        public InJoyMinPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(InJoyMinPayProvider)), _services)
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
        protected override async Task<PayParams> GetPayParams(PaymentOrder order, InJoyPayAccount account, string openid, string returnUrl, string flowId)
        {
            InJoyMinPayUnifiedResponse result = null;
            var tempBody = order.Body;//临时保存body

            //统一下单，获取支付参数
            var tupleResult = await InJoyMinPayUtil.WxMinUnifiedOrder(order, account, openid);

            result = tupleResult.Item1;
            var requestInfo = tupleResult.Item2;
            var responseInfo = Newtonsoft.Json.JsonConvert.SerializeObject(result);
            //如果统一下单接口调用失败，直接将错误信息返回
            if (!"0000".Equals(result.respCode))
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
                    Channel = (int)PayChannel.InJoyWxMinPay,
                    UserId = order.UserId,
                };
                await _payParamsPayHistoryRep.InsertAsync(payHistory);
            }
            catch { }

            //将支付账号版本号传出，以便后续创建订单查询任务时使用
            order.PayAccountVersion = account.Version;
            order.Body = tempBody;


            if (!string.IsNullOrEmpty(result.payInfo))
            {
                var paramer = JsonConvert.DeserializeObject<InJoyMiniPayRequest>(result.payInfo);
                return new PayParams
                {
                    WxParams = new WxParams
                    {
                        AppId = paramer.appId,
                        NoceStr = paramer.nonceStr,
                        PaySign = paramer.paySign,
                        SignType = paramer.signType,
                        TimeStamp = paramer.timeStamp,
                        Package = paramer.package,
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
        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, InJoyPayAccount account)
        {
            var response = await InJoyMinPayUtil.OrderQuery(order, account);

            //返回成功处理
            if (response.respCode == "0000" && response.orderStatus == "0000")
            {
                var notify = response.ToPaymentNotify(order.Channel);
                return notify;
            }
            return null;
        }

        /// <summary>
        /// 获取支付结果通知
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        protected override IPayNotify GetPayNotify(string notify,int channel)
        {
            var notifyData = System.Text.RegularExpressions.Regex.Split(notify, "##", RegexOptions.IgnoreCase);
            var accountVersion = notifyData[1];
            var payNotify = System.Web.HttpUtility.UrlDecode(notifyData[2]);
            var notifyResult = InJoyPayDataBuilder.FromString<InJoyPayNotify>(payNotify);
            notifyResult.AccountVersion = Convert.ToInt32(accountVersion);
            return notifyResult;
        }

        /// <summary>
        /// 交易退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, InJoyPayAccount account)
        {
            var refundResult = new RefundCreateResult { State = ResultState.Watting };

            //只支持超时支付退款，采用交易取消接口，全额原路退还退款
            var result = await InJoyMinPayUtil.DoRefund(order, account);

            //00表示请求成功，待后续处理
            if (result.respCode == "0000")
            {
                refundResult.TransactionId = result.trxNo;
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
        protected override async Task DoRefundQuery(RefundOrder order, InJoyPayAccount account)
        {
            var result = await InJoyMinPayUtil.RefundQuery(order, account);

            //返回成功处理
            if (result.respCode == "0000")
            {
                if (result.orderStatus == "0000")
                {
                    RefundNotify notify = new RefundNotify()
                    {
                        AppId = "",
                        Buyer = "",
                        RefundNo = result.trxNo,
                        RefundAmount = Convert.ToDecimal(order.RefundAmount),
                        TimeEnd = DateTime.ParseExact(result.completeDate, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                        TransactionId = result.trxNo
                    };
                    //完成退款单
                    await _payProcess.RefundCompleted(order, notify);
                    order.State = RefundState.Refunded;
                }
                //退款失败处理
                else if (result.orderStatus == "3999")
                {
                    await _payProcess.RefundFailed(order, result.orderStatus, result.orderStatusMsg);
                }
            }
        }

        protected override string Succuess(InJoyPayAccount account)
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
        protected override bool ValidateRefundAccount(InJoyPayAccount account, InJoyPayAccount currentAccount, out ResponseCode code)
        {
            code = ResponseCode.Error;
            //如果账号有变更，且商户号不一致，则这笔退款单无法处理，直接作失败处理
            if (currentAccount?.Version != account.Version && currentAccount?.MerchantNo != account.MerchantNo)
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
        protected override bool ValidateSign(string notify, InJoyPayAccount account)
        {
            var notifyData = System.Text.RegularExpressions.Regex.Split(notify, "##", RegexOptions.IgnoreCase);
            var payNotify = System.Web.HttpUtility.UrlDecode(notifyData[2]);

            return InJoyMinPayUtil.ValidateSign(payNotify, Convert.ToBase64String(account.PublicCert));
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
            var result = notify as InJoyPayNotify;
            code = "";
            msg = result.orderStatusMsg;
            return result.orderStatus == "0000";
        }
    }
}
