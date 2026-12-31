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
using System.Text;
using RefundOrder = Mc.PayCenter.Entity.RefundOrder;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    /// <summary>
    /// 合单支付基类
    /// </summary>
    /// <typeparam name="TAccount"></typeparam>
    public abstract class ProviderBaseNew<TAccount> : IPayProvider, ICombinePayProvider where TAccount : BasePayAccount
    {
        protected readonly IMcPayProcess _payProcess;
        protected readonly IPaymentOrderRepository _payOrderRepository;
        protected readonly IPayAccountService _payAccountService;
        protected readonly IRefundOrderRepository _refundOrderRepository;
        protected readonly IOrderLogService _orderLogService;
        readonly ICallBackLogRepository _callBackLogRepository;
        protected readonly IPayOrderExtendRepository _OrderExtendRepository;
        protected readonly IAccountRouteConfigService _routeConfigService;
        protected readonly ICombineOrderRepository _combineOrderRepository;
        protected readonly ISharingOrderQueryTaskRepository _sharingOrderQueryTaskRepository;
        protected readonly IRefundOrderExtendRepository _refundOrderExtendRepository;
        readonly ISharingOrderReturnQueryTaskRepository _shareOrderReturnQueryTaskRep;
        protected readonly IPlatformAccountService _platformAccountService;
        protected readonly IFundWithdrawRepository _fundWithdrawRepository;
        protected readonly IFundWithDrawTaskRepository _fundWithDrawTaskRepository;
        protected readonly IFinishSharingOrderRepository _finishSharingOrderRepository;
        protected readonly IFinishSharingOrderTaskRepository _finishSharingOrderTaskRepository;
        protected readonly IFinishSharingOrderStatusQueryTaskRepository _finishSharingOrderStatusQueryTaskRepository;
        private readonly ISettlementClientWrap settlementClientWrap;
        private readonly ISubsidyOrderRepository subsidyOrderRepository;
        private readonly ISubsidyReturnOrderRepository subsidyReturnOrderRepository;

        private readonly IPayDepositConfigRepository _payDepositConfigRepository;

        protected readonly IShopAccountRepository _shopAccountRepository;

        protected readonly IMcPayNewProcess _payNewProcess;
        /// <summary>
        /// 商户渠道支付账号
        /// </summary>
        protected readonly IShopChannelPayAccountConfigRepository _shopChannelPayAccountConfigRep;

        //商场支付渠道管理配置
        protected readonly IShopMallPayChannelConfigRepository _shopMallPayChannelConfigRep;
        protected readonly Log _log;
        protected ProviderBaseNew(Log log, Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _payProcess = ObjectFactory.GetInstance<IMcPayProcess>(_services);
            _payNewProcess = ObjectFactory.GetInstance<IMcPayNewProcess>(_services);
            _payOrderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _payAccountService = ObjectFactory.GetInstance<IPayAccountService>(_services);
            _refundOrderRepository = ObjectFactory.GetInstance<IRefundOrderRepository>(_services);
            _sharingOrderQueryTaskRepository = ObjectFactory.GetInstance<ISharingOrderQueryTaskRepository>(_services);
            _combineOrderRepository = ObjectFactory.GetInstance<ICombineOrderRepository>(_services);
            _refundOrderExtendRepository = ObjectFactory.GetInstance<IRefundOrderExtendRepository>(_services);
            _platformAccountService = ObjectFactory.GetInstance<IPlatformAccountService>(_services);

            _orderLogService = ObjectFactory.GetInstance<IOrderLogService>(_services);
            _callBackLogRepository = ObjectFactory.GetInstance<ICallBackLogRepository>(_services);
            _OrderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _routeConfigService = ObjectFactory.GetInstance<IAccountRouteConfigService>(_services);
            _shareOrderReturnQueryTaskRep = ObjectFactory.GetInstance<ISharingOrderReturnQueryTaskRepository>(_services);
            _fundWithdrawRepository = ObjectFactory.GetInstance<IFundWithdrawRepository>(_services);
            _fundWithDrawTaskRepository = ObjectFactory.GetInstance<IFundWithDrawTaskRepository>(_services);
            _finishSharingOrderRepository = ObjectFactory.GetInstance<IFinishSharingOrderRepository>(_services);
            _finishSharingOrderTaskRepository = ObjectFactory.GetInstance<IFinishSharingOrderTaskRepository>(_services);
            _finishSharingOrderStatusQueryTaskRepository = ObjectFactory.GetInstance<IFinishSharingOrderStatusQueryTaskRepository>(_services);
            settlementClientWrap = ObjectFactory.GetInstance<ISettlementClientWrap>(_services);
            subsidyOrderRepository = ObjectFactory.GetInstance<ISubsidyOrderRepository>(_services);
            subsidyReturnOrderRepository = ObjectFactory.GetInstance<ISubsidyReturnOrderRepository>(_services);
            _payDepositConfigRepository = ObjectFactory.GetInstance<IPayDepositConfigRepository>(_services);

            _shopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);

            _shopChannelPayAccountConfigRep= ObjectFactory.GetInstance<IShopChannelPayAccountConfigRepository>(_services);
            //商场支付渠道管理配置
            _shopMallPayChannelConfigRep = ObjectFactory.GetInstance<IShopMallPayChannelConfigRepository>(_services);
            _log = log;
        }

        #region 支付相关

        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public virtual async Task OrderQuery(OrderQueryTask task)
        {
            //增长订单查询任务次数
            //await _payProcess.IncreQueryTaskCount(task);
            //取出支付单信息
            CombinePaymentOrder order = await _combineOrderRepository.GetByOrderNo(task.OrderId);
            var orderExtends = await _OrderExtendRepository.GetOrderExtendByCombineOrderId(task.OrderId);

            List<Tuple<long, long>> MchIdAndshopId = orderExtends.Select(l => new Tuple<long, long>(l.SharingExtend.MchId,0)).ToList();
            var channelPayAccounts = await _shopChannelPayAccountConfigRep.GetListByMchIdsAndChannel(orderExtends.Select(p => p.SharingExtend.MchId).ToList(), order.Channel);

            //验证任务及支付单状态，如果超出次数直接删除
            var validate = await _payNewProcess.ValidateQueryTask(task, order);
            if (!validate)
            {
                return;
            }
            if (order.PayState != PayState.Paying)
            {
                return;
            }
            var account = await this.GetAccount(order.MallId, task.Channel);
            //如果未找到支付账号（一般情况下不会出现，除非直接操作数据库删除）
            if (account == null)
            {
                //关闭支付单
                await _payNewProcess.PayOrderClosed(order);
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            order.Channel = task.Channel;
            var notify = await GetOrderQueryNotify(order, orderExtends, account, channelPayAccounts);
            if (notify != null)
            {
                notify.SPAccountId = (account as CombinePayAccount).SPAccountId;
                var notified = notify.Channel != (int)PayChannel.AliNoSec;
                notify.AccountVersion = task.AccountVersion;
                //完成支付单
                await _payNewProcess.PayCompleted(order, notify, notified);
                order.PayState = PayState.Success;
            }
        }

        protected abstract Task<PaymentNewNotify> GetOrderQueryNotify(CombinePaymentOrder order, List<PayOrderExtend> payOrderExtends, TAccount account, List<ShopChannelPayAccountConfig> channelPayAccounts);

        /// <summary>
        /// 目前支付中心合单支付不支持单订单支付，如果未来支持单订单支付，需要实现这个方法
        /// </summary>
        /// <param name="order"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<PayParams> PayParams(PaymentOrder order, string openid = "", string returnUrl = "", string appId = "", string flowId = "")
        {
            return null;
        }

        public virtual async Task<PayParams> PayParams(CombinePaymentOrder order, string openid = "", string returnUrl = "", string appId = "", int selectPlan = 0)
        {
            var account = await this.GetAccount(order.MallId, order.Channel);
            //如果未找到支付账户信息，直接报错并返回
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            order.ReturnUrl = string.IsNullOrEmpty(order.ReturnUrl) ? returnUrl : order.ReturnUrl;

            List<PayOrderExtend> orderExtends = await _OrderExtendRepository.GetOrderExtendByCombineOrderId(order.Id);

            ////将支付账号版本号传出，以便后续创建订单查询任务时使用
            //order.PayAccountVersion = account.Version;
            return await GetPayParams(order, orderExtends, account, openid, returnUrl, appId, selectPlan);
        }

        /// <summary>
        /// 目前资金平台选择放在这个地方，未来会放到支付渠道配置里面
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        public SubsidyPlatform GetSubsidyPlatform(int channel)
        {
            if (channel == (int)PayChannel.WxPayNew)
            {
                return SubsidyPlatform.WechatFundPool;
            }
            else
            {
                return SubsidyPlatform.WechatFundPool;
            }
        }

        protected abstract Task<PayParams> GetPayParams(CombinePaymentOrder order, List<PayOrderExtend> orderExtends, TAccount account, string openid, string returnUrl, string appid, int selectPlan);

        public virtual async Task<string> CallBack(string notify, int channel)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"======{channel}支付回调开始,时间:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}========");
            //sb.AppendLine($"通知信息:{notify}");
            #region 通知信息验证
            var log = new CallBackLog { Channel = channel.ToString(), Notify = notify };
            var result = await GetPayNotify(notify);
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
            var callback = result.ToPaymentNotify((int)channel);
            callback.AccountVersion = result.GetAccountVersion();
            //取出支付单
            var order = await _combineOrderRepository.GetByOrderNo(callback.OutTradeNo);
            if (order == null)
            {
                await LogStringBuilder(sb, "未找到支付单", log);
                return "fail";
            }
            //验证通知的金额
            if (order.TotalAmount != result.GetAmount())
            {
                await LogStringBuilder(sb, $"支付金额不正确,订单金额:{order.TotalAmount}元,回调金额:{result.GetAmount()}元", log);
                return "fail";
            }
            //取出支付账号信息
            var account = await this.GetAccount(order.MallId, channel);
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

            #endregion

            if (string.IsNullOrWhiteSpace(callback.SellerId))
                callback.SellerId = account.GetMchId();
            /*
            *这里一定要注意验证订单状态的顺序，一定要先验证支付单是否已支付成功，再验证是否超时或关闭。
            * 如果先验证超时或关闭，有可能出现支付单已经支付成功，但第三方重复通知时，支付单已超过了过期时间，导致订单关闭的错误处理             
            */
            if (order.PayState == PayState.Success)
            {
                //如果通知的第三方ID相同，则表示重复通知
                if (order.PaymentOrderList.Any(l => callback.SubOrders.Any(k => k.TransactionId == l.TransactionId)))
                {
                    await LogStringBuilder(sb, "重复通知，回调结束", log);
                    return Succuess(account);
                }
                //发起自动退款,先暂时关闭自动退款
                await _payNewProcess.AutoRefundOrder(order, ResponseCode.RepeatPay, account.GetAppId(), account.GetMchId(), account.Version, callback);
                await LogStringBuilder(sb, "支付单已支付，自动发起退款", log);
                return Succuess(account);
            }
            //验证是否超时支付
            if (order.PayState == PayState.Closed || (order.ExpireTime < DateTime.Now && order.ExpireTime < callback.TimeEnd))
            {
                if (order.PayState != PayState.Closed)
                {
                    await _payNewProcess.PayOrderClosed(order);
                }
                if (channel != (int)PayChannel.AliNoSec)
                {
                    await LogStringBuilder(sb, "支付单已关闭，自动发起退款", log);
                    //发起自动退款
                    await _payNewProcess.AutoRefundOrder(order, ResponseCode.PayOutOfTime, account.GetAppId(), account.GetMchId(), account.Version, callback);
                }
                return Succuess(account);
            }
            try
            {
                //支付完成处理
                await _payNewProcess.PayCompleted(order, callback);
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

        protected abstract Task<IPayNewNotify> GetPayNotify(string notify);

        protected abstract bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg);
        protected abstract bool ValidateSign(string notify, TAccount account);

        protected abstract string Succuess(TAccount account);

        #endregion

        #region 退款相关

        public async Task RefundQuery(RefundOrder order)
        {
            string _appid = string.Empty;
            var orderExtend = await _OrderExtendRepository.GetAsync(order.PayOrderId);
            if (orderExtend != null)
            {
                _appid = orderExtend.AppId;
            }

            //取出退款账号
            var returnOrderExtend = await _refundOrderExtendRepository.GetRefundOrderExtend(order.Id, order.MallId);

            var currentAccount = await this.GetAccount(order.MallId, order.Channel) as TAccount;
            var shopAccount = await _shopAccountRepository.GetAccountByShopId(orderExtend.SharingExtend.MchId, 0);
            await DoRefundQuery(order, returnOrderExtend, currentAccount, shopAccount);
        }

        protected abstract Task DoRefundQuery(RefundOrder order, RefundOrderExtend orderExtend, TAccount account, ShopAccount shopAccount);

        public async Task<bool> DoOrderRefund(RefundOrder order)
        {
            //获取应用支付配置
            var configId = $"{order.MallId}_{order.PayTarget}";
            var routeConfig = await _routeConfigService.GetAccountRouteConfig(configId);
            //判断该应用是否支持退款
            if (routeConfig != null && routeConfig.AllowRefund != null && routeConfig.AllowRefund == false)
            {
                await _payProcess.RefundFailed(order, ResponseCode.RefundIsNotAllowed);
                return true;
            }
            string _appid = string.Empty;
            //查询是否存在需要特殊标记的appid
            var orderExtend = await _OrderExtendRepository.GetAsync(order.PayOrderId);
            if (orderExtend != null)
            {
                _appid = orderExtend.AppId;
            }
            var currentAccount = await this.GetAccount(order.MallId, order.Channel) as TAccount;
            var shopAccount = await _shopAccountRepository.GetAccountByShopId(orderExtend.SharingExtend.MchId, 0);
            //获取支付订单
            var payOrder = await _payOrderRepository.GetAsync(order.PayOrderId);
            //退款校验
            var refundVerificateResult = await CanRefund(order, payOrder, orderExtend, shopAccount);
            if (!refundVerificateResult.CanRefund)
            {
                await _payProcess.RefundFailed(order, refundVerificateResult.Code);
                return true;
            }

            var result = await DoRefund(order, currentAccount, shopAccount);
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

        public virtual Task<RefundCallbackResponse> RefundCallBack(string notify, int channel)
        {
            throw new NotImplementedException();
        }


        protected abstract Task<RefundCreateResult> DoRefund(RefundOrder order, TAccount account, ShopAccount shopAccount);
        protected abstract bool ValidateRefundAccount(TAccount account, TAccount currentAccount, out ResponseCode code);

        /// <summary>
        /// 退款校验
        /// </summary>
        /// <param name="order"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        protected abstract Task<RefundVerificateResult> CanRefund(RefundOrder order, PaymentOrder payOrder,PayOrderExtend payOrderExtend, ShopAccount shopAccount);


        /// <summary>
        /// 添加退款相关任务
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        public virtual async Task CreateRefundRelevantTask(RefundOrder refundOrder)
        {
            await _payProcess.CreateRefundTask(refundOrder.Id);
        }



        #endregion

        /// <summary>
        /// 拿去支付账号
        /// </summary>
        /// <param name="MallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<TAccount> GetAccount(long mallId, int channel, long platformId = 0)
        {
            return await _platformAccountService.GetPlatfromAccount<TAccount>(mallId, channel, platformId);
        }

        protected async Task LogStringBuilder(StringBuilder sb, string msg, CallBackLog log)
        {
            sb.AppendLine(msg);
            log.LogString = sb.ToString();
            _log.Info(sb.ToString());
            //todo save mongolog
            await _callBackLogRepository.InsertAsync(log);
        }

        public Task<PayCallbackResponse> CallBackCommon(string notify, int channel)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 支付通知
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task<PayNotifyResponse> OrderPayNotify(AppNotifyTaskModel task)
        {
            return await _payNewProcess.PayNotifyApp(task);
        }
    }
}
