using System;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Data;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.SDK.UnionPay;
using Mc.PayCenter.SDK.UnionPay.PayUtils;
using Mc.PayCenter.Util;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.IProvider;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.UnionPay)]
    public class UnPayProvider : ProviderBase<UnionPayAccount>
    {
        static readonly UnionPayDataBuilder Builder = new UnionPayDataBuilder();
        public UnPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(UnPayProvider)), _services)
        {
        }

        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, UnionPayAccount account)
        {
            var result = await UnionPayUtil.OrderQuery(order, account);
            //返回状态 TRADE_SUCCESS 表示支付成功 
            if ((result.RespCode == "00" || result.RespCode == "A6") && result.OrigRespCode == "00")
            {
                //将查询结果转为支付通知
                var notify = result.ToPaymentNotify(order.Channel);
                if (string.IsNullOrEmpty(notify.SellerId))
                    notify.SellerId = account.MerId;
                return notify;
            }
            return null;
        }

        protected override async Task<PayParams> GetPayParams(PaymentOrder order, UnionPayAccount account, string openid, string returnUrl, string flowId)
        {
            var result = UnionPayUtil.UnifiedOrder(order, account, returnUrl);
            //这里将支付账号的版本号赋值给支付单，以便在外层创建支付查询任务时使用
            order.PayAccountVersion = account.Version;
            //_log.Info($"支付宝支付请求字符串:{result}");
            return new PayParams
            {
                UnionParams = new UnionParams
                {
                    SubmitHtml = result,
                },
            };
        }

        protected override async Task DoRefundQuery(RefundOrder order, UnionPayAccount account)
        {
            var result = await UnionPayUtil.RefundQuery(order, account);
            //退款成功 
            if ((result.RespCode == "00" || result.RespCode == "A6") && result.OrigRespCode == "00")
            {
                //结果转为通知
                var notify = result.ToNotify();
                if (string.IsNullOrEmpty(notify.AppId))
                    notify.AppId = account.MerId;
                //完成退款单
                await _payProcess.RefundCompleted(order, notify);
                order.State = RefundState.Refunded;
                return;
            }
            //如果查询退款结果未成功，待下次查询
            if (result.RespCode == "03" || result.RespCode == "04" || result.RespCode == "05")
                return;
            await _payProcess.RefundFailed(order, result.OrigRespCode, result.OrigRespMsg);
        }

        protected override IPayNotify GetPayNotify(string notify, int channel)
        {
            return Builder.FromString<UnPayNotify>(notify);
        }

        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            var result = notify as UnPayNotify;
            code = result.RespCode;
            msg = result.RespMsg;
            return result.RespCode == "00" || result.RespCode == "A6";

        }

        protected override bool ValidateSign(string notify, UnionPayAccount account)
        {
            return UnionPayUtil.ValidateSign(notify, account.PublicKey);
        }

        protected override string Succuess(UnionPayAccount account)
        {
            return "success";
        }

        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, UnionPayAccount account)
        {
            var result = await UnionPayUtil.Refund(order, account);
            var refundResult = new RefundCreateResult { State = ResultState.Failed };
            //00表示请求成功，待后续处理
            if (result.RespCode == "00" || result.RespCode == "A6")
            {
                refundResult.State = ResultState.Success;
                refundResult.TransactionId = result.QueryId;
                return refundResult;
            }
            return refundResult;
        }

        protected override bool ValidateRefundAccount(UnionPayAccount account, UnionPayAccount currentAccount, out ResponseCode code)
        {
            code = ResponseCode.AccountChanged;
            return currentAccount?.Version == account.Version || currentAccount?.MerId == account.MerId;
        }

        public override async Task<RefundCallbackResponse> RefundCallBack(string notify, int channel)
        {
            //支付通知序列化
            var result = Builder.FromString<UnRefundNotify>(notify);
            if (result == null)
                throw new Exception("通知类型不正确");
            if (result.RespCode != "00" && result.RespCode != "A6")
            {
                _log.Info("交易状态非法，通知信息：{0}", notify);
                throw new Exception("请求处理失败");
            }
            _log.Info($"======银联退款回调开始,时间:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}========");
            _log.Info($"通知信息:{notify}");
            //取出支付单信息
            var order = await _refundOrderRepository.GetAsync(result.OrderId);
            if (order == null)
                throw new Exception("未找到退款单");
            if (order.State != RefundState.Refunding)
                return new RefundCallbackResponse { Result = "success" };
            //根据通知里带的支付版本号信息及支付账号ID取出支付账号信息
            var account = await _payAccountService.GetRefundAccount<UnionPayAccount>(order.AccountId, (int)PayChannel.UnionPay, order.AccountVersion);
            if (account == null)
                throw new Exception("未找到支付账户");

            //验证签名
            if (!UnionPayUtil.ValidateSign(notify, account.PublicKey))
                throw new Exception("验证签名失败");
            await _payProcess.RefundCompleted(order, result.ToNotify());
            return new RefundCallbackResponse { Result = "success" };
        }
    }
}
