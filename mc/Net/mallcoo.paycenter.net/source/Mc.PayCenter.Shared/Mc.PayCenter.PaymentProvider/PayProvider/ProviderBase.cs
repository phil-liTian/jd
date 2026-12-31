using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Logs;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Cache;
using System.Text;
using RefundOrder = Mc.PayCenter.Entity.RefundOrder;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    public abstract class ProviderBase<TAccount> : IPayProvider where TAccount : BasePayAccount
    {
        protected readonly IMcPayProcess _payProcess;
        protected readonly IPaymentOrderRepository _payOrderRepository;
        protected readonly IPayAccountService _payAccountService;
        protected readonly IAppAccountRepository _appAccountRepository;
        protected readonly IRefundOrderRepository _refundOrderRepository;
        protected readonly IOrderLogService _orderLogService;
        readonly ICallBackLogRepository _callBackLogRepository;
        protected readonly IPayOrderExtendRepository _OrderExtendRepository;
        protected readonly IAccountRouteConfigService _routeConfigService;
        protected readonly Log _log;

        protected readonly IGoodsTagConfigRepository _goodsTagConfigRep;
        protected readonly IGoodsTagBindUserInfoRepository _goodsTagBindUserInfoRep;
        //redis相关
        protected static IDistributedCache distributedCache = SingleInstance<RedisDistributedCache>.Instance;

        protected ProviderBase(Log log, Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _payProcess = ObjectFactory.GetInstance<IMcPayProcess>(_services);
            _payOrderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _payAccountService = ObjectFactory.GetInstance<IPayAccountService>(_services);
            _appAccountRepository = ObjectFactory.GetInstance<IAppAccountRepository>(_services);
            _refundOrderRepository = ObjectFactory.GetInstance<IRefundOrderRepository>(_services);
            _orderLogService = ObjectFactory.GetInstance<IOrderLogService>(_services);
            _callBackLogRepository = ObjectFactory.GetInstance<ICallBackLogRepository>(_services);
            _OrderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _routeConfigService = ObjectFactory.GetInstance<IAccountRouteConfigService>(_services);
            _log = log;
            _goodsTagConfigRep = ObjectFactory.GetInstance<IGoodsTagConfigRepository>(_services);
            _goodsTagBindUserInfoRep = ObjectFactory.GetInstance<IGoodsTagBindUserInfoRepository>(_services);
        }

        public virtual async Task OrderQuery(OrderQueryTask task)
        {
            //增长订单查询任务次数
            //await _payProcess.IncreQueryTaskCount(task);
            //取出支付单信息
            var order = await _payOrderRepository.GetAsync(task.OrderId);
            //验证任务及支付单状态，如果超出次数直接删除
            var validate = await _payProcess.ValidateQueryTask(task, order);
            if (!validate)
                return;
            if (order.PayState != PayState.Paying)
                return;
            var account = await _payAccountService.GetRefundAccount<TAccount>(order.AccountId, task.Channel, task.AccountVersion, task?.AppId);
            //如果未找到支付账号（一般情况下不会出现，除非直接操作数据库删除）
            if (account == null)
            {
                //关闭支付单
                await _payProcess.PayOrderClosed(order);
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            order.Channel = task.Channel;
            var notify = await GetOrderQueryNotify(order, account);
            if (notify != null)
            {
                var notified = notify.Channel != (int)PayChannel.AliNoSec;
                //notify.SellerId = account.GetAppId();
                notify.AccountVersion = task.AccountVersion;
                //完成支付单
                await _payProcess.PayCompleted(order, notify, notified);
                order.PayState = PayState.Success;
            }
        }

        protected abstract Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, TAccount account);

        /// <summary>
        /// 预下单接口
        /// </summary>
        /// <param name="order"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<PayParams> PayParams(PaymentOrder order, string openid = "", string returnUrl = "", string appId = "", string flowId = "")
        {
            //取出支付账户
            var account = await _payAccountService.GetPayAccount<TAccount>(order.AccountId, order.Channel, appId);
            //如果未找到支付账户信息，直接报错并返回
            if (account == null)
                throw new McPayException(ResponseCode.PayAccountNotFound);
            if (string.IsNullOrEmpty(order.ReturnUrl))
                order.ReturnUrl = returnUrl;
            //将支付账号版本号传出，以便后续创建订单查询任务时使用
            order.PayAccountVersion = account.Version;
            return await GetPayParams(order, account, openid, returnUrl, flowId);
        }

        protected abstract Task<PayParams> GetPayParams(PaymentOrder order, TAccount account, string openid, string returnUrl, string flowId);

        public async Task RefundQuery(RefundOrder order)
        {
            string _appid = string.Empty;
            //查询是否存在需要特殊标记的appid,由从orderExtend.AppId获取改为 RefundOrder的AppId字段
            if (!string.IsNullOrEmpty(order.AppId))
            {
                _appid = order.AppId;
            }
            //取出退款账号
            var account = await _payAccountService.GetRefundAccount<TAccount>(order.AccountId, order.Channel, order.AccountVersion, _appid);
            if (account == null)
            {
                //如果未找到退款账号，直接失败（正常状态下不可能出现）
                await _payProcess.RefundFailed(order, ResponseCode.PayAccountNotFound);
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }

            //取当前的支付账号,退款查询的时候，使用最新的账号，相关证书也同样使用新的
            var currentAccount = await _payAccountService.GetCurrentRefundAccount<TAccount>(order.AccountId, order.Channel, _appid);
            ResponseCode code;
            if (!ValidateRefundAccount(account, currentAccount, out code))
            {
                await _payProcess.RefundFailed(order, code);
            }

            await DoRefundQuery(order, currentAccount);
        }

        protected abstract Task DoRefundQuery(RefundOrder order, TAccount account);

        public virtual async Task<string> CallBack(string notify, int channel)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"======{channel}支付回调开始,时间:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}========");
            //sb.AppendLine($"通知信息:{notify}");
            var log = new CallBackLog { Channel = channel.ToString(), Notify = notify };
            var result = GetPayNotify(notify, channel);
            //验证通知信息
            if (result == null)
            {
                await LogStringBuilder(sb, "通知类型不正确", log);
                throw new Exception("通知类型不正确");
            }

            sb.AppendLine($"交易单号：{result.GetOutTradeNo()}");
            log.OrderNo = result.GetOutTradeNo();
            //验证通知状态
            string code, msg;
            if (!ValidateTradeStatus(result, out code, out msg))
            {
                await LogStringBuilder(sb, $"交易状态不正确，业务码（resultcode):{code},返回码：{msg}", log);
                return "fail";
            }
            var callback = result.ToPaymentNotify(channel);
            callback.AccountVersion = result.GetAccountVersion();
            return await CallBackHandle(notify, callback, result, channel, log);
        }

        /// <summary>
        /// 通用支付回调
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<PayCallbackResponse> CallBackCommon(string notify, int channel)
        {
            PayCallbackResponse callbackResponse = new PayCallbackResponse()
            {
                NotifyBackContent = "fail",
                NotifyBackType = (int)NotifyBackType.Text
            };

            var sb = new StringBuilder();
            sb.AppendLine($"======{channel}支付回调开始,时间:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}========");
            var log = new CallBackLog { Channel = channel.ToString(), Notify = notify };
            var result = GetPayNotify(notify, channel);
            //验证通知信息
            if (result == null)
            {
                await LogStringBuilder(sb, "通知类型不正确", log);
                throw new Exception("通知类型不正确");
            }
            sb.AppendLine($"交易单号：{result.GetOutTradeNo()}");
            log.OrderNo = result.GetOutTradeNo();
            //验证通知状态
            string code, msg;
            if (!ValidateTradeStatus(result, out code, out msg))
            {
                await LogStringBuilder(sb, $"交易状态不正确，业务码（resultcode):{code},返回码：{msg}", log);
                //return "fail";
                return callbackResponse;
            }
            var callback = result.ToPaymentNotify(channel);
            callbackResponse.NotifyBackType = callback.NotifyBackType;
            //拦截,判断是否需要支付完成处理
            if (!callback.NeedPayCompleted)
            {
                callbackResponse.NotifyBackContent = callback.NotifyBackContent;
                callbackResponse.HttpStatusCode = callback.HttpStatusCode;
                return callbackResponse;
            }
            //支付回调处理结果
            var handleResult = await CallBackHandle(notify, callback, result, channel, log);
            if ("success" != handleResult)
            {
                return callbackResponse;
            }
            callbackResponse.NotifyBackContent = callback.NotifyBackContent;
            callbackResponse.HttpStatusCode = callback.HttpStatusCode;
            return callbackResponse;
        }

        /// <summary>
        /// 支付回调处理
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="callback"></param>
        /// <param name="result"></param>
        /// <param name="channel"></param>
        /// <param name="sb"></param>
        /// <param name="log"></param>
        /// <returns></returns>
        private async Task<string> CallBackHandle(string notify, PaymentNotify callback, IPayNotify result, int channel, CallBackLog log)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"======{channel}支付回调开始,时间:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}========");

            //取出支付单
            var order = await _payOrderRepository.GetAsync(callback.OutTradeNo);
            if (order == null)
            {
                await LogStringBuilder(sb, "未找到支付单", log);
                return "fail";
            }
            //验证通知的金额
            if (order.Amount != result.GetAmount())
            {
                await LogStringBuilder(sb, $"支付金额不正确,订单金额:{order.Amount}元,回调金额:{result.GetAmount()}元", log);
                return "fail";
            }
            //取出支付账号信息
            var account = await _payAccountService.GetPayAccountByVersion<TAccount>(order.AccountId, channel, callback.AccountVersion, callback.AppId);
            if (account == null)
            {
                await LogStringBuilder(sb, "未找到支付账号", log);
                return "fail";
            }

            //配合测试压测团购和支付中心，把商场10008的验签取消，完成调用接口，让一个订单完成支付
            if (order.MallId != 10008)
            {
                //验证签名
                if (!ValidateSign(notify, account))
                {
                    await LogStringBuilder(sb, "验证签名失败", log);
                    return "fail";
                }
            }

            if (string.IsNullOrWhiteSpace(callback.SellerId))
                callback.SellerId = account.GetMchId();
            /*
            *这里一定要注意验证订单状态的顺序，一定要先验证支付单是否已支付成功，再验证是否超时或关闭。
            * 如果先验证超时或关闭，有可能出现支付单已经支付成功，但第三方重复通知时，支付单已超过了过期时间，导致订单关闭的错误处理             
            */
            if (order.PayState == PayState.Success)
            {
                //如果通知的第三方ID相同，则表示重复通知，直接返回
                if (order.TransactionId == callback.TransactionId)
                {
                    await LogStringBuilder(sb, "重复通知，回调结束", log);
                    return Succuess(account);
                }
                //发起自动退款
                await _payProcess.AutoRefundOrder(order, ResponseCode.RepeatPay, account.GetAppId(), account.GetMchId(), account.Version, callback);
                await LogStringBuilder(sb, "支付单已支付，自动发起退款", log);
                return Succuess(account);
            }
            //验证是否超时支付
            if (order.PayState == PayState.Closed || (order.ExpireTime < DateTime.Now && order.ExpireTime < callback.TimeEnd))
            {
                if (order.PayState != PayState.Closed)
                    await _payProcess.PayOrderClosed(order);
                if (channel != (int)PayChannel.AliNoSec)
                {
                    await LogStringBuilder(sb, "支付单已关闭，自动发起退款", log);
                    //发起自动退款
                    await _payProcess.AutoRefundOrder(order, ResponseCode.PayOutOfTime, account.GetAppId(), account.GetMchId(), account.Version, callback);
                }
                return Succuess(account);
            }
            try
            {
                //支付完成处理
                await _payProcess.PayCompleted(order, callback);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                await LogStringBuilder(sb, $"========={channel}支付回调失败============={ex}", log);
                return "fail";
            }
            await LogStringBuilder(sb, $"========={channel}支付回调结束=============", log);
            return Succuess(account);
        }

        protected abstract IPayNotify GetPayNotify(string notify, int channel);
        protected abstract bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg);
        protected abstract bool ValidateSign(string notify, TAccount account);

        protected abstract string Succuess(TAccount account);

        public async Task<bool> DoOrderRefund(RefundOrder order)
        {
            string _appid = string.Empty;
            //查询是否存在需要特殊标记的appid,由从orderExtend.AppId获取改为 RefundOrder的AppId字段
            if (!string.IsNullOrEmpty(order.AppId))
            {
                _appid = order.AppId;
            }
            var orderExtend = await _OrderExtendRepository.GetAsync(order.PayOrderId);
            var paramers = orderExtend?.RouteParams ?? new Dictionary<string, string>();

            var payTarget = order.PayTarget;
            // 通联分账业务，则根据“通联支付”这一应用来查找商场应用支付配置
            if (order.SharingChannel == PayChannel.AllInSharing)
            {
                var allInSharingApp = await _appAccountRepository.GetAppAccountByNameAsync("通联支付");
                if (allInSharingApp == null)
                {
                    await _payProcess.RefundFailed(order, ResponseCode.PayAppNotFound);
                    return true;
                }
                payTarget = allInSharingApp.ID;
            }

            //判断该应用是否支持退款
            var configResponse = await _payAccountService.GetAccountRouteConfig(order.AccountId, order.MallId, payTarget, paramers);
            if (configResponse != null && configResponse.Flag && configResponse.Conifg != null && configResponse.Conifg.AllowRefund == false)
            {
                await _payProcess.RefundFailed(order, ResponseCode.RefundIsNotAllowed);
                return true;
            }
            //取退款账号
            var account = await _payAccountService.GetRefundAccount<TAccount>(order.AccountId, order.Channel, order.AccountVersion, _appid);
            //如果未找到，则直接作退款失败处理
            if (account == null)
            {
                await _payProcess.RefundFailed(order, ResponseCode.RefundAccountNotFound);
                return true;
            }
            //取当前的支付账号
            var currentAccount = await _payAccountService.GetCurrentRefundAccount<TAccount>(order.AccountId, order.Channel, _appid);
            ResponseCode code;
            if (!ValidateRefundAccount(account, currentAccount, out code))
            {
                await _payProcess.RefundFailed(order, code);
                return true;
            }

            RefundCreateResult result = null;
            if (order.SharingChannel == PayChannel.AllInSharing)
            {
                // 在通联分账模式下，复制临时退款单，用于提交退款请求时组装各参数，需要用到原始支付单号，因此把支付单id设为通联主支付订单id，支付单总金额设为通联主订单金额（有些渠道会校验支付原始总金额）
                var mainPayOrder = await _payOrderRepository.GetAsync(order.MainPayOrderId);
                if (mainPayOrder == null)
                {
                    await _payProcess.RefundFailed(order, ResponseCode.RefundOrderNotFound);
                    return true;
                }
                var tmpOrder = ConvertTo(order);
                tmpOrder.PayOrderId = tmpOrder.MainPayOrderId;
                tmpOrder.OrderAmount = mainPayOrder.Amount;
                result = await DoRefund(tmpOrder, currentAccount);
            }
            else
            {
                result = await DoRefund(order, currentAccount);
            }

            switch (result.State)
            {
                case ResultState.Watting:
                    return false;
                case ResultState.Failed:
                    await _payProcess.RefundFailed(order, result.ErrCode, result.ErrMsg);
                    return true;
                case ResultState.Success:
                    //将退款账户的相关信息写入退款单，并将退款单状态改为退款中
                    order.AppId = currentAccount.GetAppId();
                    order.State = RefundState.Refunding;
                    order.MchId = currentAccount.GetMchId();
                    order.UpdateTime = DateTime.Now;
                    order.RefundTransactionId = result.TransactionId;
                    await _refundOrderRepository.UpdateAsync(order);
                    await _orderLogService.AddRefundProcessLog(order);
                    //立即发起一次查询，以便及时得到响应
                    //await RefundQuery(order);
                    //如果退款并非即时到账，则需要创建退款查询任务，主动定时查询退款状态
                    await _payProcess.CreateRefundQueryTask(order.Id);
                    return true;
            }
            return false;
        }

        private TIn ConvertTo<TIn>(TIn model)
        {
            return Newtonsoft.Json.JsonConvert.DeserializeObject<TIn>(Newtonsoft.Json.JsonConvert.SerializeObject(model));
        }

        protected abstract Task<RefundCreateResult> DoRefund(RefundOrder order, TAccount account);
        protected abstract bool ValidateRefundAccount(TAccount account, TAccount currentAccount, out ResponseCode code);
        public virtual Task<RefundCallbackResponse> RefundCallBack(string notify, int channel)
        {
            throw new NotImplementedException();
        }
        protected async Task LogStringBuilder(StringBuilder sb, string msg, CallBackLog log)
        {
            sb.AppendLine(msg);
            log.LogString = sb.ToString();
            _log.Info(sb.ToString());
            //todo save mongolog
            await _callBackLogRepository.InsertAsync(log);
        }

        /// <summary>
        /// 支付通知
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task<PayNotifyResponse> OrderPayNotify(AppNotifyTaskModel task)
        {
            return await _payProcess.PayNotifyApp(task);
        }
    }
}
