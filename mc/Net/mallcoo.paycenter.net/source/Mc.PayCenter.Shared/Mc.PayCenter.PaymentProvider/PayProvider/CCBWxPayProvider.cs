using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.CcbPay;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.CCBWxMinPay)]
    public class CCBWxPayProvider : ProviderBase<CCBWxPayAccount>
    {

        readonly IPayParamsHistoryRepository _payParamsPayHistoryRep;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        protected override async Task<PayParams> GetPayParams(PaymentOrder order, CCBWxPayAccount account, string openid, string returnUrl, string flowId)
        {

            CCBMinPayResponse result = null;
            var tempBody = order.Body;//临时保存body

            var requestInfo = "";
            var responseInfo = "";
            //统一下单，获取支付参数
            var tupleResult = await CCBWxPayUtil.WxMinUnifiedOrder(order, account, openid);
            result = tupleResult.Item1;
            requestInfo = tupleResult.Item2;
            responseInfo = JsonConvert.SerializeObject(result);

            //如果统一下单接口调用失败，直接将错误信息返回
            if (!result.SUCCESS || result.ERRCODE != "000000")
            {
                _log.Info($"单号：{order.Id},统一下单，{responseInfo}");
                throw new McPayException(ResponseCode.UnifiedOrderFaild, result.ERRMSG);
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
            //将支付账号版本号传出，以便后续创建订单查询任务时使用
            order.PayAccountVersion = account.Version;
            order.Body = tempBody;


            return new PayParams
            {
                WxParams = new WxParams
                {
                    AppId = result.appId,
                    NoceStr = result.nonceStr,
                    PaySign = result.paySign,
                    SignType = result.signType,
                    TimeStamp = result.timeStamp,
                    Package = result.package,
                },
            };
        }


        public CCBWxPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(CCBWxPayProvider)),_services)
        {
            _payParamsPayHistoryRep = ObjectFactory.GetInstance<IPayParamsHistoryRepository>(_services);
        }



        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, CCBWxPayAccount account)
        {
            //调起微信支付接口，查询订单
            var result = await CCBWxPayUtil.OrderQuery(order, account);
            //返回成功处理
            if (result.RETURN_CODE == "000000" && result.QUERYORDER.STATUSCODE == "1")
            {
                var notify = result.ToPaymentNotify(order.Channel);
                return notify;
            }
            return null;
        }
        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task DoRefundQuery(RefundOrder order, CCBWxPayAccount account)
        {
            //调用微信接口查询退款状态
            var result = await CCBWxPayUtil.RefundQuery(order, account);
            //如果返回状态为成功，则将退款单状态改为已退并返回给应用端
            if (result.RETURN_CODE == "000000" && result.TX_INFO != null && result.TX_INFO.RefundList != null && result.TX_INFO.RefundList.Count > 0)
            {
                //退款流水号
                string refundSerial = order.Id.Substring(order.Id.Length - 15);
                var refundRecord = result.TX_INFO.RefundList.Where(it => it.REFUND_CODE == refundSerial).FirstOrDefault();
                //var refundRecord = result.TX_INFO.RefundList.First();

                if (refundRecord != null && refundRecord.STATUS == "1" && !string.IsNullOrEmpty(refundRecord.OriOvrlsttnEV_Trck_No))
                {
                    RefundNotify notify = new RefundNotify()
                    {
                        AppId = "",
                        Buyer = account.MerChantId,
                        RefundNo = refundRecord.OriOvrlsttnEV_Trck_No,
                        RefundAmount = Convert.ToDecimal(refundRecord.REFUNDEMENT_AMOUNT),
                        TimeEnd = DateTime.ParseExact(refundRecord.REFUND_DATE, "yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.CurrentCulture),
                        TransactionId = refundRecord.OriOvrlsttnEV_Trck_No,
                    };
                    await _payProcess.RefundCompleted(order, notify);
                    return;
                }
            }
            //其余情况直接return
            return;
        }
        /// <summary>
        /// 获取支付参数
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        protected override IPayNotify GetPayNotify(string notify,int channel)
        {
            return CCBWxPayUtil.FromString<CCBMinPayNotify>(notify);
        }

        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            code = "httpStatus Code:200";
            msg = "支付成功";
            return true;
        }

        protected override bool ValidateSign(string notify, CCBWxPayAccount account)
        {
            return true;
        }

        protected override string Succuess(CCBWxPayAccount account)
        {
            return "success";
        }

        /// <summary>
        /// 退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, CCBWxPayAccount account)
        {
            //取出支付单信息
            var paymentOrder = await _payOrderRepository.GetAsync(order.PayOrderId);
            var result = await CCBWxPayUtil.Refund(order, account, paymentOrder);
            var refundResult = new RefundCreateResult { State = ResultState.Watting };
            if (result.RETURN_CODE == "000000")//支付成功
            {
                refundResult.State = ResultState.Success;
                refundResult.TransactionId = "";
            }
            else
            {
                refundResult.State = ResultState.Failed;
                refundResult.ErrCode = result.RETURN_CODE;
                refundResult.ErrMsg = result.RETURN_MSG;
            }
            return refundResult;
        }

        /// <summary>
        /// 验证退款代码
        /// </summary>
        /// <param name="account"></param>
        /// <param name="currentAccount"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        protected override bool ValidateRefundAccount(CCBWxPayAccount account, CCBWxPayAccount currentAccount, out ResponseCode code)
        {
            code = ResponseCode.Error;
            //如果账号有变更，且商户号不一致，则这笔退款单无法处理，直接作失败处理
            if (currentAccount?.Version != account.Version && currentAccount?.MerChantId != account.MerChantId)
            {
                code = ResponseCode.AccountChanged;
                return false;
            }
            //退款需验证操作员账号和登录密码
            if (string.IsNullOrEmpty(currentAccount?.PayPwd) || string.IsNullOrEmpty(currentAccount?.UserId))
            {
                code = ResponseCode.RefundArgsNotConfig;
                return false;
            }
            return true;
        }


    }
}
