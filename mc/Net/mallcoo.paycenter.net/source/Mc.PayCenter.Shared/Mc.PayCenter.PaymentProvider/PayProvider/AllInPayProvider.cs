using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.AllInPay;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using Newtonsoft.Json;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    /// <summary>
    /// 通联支付服务
    /// </summary>
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.AllInWxPay)]
    public class AllInPayProvider : ProviderBase<AllInPayAccount>
    {

        readonly IPayParamsHistoryRepository _payParamsPayHistoryRep;


        public AllInPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(AllInPayProvider)), _services)
        {
            _payParamsPayHistoryRep = ObjectFactory.GetInstance<IPayParamsHistoryRepository>(_services);
        }
        /// <summary>
        /// 退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, AllInPayAccount account)
        {
            var refundResult = new RefundCreateResult { State = ResultState.Watting };

            if (order.RefundType == RefundType.Auto)
            {
                //只支持超时支付退款，采用交易取消接口，全额原路退还退款
                var result = await AllInPayUtil.DoCancel(order, account);

                //00表示请求成功，待后续处理
                if (result.Retcode == "SUCCESS" && result.Trxstatus == "0000")
                {
                    refundResult.TransactionId = result.Trxid;
                    refundResult.State = ResultState.Success;
                    return refundResult;
                }
                refundResult.ErrCode = result?.Trxstatus ?? result.Retcode;
                refundResult.ErrMsg = result.Errmsg ?? result.Retmsg;
                refundResult.State = ResultState.Failed;
                return refundResult;
            }
            else
            {
                refundResult.ErrCode = "Fail";
                refundResult.ErrMsg = ResponseCode.RefundIsNotAllowed.Description();
                refundResult.State = ResultState.Failed;
                return refundResult;
            }
        }
        /// <summary>
        /// 退款查询接口
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task DoRefundQuery(RefundOrder order, AllInPayAccount account)
        {
            var result = await AllInPayUtil.RefundQuery(order, account);

            if (result.Retcode == "SUCCESS" && result.Trxstatus == "0000")
            {
                RefundNotify notify = new RefundNotify()
                {
                    AppId = "",
                    Buyer = result.Acct,
                    RefundNo = result.Trxid,
                    RefundAmount = Convert.ToDecimal(order.RefundAmount),
                    TimeEnd = DateTime.ParseExact(result.Fintime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                    TransactionId = result.Trxid,
                };
                await _payProcess.RefundCompleted(order, notify);
                return;
            }
            //其余情况直接return
            return;
        }

        /// <summary>
        /// 获取支付结果查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, AllInPayAccount account)
        {
            //调起微信支付接口，查询订单
            var result = await AllInPayUtil.OrderQuery(order, account);
            //返回成功处理
            if (result.Retcode == "SUCCESS" && result.Trxstatus == "0000")
            {
                var notify =
                                new PaymentNotify()
                                {
                                    Buyer = result.Acct,
                                    Channel = order.Channel,
                                    AccountVersion = order.PayAccountVersion,
                                    OutTradeNo = result.Trxid,
                                    SellerId = result.CusId,
                                    TimeEnd = DateTime.ParseExact(result.Fintime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                                    TradeState = result.Trxstatus,
                                    TransactionId = result.Trxid,
                                };
                return notify;
            }
            return null;
        }

        /// <summary>
        /// 获取支付通知
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        protected override IPayNotify GetPayNotify(string notify,int channel)
        {
            return AllInPayDataBuilder.FromString<AllInPayNotify>(notify);
        }

        /// <summary>
        /// /统一下单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        protected override async Task<PayParams> GetPayParams(PaymentOrder order, AllInPayAccount account, string openid, string returnUrl, string flowId)
        {
            var requestInfo = "";
            var responseInfo = "";

            AllInPayUnifiedResponse result = null;
            var tupleResult = await AllInPayUtil.UnifiedOrder(order, account, openid);
            result = tupleResult.Item1;
            requestInfo = tupleResult.Item2;
            responseInfo = JsonConvert.SerializeObject(result);
            //这里将支付账号的版本号赋值给支付单，以便在外层创建支付查询任务时使用
            order.PayAccountVersion = account.Version;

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
                    Channel = (int)PayChannel.AllInWxPay,
                    UserId = order.UserId,
                };
                await _payParamsPayHistoryRep.InsertAsync(payHistory);
            }
            catch { }

            //如果统一下单接口调用失败，直接将错误信息返回
            if (result == null || !"SUCCESS".Equals(result?.Retcode) || !"0000".Equals(result?.Trxstatus))
            {
                _log.Info($"单号：{order.Id},统一下单，{Newtonsoft.Json.JsonConvert.SerializeObject(result)}");
                throw new McPayException(ResponseCode.UnifiedOrderFaild, "SUCCESS".Equals(result?.Retcode) ? result?.Errmsg : result?.Retmsg);
            }
            var param = JsonConvert.DeserializeObject<WxParams>(result.Payinfo);
            return new PayParams
            {
                WxParams = param
            };
        }

        /// <summary>
        /// 异步通知结果
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override string Succuess(AllInPayAccount account)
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
        protected override bool ValidateRefundAccount(AllInPayAccount account, AllInPayAccount currentAccount, out ResponseCode code)
        {
            code = ResponseCode.Error;
            //如果账号有变更，且商户号不一致，则这笔退款单无法处理，直接作失败处理
            if (currentAccount?.Version != account.Version && currentAccount?.CusId != account.CusId)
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
        protected override bool ValidateSign(string notify, AllInPayAccount account)
        {
            return AllInPayUtil.ValidateSign(notify, account.PayKey);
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
            var result = notify as AllInPayNotify;
            code = "";
            msg = result.Trxstatus;
            return result.Trxstatus == "0000";
        }
    }
}
