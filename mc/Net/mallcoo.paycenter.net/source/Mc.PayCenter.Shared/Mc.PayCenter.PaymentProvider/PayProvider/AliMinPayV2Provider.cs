using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.AliPay;
using Mc.PayCenter.SDK.AliPay.AliResult;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    /// <summary>
    /// 支付宝小程序支付，由当面付的能力转换为JSAPI_PAY
    /// </summary>
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.AliMinPay)]
    public class AliMinPayV2Provider : ProviderBase<AliMinPayAccount>
    {

        public AliMinPayV2Provider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(AliMinPayV2Provider)), _services)
        {

        }
        /// <summary>
        /// 统一下单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        protected override async Task<PayParams> GetPayParams(PaymentOrder order, AliMinPayAccount account, string openid, string returnUrl, string flowId)
        {
            var orderExtend = await _OrderExtendRepository.GetAsync(order.Id, MongoDB.Driver.ReadPreference.PrimaryPreferred);
            var parkingId = orderExtend?.ParkingExtend?.ParkingId ?? "";
            var carNumber = orderExtend?.ParkingExtend?.CarNumber ?? "";

            if (string.IsNullOrEmpty(account.MchAppId))
            {
                throw new McPayException(ResponseCode.UnifiedOrderFaild, "支付宝收款账号AppId为空");
            }
            //获取授权
            var appauthToken = await GetAlipayMiniToken(account.MchAppId);

            account.PublicKey = GlobalConfigContainerUtil.Instance().AliMinISVPublicKey;
            account.PrivateKey = GlobalConfigContainerUtil.Instance().AliMinISVPrivateKey;
            //调用支付宝SDK（自己处理的）生成支付宝交易号
            var result = await AliPayUtil.MinV2UnifiedOrder(order, account, openid, parkingId,appauthToken, carNumber);
            if (result.Code != "10000")
                throw new McPayException(ResponseCode.UnifiedOrderFaild, result.SubMsg);
            //这里将支付账号的版本号赋值给支付单，以便在外层创建支付查询任务时使用
            order.PayAccountVersion = account.Version;
            //_log.Info($"支付宝支付请求字符串:{result}");
            return new PayParams
            {
                AliParams = new AliParams
                {
                    Sn = result.TradeNo,
                },
            };
        }
        /// <summary>
        /// 订单查询接口
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, AliMinPayAccount account)
        {
            //获取授权
            var appauthToken = await GetAlipayMiniToken(account.MchAppId);
            account.PublicKey = GlobalConfigContainerUtil.Instance().AliMinISVPublicKey;
            account.PrivateKey = GlobalConfigContainerUtil.Instance().AliMinISVPrivateKey;
            //调用支付宝订单查询接口
            var result = await AliPayUtil.MinOrderQuery(order, account, appauthToken);
            //返回状态 TRADE_SUCCESS 表示支付成功 
            if (result.TradeStatus == "TRADE_SUCCESS" || result.TradeStatus == "TRADE_FINISHED")
            {
                //将查询结果转为支付通知
                var notify = result.ToPaymentNotify(order.Channel);
                notify.SellerId = account.SellerId;
                //查询不知道appid，故从账号中添加
                notify.AppId = account.AppId;
                return notify;
            }
            //未成功的情况，不做处理，待下一次继续执行
            return null;
        }
        /// <summary>
        ///退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task DoRefundQuery(RefundOrder order, AliMinPayAccount account)
        {
            var appauthToken = await GetAlipayMiniToken(account.MchAppId);

            account.PublicKey = GlobalConfigContainerUtil.Instance().AliMinISVPublicKey;
            account.PrivateKey = GlobalConfigContainerUtil.Instance().AliMinISVPrivateKey;
            //调用支付宝接口查询退款
            var result = await AliPayUtil.MinRefundQuery(order, account, appauthToken);
            //退款成功 
            if (result.Code == "10000")
            {
                //结果转为通知
                var notify = result.ToNotify();
                if (string.IsNullOrEmpty(notify.AppId))
                    notify.AppId = account.AppId;
                //完成退款单
                await _payProcess.RefundCompleted(order, notify);
                order.State = RefundState.Refunded;
            }
            //如果查询退款结果未成功，待下次查询
        }
        /// <summary>
        /// 退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, AliMinPayAccount account)
        {
            var appauthToken = await GetAlipayMiniToken(account.MchAppId);

            account.PublicKey = GlobalConfigContainerUtil.Instance().AliMinISVPublicKey;
            account.PrivateKey = GlobalConfigContainerUtil.Instance().AliMinISVPrivateKey;

            //调起支付宝退款接口
            var result = await AliPayUtil.MinRefund(order, account, appauthToken);
            var refundResult = new RefundCreateResult { State = ResultState.Watting };
            //10000表示成功，待后续处理,
            if (result.Code == "10000" || result.SubCode.Contains("ACQ.DISCORDANT_REPEAT_REQUEST"))
            {
                refundResult.State = ResultState.Success;
                refundResult.TransactionId = result.TradeNo;
                return refundResult;
            }
            //ACQ.SYSTEM_ERROR 表示系统错误，如果系统错误，不做操作，等待下一次退款请求
            if (!result.SubCode.Contains("ACQ.SYSTEM_ERROR"))
            {
                refundResult.State = ResultState.Failed;
                refundResult.ErrMsg = result.SubMsg;
                refundResult.ErrCode = result.SubCode;
                return refundResult;
            }
            return refundResult;
        }
        /// <summary>
        /// 获取报文通知
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        protected override IPayNotify GetPayNotify(string notify,int channel)
        {
            return AliPayDataBuilder.FromString<AliMinNotify>(notify);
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
            var result = notify as AliMinNotify;
            code = result.TradeStatus;
            msg = result.TradeStatus;
            return result.TradeStatus == "TRADE_SUCCESS" || result.TradeStatus == "TRADE_FINISHED";
        }

        protected override bool ValidateSign(string notify, AliMinPayAccount account)
        {
            account.PublicKey = GlobalConfigContainerUtil.Instance().AliMinISVPublicKey;
            return AliPayUtil.ValidateSign(notify, account.PublicKey);
        }

        protected override string Succuess(AliMinPayAccount account)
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
        protected override bool ValidateRefundAccount(AliMinPayAccount account, AliMinPayAccount currentAccount, out ResponseCode code)
        {
            code = ResponseCode.Error;
            //如果账号有变更，且商户号不一致，则这笔退款单无法处理，直接作失败处理
            if (currentAccount?.Version != account.Version && currentAccount?.AppId != account.AppId)
            {
                code = ResponseCode.AccountChanged;
                return false;
            }
            return true;
        }


        /// <summary>
        /// 获取支付宝小程序的的miniToken（AppAuthToken）
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        private async Task<string> GetAlipayMiniToken(string appId)
        {
            string result = string.Empty;
            try
            {
                Mc.OPService.ContractModel.AccessTokenRequest request = new Mc.OPService.ContractModel.AccessTokenRequest()
                {
                    appID = appId,
                    PlatForm = Mc.OPService.Enum.PlatForm.Ali
                };

                var response = await Mc.OPService.Client.APIClient.GetInstance.GetMiniAccessTokenAsync(request);

                if (response.Code == Mc.OPService.Code.CodeEnum.Success)
                {
                    result = response.Data;
                }
            }
            catch{}
            return result;
        }
    }
}
