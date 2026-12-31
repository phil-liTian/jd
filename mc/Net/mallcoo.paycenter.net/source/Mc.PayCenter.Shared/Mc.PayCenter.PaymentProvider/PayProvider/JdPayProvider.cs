using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.JdPay;
using Mc.PayCenter.SDK.JdPay.Models;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using Newtonsoft.Json;
using System.Text.RegularExpressions;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.JdPay)]
    public class JdPayProvider : ProviderBase<JdPayAccount>
    {
        static readonly Log jdLog = new Log("JdPayProvider");

        public JdPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(JdPayProvider)), _services)
        {
        }

        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, JdPayAccount account)
        {
            var result = await JdPayUtil.OrderQuery(order, account);
            //返回状态 000000 表示查询成功 
            if (result.result.code == "000000" && result.status == "2")
            {
                //将查询结果转为支付通知
                var notify = result.ToPaymentNotify(order.Channel);
                if (string.IsNullOrEmpty(notify.SellerId))
                    notify.SellerId = account.MchId;
                return notify;
            }
            return null;
        }
        /// <summary>
        /// 获取支付参数
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        protected override async Task<PayParams> GetPayParams(PaymentOrder order, JdPayAccount account, string openid, string returnUrl, string flowId)
        {
            //车场添加风控字段
            var orderExtend = await _OrderExtendRepository.GetAsync(order.Id, ReadPreference.PrimaryPreferred);
            var parkPlace = orderExtend?.ParkingExtend?.ParkPlace ?? "";
            var chargingTime = orderExtend?.ParkingExtend?.ChargingTime ?? 0;

            var result = JdPayUtil.UnifiedOrder(order, account, chargingTime, parkPlace);
            //_log.Info($"京东支付页面：{result}");
            return new PayParams
            {
                JdParams = new JdParams
                {
                    SubmitHtml = result,
                },
            };
        }

        protected override async Task DoRefundQuery(RefundOrder order, JdPayAccount account)
        {
            var result = await JdPayUtil.RefundQuery(order, account);
            //退款成功 
            if (result.result.code == "000000")
            {
                //结果转为通知
                var notify = result.ToNotify();
                if (string.IsNullOrEmpty(notify.AppId))
                    notify.AppId = account.MchId;
                //完成退款单
                await _payProcess.RefundCompleted(order, notify);
                order.State = RefundState.Refunded;
            }
            //如果查询退款结果未成功，待下次查询
        }

        protected override IPayNotify GetPayNotify(string notify, int channel)
        {
            //同步调用异步
            var result = Task.Run(() => GetPayNotifyAsync(notify)).GetAwaiter().GetResult();
            return result;
        }

        protected async Task<IPayNotify> GetPayNotifyAsync(string notify)
        {
            jdLog.Info("PayNotify content:" + notify);
            var notifyData = Regex.Split(notify, "@@", RegexOptions.IgnoreCase);
            var orderId = notifyData[0];
            var notifyXml = notifyData[1];
            jdLog.Info("PayNotify content orderId:" + orderId);
            jdLog.Info("PayNotify content notifyXml:" + notifyXml);
            var order = await _payOrderRepository.GetAsync(orderId);
            var account = await _payAccountService.GetPayAccount<JdPayAccount>(order.AccountId, order.Channel);
            var result = JdPayDataBuilder.FromXml<JdPayNotify>(notifyXml, account);
            result.AccountVersion = account.Version;
            jdLog.Info("PayNotify result:" + JsonConvert.SerializeObject(result));
            return result;
        }

        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            var jdPayNotify = notify as JdPayNotify;
            code = jdPayNotify.result.code;
            msg = jdPayNotify.result.desc;
            return jdPayNotify.result.code == "000000" && jdPayNotify.status == "2";
        }

        protected override bool ValidateSign(string notify, JdPayAccount account)
        {
            return true;
        }

        protected override string Succuess(JdPayAccount account)
        {
            return "success";
        }

        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, JdPayAccount account)
        {
            var result = await JdPayUtil.Refund(order, account);
            var refundResult = new RefundCreateResult { State = ResultState.Watting };
            if (result.status == "" || result.status == "3")//重新发起申请
            {
                return refundResult;
            }
            //00表示请求成功，待后续处理
            if (result.status == "0" || result.status == "1")
            {
                refundResult.TransactionId = result.tradeNum;
                refundResult.State = ResultState.Success;
                return refundResult;
            }
            //失败
            if (result.status == "2")
            {
                refundResult.ErrCode = result.result.code;
                refundResult.ErrMsg = result.result.desc;
                refundResult.State = ResultState.Failed;
                return refundResult;
            }
            return refundResult;
        }

        public override async Task<RefundCallbackResponse> RefundCallBack(string notify, int channel)
        {
            jdLog.Info("RefundCallBack content:" + notify);
            var notifyData = notify.Split("@@".ToCharArray());
            var orderId = notifyData[0];
            var notifyXml = notifyData[1];
            jdLog.Info("RefundCallBack content orderId:" + orderId);
            jdLog.Info("RefundCallBack content notifyXml:" + notifyXml);
            var order = await _refundOrderRepository.GetAsync(orderId);
            if (order == null)
                throw new Exception("未找到退款单");
            var account = await _payAccountService.GetRefundAccount<JdPayAccount>(order.AccountId, order.Channel, order.AccountVersion);
            if (account == null)
                throw new Exception("未找到支付账户");
            var result = JdPayDataBuilder.FromXml<JdPayRefundNotify>(notifyXml, account);
            jdLog.Info("RefundCallBack result:" + JsonConvert.SerializeObject(result));
            await _payProcess.RefundCompleted(order, result.ToNotify());
            return new RefundCallbackResponse { Result = "success" };
        }

        protected override bool ValidateRefundAccount(JdPayAccount account, JdPayAccount currentAccount, out ResponseCode code)
        {
            code = ResponseCode.AccountChanged;
            return currentAccount?.Version == account.Version || currentAccount?.MchId == account.MchId;
        }
    }
}
