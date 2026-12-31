using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Data.MongoRepositorys.PayChannels;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.PaymentProvider.Providers;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.CommonPay;
using Mc.PayCenter.SDK.CommonPay.CommonPayRequest;
using Mc.PayCenter.SDK.CommonPay.pay;
using Mc.PayCenter.SDK.CommonPay.refund;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using MongoDB.Bson;
using Newtonsoft.Json;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using System.Collections.Concurrent;
using System.Text.RegularExpressions;

namespace Mc.PayCenter.PaymentProvider.PayProvider
{
    /// <summary>
    /// 通用支付provider
    /// </summary>
    [DependencyIoc(typeof(IPayProvider), -999)]
    public class CommonPayProvider : ProviderBase<CommonPayAccount>
    {

        private readonly IUrlRouteConfigRepository urlRouteConfigRepository;
        private readonly IPayChannelRepository payChannelRepository;
        private readonly IPayOrderExtendRepository payOrderExtendRepository;
        private readonly IPaymentOrderFlowRepository paymentOrderFlowRepository;
        private static object @lock = new object();

        //这边client管理暂时放到CommonPayProvider中，后续的时间需要单独挪出来
        private ConcurrentDictionary<string, RpcHttpClient> _clients = new ConcurrentDictionary<string, RpcHttpClient>();
        public CommonPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(CommonPayProvider)),_services)
        {
            urlRouteConfigRepository = ObjectFactory.GetInstance<IUrlRouteConfigRepository>(_services);
            payChannelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);
            payOrderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            paymentOrderFlowRepository = ObjectFactory.GetInstance<IPaymentOrderFlowRepository>(_services);
        }

        /// <summary>
        /// 添加锁，保证本进程中包含对应所有的客户端示例
        /// 但是这边存在一个问题，如果一直在改host地址，那么这个对象就无限增大，可能会出现oom
        /// </summary>
        /// <param name="host"></param>
        /// <returns></returns>
        protected RpcHttpClient GetClient(string host)
        {
            RpcHttpClient client;
            if (!_clients.TryGetValue(host, out client))
            {
                lock (@lock)
                {
                    if (!_clients.TryGetValue(host, out client))
                    {
                        client = new RpcHttpClient(host, timeout: 3000);
                        client.RegistTracing(GlobalConfigContainerUtil.Instance().Tracing.SystemID, GlobalConfigContainerUtil.Instance().Tracing.SystemName, GlobalConfigContainerUtil.Instance().Tracing.Environment);
                        _clients[host] = client;
                    }
                }
            }
            return client;
        }

        /// <summary>
        /// 通过支付渠道获取配置,注意这个接口不能带上下文
        /// </summary>
        /// <param name="channelId"></param>
        /// <returns></returns>
        private async Task<UrlRouteConfig> GetAccountRouteUrlConfig(int channelId)
        {
            var urlRouteConfig = await urlRouteConfigRepository.GetUrlRouteConfig(channelId).ConfigureAwait(false);
            if (!urlRouteConfig.UseUrlRoute)
            {
                //这边的这个错误理论上来说不会触发
                throw new McPayMpException();
            }
            return urlRouteConfig;
        }

        private async Task<ChannelResponse<T2>> GetHttpResult<T1, T2>(int channel, AccountRouteEventType eventType, T1 t1)
        {
            //1、通过渠道去取当前渠道Url的Route配置，主要要先一个构造器，从构造器里面渠
            UrlRouteConfig accountRouteUrlConfig = await GetAccountRouteUrlConfig(channel).ConfigureAwait(false);
            if (accountRouteUrlConfig == null || !accountRouteUrlConfig.UseUrlRoute)
            {
                throw new McPayException(ResponseCode.AccountRouteSettingError);
            }
            //根据类型，获取具体的接口名
            string resourceUrl = accountRouteUrlConfig.AccountUrlList.First(l => l.AccountRouteUrlType == eventType).Url;
            //2、调用实际的接口
            var client = GetClient(accountRouteUrlConfig.Host);
            try
            {
                return await client.PostAsync<T1, ChannelResponse<T2>>(resourceUrl, t1).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _log.Error(ex, "调用渠道接口异常");
                throw new McPayException(ResponseCode.ChannelServiceError);
            }
        }

        private ChannelCommonAccount GetChannelCommonAccount(CommonPayAccount account, PaymentOrder order, RefundOrder refundOrder = null)
        {
            int channelId = account.Channel;
            var channelCommonAccount = new SDK.CommonPay.ChannelCommonAccount()
            {
                AccountDocument = account.AccountDocument.ToJson(),
                AccountId = order.AccountId,
                AppId = account.AppId,
                FinishUrl = order.ReturnUrl,
                MerchantNo = account.MerchantNo,
                PayAccountVersion = order.PayAccountVersion,
                PayNotifyUrl = $"{GlobalConfigContainerUtil.Instance().CommonPayNoticeUrl}{channelId}/{order.Id}/{account.Version}"
            };
            if (refundOrder != null)
            {
                channelCommonAccount.RefundNotifyUrl = $"{GlobalConfigContainerUtil.Instance().CommonPayRefundNoticeUrl}{channelId}/{refundOrder.Id}";
            }
            return channelCommonAccount;
        }

        private ChannelPaymentOrder GetChannelPaymentOrder(PaymentOrder order, PayOrderExtend orderExtend, string flowId)
        {
            var channelPaymentOrder = new SDK.CommonPay.ChannelPaymentOrder()
            {
                Amount = (int)(order.Amount * 100),
                Id = order.Id,
                flowId = flowId,
                OrderDesc = order.OrderDes,
                OrderExtend = new SDK.CommonPay.ChannelOrderExtend()
                {
                    ChargingTime = orderExtend.ParkingExtend.ChargingTime,
                    ParkPlace = orderExtend.ParkingExtend.ParkPlace,
                    FeeID= orderExtend.ParkingExtend.FeeID,
                    DelayTime = orderExtend.ParkingExtend.DelayTime

                },
                PaymentOrderTime = new SDK.CommonPay.ChannelPaymentOrderTime()
                {
                    CreateTime = order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    ExpireTime = order.ExpireTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    PaymentTime = order.PaymentTime.ToString("yyyy-MM-dd HH:mm:ss")
                }
            };
            return channelPaymentOrder;
        }

        private ChannelRefundOrder GetChannelRefundOrder(PaymentOrder payOrder, RefundOrder refundOrder, PayOrderExtend payOrderExtend)
        {
            return new ChannelRefundOrder()
            {
                OrderAmount = (int)(payOrder.Amount * 100),
                PayOrderId = payOrder.Id,
                PayFlowId = payOrderExtend.FlowId,
                RefundAmount = (int)(refundOrder.RefundAmount * 100),
                RefundOrderId = refundOrder.Id,
                RefundReason = refundOrder.RefundDes,
                PayTransactionId = refundOrder.TransactionId,
                CreateTime = payOrder.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                RefundCreateTime = refundOrder.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
            };
        }


        /// <summary>
        /// 获取支付参数
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        protected override async Task<PayParams> GetPayParams(PaymentOrder order, CommonPayAccount account, string openid, string returnUrl, string flowId)
        {
            int channelId = account.Channel;
            PayOrderExtend orderExtend = await payOrderExtendRepository.GetAsync(order.Id);
            var channelInfo = await payChannelRepository.GetByEnum(channelId);
            UnifiedOrderRequest request = new UnifiedOrderRequest()
            {
                Behavior = new SDK.CommonPay.ChannelBehavior()
                {
                    ReturnUrl = returnUrl
                },
                Channel = channelInfo.ChannelLabel,
                CommonAccount = GetChannelCommonAccount(account, order),
                MallId = order.MallId,
                PaymentOrder = GetChannelPaymentOrder(order, orderExtend, flowId),
                UserIdentity = new SDK.CommonPay.ChannelUserIdentity()
                {
                    OpenId = openid,
                    UserId = order.UserId
                }
            };
            var payParamsResult = await GetHttpResult<UnifiedOrderRequest, UnifiedOrderResponse>(channelId, AccountRouteEventType.UnifiedOrder, request);
            //判断返回值
            if (payParamsResult.Code != 1 || payParamsResult.Data == null)
            {
                throw new McPayMpException(payParamsResult.Message);
            }
            var payParams = new PayParams();
            payParams.CommonPayParams = new CommonPayParams()
            {
                ChannelId = channelId,
                ExecuteType = payParamsResult.Data.ParamsUseType,
                WxSdkParams = new WxParamsNew(),
                AliSdkParams = new AliParams()
            };

            payParams.CommonPayParams.SubmitHtml = payParamsResult.Data?.SubmitHtml;
            payParams.CommonPayParams.RedirectUrl = payParamsResult.Data?.RedirectUrl;

            payParams.CommonPayParams.AliSdkParams.Sn = payParamsResult.Data?.AliJsSDKResult?.Sn;

            payParams.CommonPayParams.WxSdkParams.appId = payParamsResult.Data?.WxJsSDKResult?.AppId;
            payParams.CommonPayParams.WxSdkParams.nonceStr = payParamsResult.Data?.WxJsSDKResult?.NonceStr;
            payParams.CommonPayParams.WxSdkParams.package = payParamsResult.Data?.WxJsSDKResult?.PackageValue;
            payParams.CommonPayParams.WxSdkParams.timeStamp = payParamsResult.Data?.WxJsSDKResult?.timeStamp;
            payParams.CommonPayParams.WxSdkParams.signType = payParamsResult.Data?.WxJsSDKResult?.SignType;
            payParams.CommonPayParams.WxSdkParams.paySign = payParamsResult.Data?.WxJsSDKResult?.PaySign;

            //3、处理返回值
            return payParams;
        }

        /// <summary>
        /// 进行退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<RefundCreateResult> DoRefund(RefundOrder refundOrder, CommonPayAccount account)
        {

            var refundResult = new RefundCreateResult { State = ResultState.Watting };

            int channelId = account.Channel;
            var channelInfo = await payChannelRepository.GetByEnum(channelId);
            var payOrder = await _payOrderRepository.GetAsync(refundOrder.PayOrderId);
            var payOrderExtend = await _OrderExtendRepository.GetAsync(refundOrder.PayOrderId);
            DoRefundRequest request = new DoRefundRequest()
            {
                Channel = channelInfo.ChannelLabel,
                CommonAccount = GetChannelCommonAccount(account, payOrder, refundOrder),
                MallId = refundOrder.MallId,
                RefundOrder = GetChannelRefundOrder(payOrder, refundOrder, payOrderExtend)
            };
            var refundNotifyResponse = await GetHttpResult<DoRefundRequest, RefundNotifyResponse>(channelId, AccountRouteEventType.RefundOrder, request);
            if (refundNotifyResponse.Code != 1 || refundNotifyResponse.Data == null)
            {
                throw new McPayMpException(refundNotifyResponse.Message);
            }
            //申请退款成功
            if (refundNotifyResponse.Data.RefundState == (int)CommonPayState.Success)
            {
                refundResult.State = ResultState.Success;
                refundResult.TransactionId = refundNotifyResponse.Data.RefundTransactionId;
                return refundResult;
            }
            //申请退款失败
            if (refundNotifyResponse.Data.RefundState == (int)CommonPayState.Failed)
            {
                refundResult.State = ResultState.Failed;
                refundResult.ErrMsg = refundNotifyResponse.Data.ErrMsg;
                refundResult.ErrCode = refundNotifyResponse.Data.ErrCode;
                return refundResult;
            }
            return refundResult;
        }

        /// <summary>
        /// 退款接口
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task DoRefundQuery(RefundOrder refundOrder, CommonPayAccount account)
        {
            int channelId = account.Channel;
            var channelInfo = await payChannelRepository.GetByEnum(channelId);
            var payOrder = await _payOrderRepository.GetAsync(refundOrder.PayOrderId);
            var payOrderExtend = await _OrderExtendRepository.GetAsync(refundOrder.PayOrderId);
            RefundQueryRequest request = new RefundQueryRequest()
            {
                Channel = channelInfo.ChannelLabel,
                CommonAccount = GetChannelCommonAccount(account, payOrder, refundOrder),
                MallId = refundOrder.MallId,
                RefundOrder = GetChannelRefundOrder(payOrder, refundOrder, payOrderExtend)
            };
            var refundNotifyResponse = await GetHttpResult<RefundQueryRequest, RefundNotifyResponse>(channelId, AccountRouteEventType.RefundOrderQuery, request);
            if (refundNotifyResponse.Code == 1)
            {
                if (refundNotifyResponse.Data.RefundState == (int)CommonPayState.Success)
                {
                    RefundNotify notify = new RefundNotify()
                    {
                        AppId = "",
                        Buyer = refundNotifyResponse.Data.Buyer,
                        RefundNo = refundNotifyResponse.Data.RefundTransactionId,
                        RefundAmount = refundOrder.RefundAmount,
                        TimeEnd = refundNotifyResponse.Data.RefundTime.HasValue ? Convert.ToDateTime(refundNotifyResponse.Data.RefundTime) : DateTime.MinValue,
                        TransactionId = refundNotifyResponse.Data.RefundTransactionId,
                    };
                    await _payProcess.RefundCompleted(refundOrder, notify);
                    return;
                }
                else if (refundNotifyResponse.Data.RefundState == (int)CommonPayState.Failed)
                {
                    //作退款失败处理
                    await _payProcess.RefundFailed(refundOrder, refundNotifyResponse.Data.ErrCode, refundNotifyResponse.Data.ErrMsg);
                }
            }
            return;
        }

        /// <summary>
        /// 查询订单支付结果
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, CommonPayAccount account)
        {
            int channelId = account.Channel;
            var channelInfo = await payChannelRepository.GetByEnum(channelId);
            var orderExtend = await payOrderExtendRepository.GetAsync(order.Id);
            PayOrderQueryRequest request = new PayOrderQueryRequest()
            {
                Channel = channelInfo.ChannelLabel,
                CommonAccount = GetChannelCommonAccount(account, order),
                MallId = order.MallId,
                PaymentOrder = GetChannelPaymentOrder(order, orderExtend, orderExtend.FlowId)
            };
            var payOrderNotifyResponse = await GetHttpResult<PayOrderQueryRequest, PayOrderNotifyResponse>(channelId, AccountRouteEventType.OrderQuery, request);
            if (payOrderNotifyResponse.Code != 1 || payOrderNotifyResponse.Data == null)
            {
                throw new McPayMpException(payOrderNotifyResponse.Message);
            }

            if (payOrderNotifyResponse.Data.PayState == (int)CommonPayState.Success)
            {
                PaymentNotify notify = new PaymentNotify()
                {
                    SellerId = payOrderNotifyResponse.Data.SellerId,
                    Buyer = payOrderNotifyResponse.Data.Buyer,
                    OutTradeNo = payOrderNotifyResponse.Data.OutTradeNo,
                    TimeEnd = payOrderNotifyResponse.Data.TimeEnd.HasValue ? Convert.ToDateTime(payOrderNotifyResponse.Data.TimeEnd) : DateTime.MinValue,
                    TransactionId = payOrderNotifyResponse.Data.TransactionId,
                    TradeState = payOrderNotifyResponse.Data.TradeState,
                    Channel = channelId
                };
                return notify;
            }
            return null;
        }

        /// <summary>
        /// 解析回调内容
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        protected override IPayNotify GetPayNotify(string notify, int channel)
        {
            //notify 结构：orderId##*****||version##**||header##******||body##****

            var notifyData = System.Text.RegularExpressions.Regex.Split(notify, "##", RegexOptions.IgnoreCase);

            var orderId = notifyData[0];
            var accountVersion = Convert.ToInt32(notifyData[1]);
            var headerJson = notifyData[2];
            var content = notifyData[3];

            Dictionary<string, string> headerList = JsonConvert.DeserializeObject<Dictionary<string, string>>(headerJson);

            //取出支付单信息
            //UNDO 目前的客户端，应该已经ConfigureAwait:false了，这块需要待确认，否则会死锁
            PaymentOrder order = _payOrderRepository.GetAsync(orderId).Result;
            //取出支付账户
            var account = _payAccountService.GetPayAccountByVersion<CommonPayAccount>(order.AccountId, channel, accountVersion, "").Result;
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }

            //应该已经ConfigureAwait
            var channelInfo = payChannelRepository.GetByEnum(channel).Result;
            PayCallbackRequest request = new PayCallbackRequest()
            {
                Channel = channelInfo.ChannelLabel,
                CommonAccount = GetChannelCommonAccount(account, order),
                HeaderList = headerList,
                MallId = order.MallId,
                OrderId = order.Id,
                RequestBody = content
            };
            //目前的客户端，应该已经ConfigureAwait:false了，这块需要待确认，否则会死锁
            var PayOrderNotifyResponse = GetHttpResult<PayCallbackRequest, PayOrderNotifyResponse>(channel, AccountRouteEventType.PayCallback, request).Result;
            if (PayOrderNotifyResponse.Code != 1 || PayOrderNotifyResponse.Data == null)
            {
                throw new McPayException(ResponseCode.ChannelServiceError, PayOrderNotifyResponse.Message);
            }

            //支持流水模式
            if (!string.IsNullOrEmpty(PayOrderNotifyResponse.Data?.FlowId) && string.IsNullOrEmpty(PayOrderNotifyResponse.Data.OutTradeNo))
            {
                var flow = paymentOrderFlowRepository.GetAsync(PayOrderNotifyResponse.Data?.FlowId).ConfigureAwait(false).GetAwaiter().GetResult();
                PayOrderNotifyResponse.Data.OutTradeNo = flow.PayOrderId;
            }

            if (PayOrderNotifyResponse.Data.PayState == (int)CommonPayState.Success)
            {
                //返回数据
                return new CommonPayNotice()
                {
                    AccountVersion = PayOrderNotifyResponse.Data.AccountVersion.HasValue ? Convert.ToInt32(PayOrderNotifyResponse.Data.AccountVersion) : 0,
                    FlowId = PayOrderNotifyResponse.Data?.FlowId,
                    Amount = (decimal)(PayOrderNotifyResponse.Data.Amount / 100.0),
                    AppId = PayOrderNotifyResponse.Data.AppId,
                    BankInfo = PayOrderNotifyResponse.Data.BankInfo,
                    Buyer = PayOrderNotifyResponse.Data.Buyer,
                    BuyerUid = PayOrderNotifyResponse.Data.BuyerUid,
                    Channel = channel,
                    OutTradeNo = PayOrderNotifyResponse.Data.OutTradeNo,
                    PayBankType = PayOrderNotifyResponse.Data.PayBankType.HasValue ? Convert.ToInt32(PayOrderNotifyResponse.Data.PayBankType) : 0,
                    SellerId = PayOrderNotifyResponse.Data.SellerId,
                    TimeEnd = PayOrderNotifyResponse.Data.TimeEnd.HasValue ? Convert.ToDateTime(PayOrderNotifyResponse.Data.TimeEnd) : DateTime.MinValue,
                    TradeState = PayOrderNotifyResponse.Data.TradeState,
                    TransactionId = PayOrderNotifyResponse.Data.TransactionId,
                    NotifyBackContent = PayOrderNotifyResponse.Data?.NotifyBackContent,
                    NotifyBackType = PayOrderNotifyResponse.Data.NotifyBackType.HasValue ? Convert.ToInt32(PayOrderNotifyResponse.Data.NotifyBackType) : 0,
                    HttpStatusCode = PayOrderNotifyResponse.Data.HttpStatusCode.HasValue ? Convert.ToInt32(PayOrderNotifyResponse.Data.HttpStatusCode) : 0,
                    NeedPayCompleted = true
                };
            }
            else if (PayOrderNotifyResponse.Data.PayState == (int)CommonPayState.Failed)
            {
                return new CommonPayNotice()
                {
                    AccountVersion = PayOrderNotifyResponse.Data.AccountVersion.HasValue ? Convert.ToInt32(PayOrderNotifyResponse.Data.AccountVersion) : 0,
                    Amount = PayOrderNotifyResponse.Data.Amount > 0 ? (decimal)(PayOrderNotifyResponse.Data.Amount / 100.0) : 0,
                    Channel = channel,
                    OutTradeNo = PayOrderNotifyResponse.Data?.OutTradeNo,
                    TradeState = PayOrderNotifyResponse.Data?.TradeState,
                    TransactionId = PayOrderNotifyResponse.Data?.TransactionId,
                    NotifyBackContent = PayOrderNotifyResponse.Data?.NotifyBackContent,
                    NotifyBackType = PayOrderNotifyResponse.Data.NotifyBackType.HasValue ? Convert.ToInt32(PayOrderNotifyResponse.Data.NotifyBackType) : 0,
                    HttpStatusCode = PayOrderNotifyResponse.Data.HttpStatusCode.HasValue ? Convert.ToInt32(PayOrderNotifyResponse.Data.HttpStatusCode) : 0,
                };
            }
            return null;
        }


        public override async Task<RefundCallbackResponse> RefundCallBack(string notify, int channel)
        {
            var notifyData = System.Text.RegularExpressions.Regex.Split(notify, "##", RegexOptions.IgnoreCase);
            var refundOrderId = notifyData[0];
            var headerJson = notifyData[1];
            var content = notifyData[2];

            Dictionary<string, string> headerList = JsonConvert.DeserializeObject<Dictionary<string, string>>(headerJson);

            var refundOrder = await _refundOrderRepository.GetAsync(refundOrderId);
            if (refundOrder == null)
                throw new Exception("未找到退款单");
            if (refundOrder.State != RefundState.Refunding)
                return new RefundCallbackResponse { Result = "success" };
            var account = await _payAccountService.GetRefundAccount<CommonPayAccount>(refundOrder.AccountId, refundOrder.Channel, refundOrder.AccountVersion);
            if (account == null)
                throw new Exception("未找到支付账户");

            var channelInfo = await payChannelRepository.GetByEnum(channel);
            var payOrder = await _payOrderRepository.GetAsync(refundOrder.PayOrderId);
            RefundCallbackRequest request = new RefundCallbackRequest()
            {
                Channel = channelInfo.ChannelLabel,
                CommonAccount = GetChannelCommonAccount(account, payOrder, refundOrder),
                HeaderList = headerList,
                MallId = refundOrder.MallId,
                RefundOrderId = refundOrder.Id,
                RequestBody = content
            };

            var refundNotifyResponse = await GetHttpResult<RefundCallbackRequest, RefundNotifyResponse>(channel, AccountRouteEventType.RefundCallback, request);

            _log.Info($"支付渠道枚举:{channel},支付回调请求结果:{JsonConvert.SerializeObject(refundNotifyResponse)}");

            if (refundNotifyResponse.Code != 1 || refundNotifyResponse.Data == null)
            {
                throw new McPayMpException(refundNotifyResponse.Message);
            }

            if (refundNotifyResponse.Data.RefundState == (int)CommonPayState.Success)
            {
                RefundNotify refundNotify = new RefundNotify()
                {
                    AppId = "",
                    Buyer = refundNotifyResponse.Data.Buyer,
                    RefundNo = refundNotifyResponse.Data.RefundTransactionId,
                    RefundAmount = refundOrder.RefundAmount,
                    TimeEnd = refundNotifyResponse.Data.RefundTime.HasValue ? Convert.ToDateTime(refundNotifyResponse.Data.RefundTime) : DateTime.MinValue,
                    TransactionId = refundNotifyResponse.Data.RefundTransactionId,
                };
                await _payProcess.RefundCompleted(refundOrder, refundNotify);
                return new RefundCallbackResponse { Result = "success" };
            }
            throw new Exception("请求处理失败");
        }

        /// <summary>
        /// 成功回调显示内容
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override string Succuess(CommonPayAccount account)
        {
            return "success";
        }

        /// <summary>
        /// 退款之前的判断逻辑
        /// </summary>
        /// <param name="account"></param>
        /// <param name="currentAccount"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        protected override bool ValidateRefundAccount(CommonPayAccount account, CommonPayAccount currentAccount, out ResponseCode code)
        {
            code = ResponseCode.Error;
            //如果账号有变更，且商户号不一致，则这笔退款单无法处理，直接作失败处理
            if (currentAccount?.Version != account.Version && currentAccount?.MerchantNo != account.MerchantNo)
            {
                code = ResponseCode.AccountChanged;
                return false;
            }
            //退款验证删除操作员密码和操作员号的验证
            return true;
        }

        /// <summary>
        /// 验证签名
        /// 本接口合并到上述接口中
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override bool ValidateSign(string notify, CommonPayAccount account)
        {
            return true;
        }

        /// <summary>
        /// 验证支付状态
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            //返回 HTTP Status Code 200，表示成功接收。否则表示未成功
            code = "httpStatus Code:200";
            msg = "支付成功";
            return true;
        }
    }
}
