using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Data.MongoRepositorys.Sharing;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.Sharing;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol.EventHandle;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.MQ;
using Org.BouncyCastle.Asn1.Ocsp;
using StackExchange.Redis;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.PayCenter.PaymentProvider.SharingProfitProvider
{
    /// <summary>
    /// 合单分账基础实现
    /// </summary>
    /// <typeparam name="TAccount"></typeparam>
    public abstract class BaseCombineSharingProfitProvider<TAccount> : ICombineSharingProfitProvider where TAccount : BasePayAccount
    {
        protected readonly IPlatformAccountService _platformAccountService;

        protected readonly ISubsidyCombineOrderTaskRepository _subsidyCombineOrderTaskRepository;
        protected readonly IPayOrderExtendRepository _orderExtendRepository;
        protected readonly ISubsidyOrderTaskRepository _subsidyOrderTaskRepository;
        protected readonly ISubsidyOrderRepository _subsidyOrderRepository;
        protected readonly ICombineOrderRepository _combineOrderRepository;
        protected readonly ICacheService _cacheService;
        protected readonly IAppAccountService _accountService;
        protected readonly IPaymentOrderRepository _paymentOrderRepository;

        protected readonly ISharingProfitBaseOrderRepository _sharingProfitBaseOrderRep;

        protected readonly ISharingProfitOrderRepository _sharingProfitOrderRep;
        protected readonly IShopAccountRepository _ShopAccountRepository;

        protected readonly ISharingProfitOrderTaskRepository _sharingProfitOrderTaskRep;

        protected readonly IShopChannelPayAccountConfigRepository _shopChannelPayAccountConfigRep;
        protected readonly ISharingProfitFlowRepository _sharingProfitFlowRep;
        protected readonly ISharingProfitOrderQueryTaskRepository _shareProfitOrderQueryTaskRep;

        protected readonly ISharingProfitFinishCheckTaskRepository _sharingProfitFinishCheckTaskRep;
        protected readonly IRefundOrderRepository _refundOrderrepository;
        protected readonly IRefundOrderExtendRepository refundOrderExtendRepository;
        protected readonly ISharingProfitReturnOrderRepository _sharingProfitReturnOrderRepository;
        protected readonly ISharingProfitReturnQueryTaskRepository _sharingProfitReturnQueryTaskRep;
        //分账回退任务
        protected readonly ISharingProfitReturnTaskRepository _sharingProfitReturnTaskRep;
        //商场支付渠道管理配置
        protected readonly IShopMallPayChannelConfigRepository _shopMallPayChannelConfigRep;
        //完结分账相关
        protected readonly IFinishSharingOrderRepository _finishSharingOrderRepository;
        protected readonly IFinishSharingOrderStatusQueryTaskRepository _finishSharingOrderStatusQueryTaskRepository;

        //完结分账处理任务
        private readonly IFinishSharingHandleTaskRepository _finishSharingHandleTaskRep;
        //退款任务仓储
        protected readonly IRefundTaskRepository _refundTaskRepository;
        //分账接收方支付账号
        protected readonly ISharingReceiverPayAccountRepository _sharingReceiverPayAccountRep;


        //出境单
        private readonly IFundOverseaPayOrderRepository _fundOverseaPayOrderRep;
        //出境单填充任务
        private readonly IFundOverseaPayOrderFillTaskRepository _fundOverseaPayOrderFillTaskRep;

        protected readonly IMcPayProcess _process;
        protected readonly ISharingCombineProfitOrderRepository sharingCombineProfitOrderRepository;
        protected readonly Log _log;
        protected readonly ISharingCompleteNotifyTaskRepository sharingCompleteNotifyTaskRepository;
        protected readonly ISharingCombineCheckOrderTaskRepository sharingCombineCheckOrderTaskRep;
        protected readonly IAutoFinishSharingCombineOrderTaskRepository autoFinishSharingCombineOrderTaskRepository;
        protected readonly IHttpLogService _httpLogService;

        public BaseCombineSharingProfitProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _log = new Log(GetType().Name);
            _subsidyCombineOrderTaskRepository = ObjectFactory.GetInstance<ISubsidyCombineOrderTaskRepository>(_services);
            _orderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _subsidyOrderTaskRepository = ObjectFactory.GetInstance<ISubsidyOrderTaskRepository>(_services);
            _subsidyOrderRepository = ObjectFactory.GetInstance<ISubsidyOrderRepository>(_services);
            _combineOrderRepository = ObjectFactory.GetInstance<ICombineOrderRepository>(_services);
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            _accountService = ObjectFactory.GetInstance<IAppAccountService>(_services);
            _paymentOrderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _sharingProfitBaseOrderRep = ObjectFactory.GetInstance<ISharingProfitBaseOrderRepository>(_services);
            _sharingProfitOrderRep = ObjectFactory.GetInstance<ISharingProfitOrderRepository>(_services);
            _ShopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);
            _sharingProfitOrderTaskRep = ObjectFactory.GetInstance<ISharingProfitOrderTaskRepository>(_services);
            _shopChannelPayAccountConfigRep = ObjectFactory.GetInstance<IShopChannelPayAccountConfigRepository>(_services);
            _sharingProfitFlowRep = ObjectFactory.GetInstance<ISharingProfitFlowRepository>(_services);
            _shareProfitOrderQueryTaskRep = ObjectFactory.GetInstance<ISharingProfitOrderQueryTaskRepository>(_services);

            _sharingProfitFinishCheckTaskRep = ObjectFactory.GetInstance<ISharingProfitFinishCheckTaskRepository>(_services);
            _refundOrderrepository = ObjectFactory.GetInstance<IRefundOrderRepository>(_services);
            refundOrderExtendRepository = ObjectFactory.GetInstance<IRefundOrderExtendRepository>(_services);
            //分账回退订单
            _sharingProfitReturnOrderRepository = ObjectFactory.GetInstance<ISharingProfitReturnOrderRepository>(_services);
            //分账回退查询
            _sharingProfitReturnQueryTaskRep = ObjectFactory.GetInstance<ISharingProfitReturnQueryTaskRepository>(_services);
            //分账回退任务
            _sharingProfitReturnTaskRep = ObjectFactory.GetInstance<ISharingProfitReturnTaskRepository>(_services);
            //商场支付渠道管理配置
            _shopMallPayChannelConfigRep = ObjectFactory.GetInstance<IShopMallPayChannelConfigRepository>(_services);

            _platformAccountService = ObjectFactory.GetInstance<IPlatformAccountService>(_services);
            //完结分账相关
            _finishSharingOrderRepository = ObjectFactory.GetInstance<IFinishSharingOrderRepository>(_services);
            _finishSharingOrderStatusQueryTaskRepository = ObjectFactory.GetInstance<IFinishSharingOrderStatusQueryTaskRepository>(_services);

            _refundTaskRepository = ObjectFactory.GetInstance<IRefundTaskRepository>(_services);

            _process = ObjectFactory.GetInstance<IMcPayProcess>(_services);
            _sharingReceiverPayAccountRep = ObjectFactory.GetInstance<ISharingReceiverPayAccountRepository>(_services);

            _fundOverseaPayOrderRep = ObjectFactory.GetInstance<IFundOverseaPayOrderRepository>(_services);
            //完结分账处理任务
            _finishSharingHandleTaskRep = ObjectFactory.GetInstance<IFinishSharingHandleTaskRepository>(_services);
            //出境单填充任务
            _fundOverseaPayOrderFillTaskRep = ObjectFactory.GetInstance<IFundOverseaPayOrderFillTaskRepository>(_services);
            sharingCombineProfitOrderRepository = ObjectFactory.GetInstance<ISharingCombineProfitOrderRepository>(_services);
            sharingCompleteNotifyTaskRepository = ObjectFactory.GetInstance<ISharingCompleteNotifyTaskRepository>(_services);
            sharingCombineCheckOrderTaskRep = ObjectFactory.GetInstance<ISharingCombineCheckOrderTaskRepository>(_services);
            autoFinishSharingCombineOrderTaskRepository = ObjectFactory.GetInstance<IAutoFinishSharingCombineOrderTaskRepository>(_services);
            _httpLogService = ObjectFactory.GetInstance<IHttpLogService>(_services);
        }

        public async Task<TAccount> GetAccount(long mallId, int channel, long platformId = 0)
        {
            return await _platformAccountService.GetPlatfromAccount<TAccount>(mallId, channel, platformId);
        }
        /// <summary>
        /// 创建分帐单
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task<CommonRspResult> CreateSharingProfitOrderInfo(SharingCombineOrderTask task)
        {
            //先查询所有的支付单信息
            var orderExtends = await _orderExtendRepository.GetOrderExtendByCombineOrderId(task.ID);
            //获取合单
            var combineOrder = await _combineOrderRepository.GetByOrderNo(task.ID);
            return await CreateSharingProfitOrderInfo(orderExtends, combineOrder);
        }
        /// <summary>
        /// 创建分账单相关信息
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="account"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        public abstract Task<CommonRspResult> CreateSharingProfitOrderInfo(List<PayOrderExtend> orderExtends, CombinePaymentOrder combineOrder);

        /// <summary>
        /// 检查分帐单
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task<CommonRspResult> CheckSharingProfitOrderInfo(SharingCombineCheckOrderTask task)
        {
            //先查询支付单信息
            var orderExtend = await _orderExtendRepository.GetOrderExtendByOrderId(task.PaymentOrderId);
            if (orderExtend == null || orderExtend.SharingExtend == null)
            {
                return new CommonRspResult { IsSuccess = true, Message = "不需要分账" };
            }
            if (!orderExtend.SharingExtend.CanBeginSharing)
            {
                string errMsg = String.Format("订单:{0}未补差完成或分账基础单未完成准备。", orderExtend.ID);
                return new CommonRspResult { IsSuccess = false, Message = errMsg };
            }

            //获取分账单
            var sharingOrder = await _sharingProfitOrderRep.GetAsync(task.SharingOrderId);
            //检查分账单状态
            if (sharingOrder.Locked)
            {
                return new CommonRspResult { IsSuccess = false, Message = "订单正在退款中, 暂时无法进行分账" };
            }
            if (sharingOrder.ShareCheckStatus != SharingCheckStatus.Wait)
            {
                return new CommonRspResult { IsSuccess = false, Message = "分账检查状态错误" };
            }
            if (sharingOrder.ShareStatus != SharingProfitStatus.WaitShare && sharingOrder.ShareStatus != SharingProfitStatus.Failed && sharingOrder.ShareStatus != SharingProfitStatus.AutoRetry)
            {
                return new CommonRspResult { IsSuccess = true, Message = "分账状态错误" };
            }
            if (sharingOrder.RefundableAmonut < 0)
            {
                return new CommonRspResult { IsSuccess = true, Message = "分账金额不能小于零" };
            }
            //判断是否抽佣分账，需要先完成收款分账
            if (sharingOrder.ShareType == ProfitShareType.Commission)
            {
                List<SharingProfitOrder> sharingProfitOrders = await _sharingProfitOrderRep.GetByPayOrderIdAndType(sharingOrder.PayOrderId, ProfitShareType.ShopPayment);
                bool shopPaymnetNotFinsh = sharingProfitOrders.Any(order => order.ShareStatus != SharingProfitStatus.Finished);
                if (shopPaymnetNotFinsh)
                {
                    return new CommonRspResult { IsSuccess = false, Message = "完成收款分账后，开始抽佣分账" };
                }
            }
            //资金解冻
            if (orderExtend.SharingExtend.NeedFreeze)
            {
                if (sharingOrder.ShareType == ProfitShareType.Commission && !orderExtend.SharingExtend.CommissionUnFreeze)
                {
                    return new CommonRspResult { IsSuccess = false, Message = "抽佣资金已冻结，请完成解冻后，系统自动重试" };
                }
                if (sharingOrder.ShareType == ProfitShareType.ShopPayment && !orderExtend.SharingExtend.ShopPaymentUnFreeze)
                {
                    return new CommonRspResult { IsSuccess = false, Message = "收款资金已冻结，请完成解冻后，系统自动重试" };
                }
            }
            return await CheckSharingProfitOrderInfo(orderExtend, sharingOrder);
        }

        /// <summary>
        /// 检查分账单相关信息
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="account"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        public abstract Task<CommonRspResult> CheckSharingProfitOrderInfo(PayOrderExtend orderExtend, SharingProfitOrder sharingOrder);

        /// <summary>
        /// 创建分账回退订单
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        public async Task<CommonRspResult> CreateCombineSharingReturnOrderInfo(RefundOrder refundOrder)
        {
            //先查询所有的分账订单
            var shareOrders = await _sharingProfitOrderRep.GetOrdersByPayOrderId(refundOrder.PayOrderId);

            //首先判断当前退款订单是否需要分账
            var refundOrderExtend = await refundOrderExtendRepository.GetRefundOrderExtend(refundOrder.Id, refundOrder.MallId);

            //支付订单
            var payOrder = await _paymentOrderRepository.GetAsync(refundOrder.PayOrderId);
            //获取已创建分账回退单
            var createdShareOrders = await _sharingProfitReturnOrderRepository.GetOrdersByPayOrderId(refundOrder.PayOrderId);

            return await CreateSharingProfitReturnOrderInfo(refundOrder, refundOrderExtend, payOrder, shareOrders, createdShareOrders);
        }


        /// <summary>
        /// 创建分帐回退单
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <param name="refundOrderExtend"></param>
        /// <param name="payOrder"></param>
        /// <param name="shareOrders"></param>
        /// <param name="sharingReturnedOrders"></param>
        /// <returns></returns>
        public abstract Task<CommonRspResult> CreateSharingProfitReturnOrderInfo(RefundOrder refundOrder, RefundOrderExtend refundOrderExtend, PaymentOrder payOrder, List<SharingProfitOrder> shareOrders, List<SharingProfitReturnOrder> sharingReturnedOrders = null);


        #region 执行分账

        /// <summary>
        /// 执行合并分账
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<bool> CombineOrderSharingProfitExcute(SharingProfitOrderTask task)
        {
            var shareCombineOrder = await sharingCombineProfitOrderRepository.FindCombineOrderById(task.SharingOrderId);
            if (shareCombineOrder == null || (shareCombineOrder.ShareStatus != SharingProfitStatus.WaitShare && shareCombineOrder.ShareStatus != SharingProfitStatus.Failed && shareCombineOrder.ShareStatus != SharingProfitStatus.AutoRetry))
            {
                task.IncreCount();
                task.ErrMsg = "分账状态错误";
                await _sharingProfitOrderTaskRep.InsertOrUpdateAsync(task);
                return true;
            }

            //相同收款方 遵守当天所有收款分账先完成后，再开始抽佣分账
            if (shareCombineOrder.ShareType == ProfitShareType.Commission)
            {
                string shopPaymentId = ReplaceAfterFourthUnderscore(shareCombineOrder.ID, ProfitShareType.ShopPayment);
                var shopPaymentCombineOrder = await sharingCombineProfitOrderRepository.FindCombineOrderById(shopPaymentId);
                if (shopPaymentCombineOrder != null && shopPaymentCombineOrder.ShareStatus != SharingProfitStatus.Finished)
                {
                    task.IncreCount();
                    task.ErrMsg = "完成收款分账后，开始抽佣分账";
                    await _sharingProfitOrderTaskRep.InsertOrUpdateAsync(task);
                    return false;
                }
            }

            var shopAccount = await _ShopAccountRepository.GetShopAccountById(shareCombineOrder.MchId);
            if (shopAccount == null)
            {
                throw new McPayException(ResponseCode.ShopPayAccountIsNotExist);
            }
            var account = await this.GetAccount(shareCombineOrder.MallId, (int)shareCombineOrder.SharingChannel) as TAccount;
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }

            //金额对账
            long totalSharingAmount = 0;
            int pageSize = 1000;
            var totalCount = await _sharingProfitOrderRep.CountAsync(X => X.CombineSharingOrderId == shareCombineOrder.ID && X.ShareType == shareCombineOrder.ShareType
            && (X.ShareStatus == SharingProfitStatus.WaitShare || X.ShareStatus == SharingProfitStatus.Failed || X.ShareStatus == SharingProfitStatus.AutoRetry));
            for (int pageIndex = 0; pageIndex < totalCount / pageSize + 1; pageIndex++)
            {
                var sharingOrders = await _sharingProfitOrderRep.GetPageByCombineOrderId(pageIndex, pageSize, shareCombineOrder.ID, shareCombineOrder.ShareType);
                if (sharingOrders == null || !sharingOrders.Any())
                {
                    break;
                }
                totalSharingAmount = totalSharingAmount + sharingOrders.Select(t => t.RefundableAmonut).Sum();
            }
            if (totalSharingAmount - shareCombineOrder.RefundableAmonut != 0)
            {
                _log.Error($"分账对账金额不一致：待分账金额{shareCombineOrder.RefundableAmonut}，汇总分账金额{totalSharingAmount},分账合单号{shareCombineOrder.ID}");
                shareCombineOrder.ErrMsg = "分账对账金额不一致";
                await sharingCombineProfitOrderRepository.InsertOrUpdateAsync(shareCombineOrder);
                //todo 告警群通知 & 记录对账日志
                return true;
            }

            string shareFlowId = string.IsNullOrEmpty(task.ShareProfitFlowId) ? "" : task.ShareProfitFlowId;
            //执行分账
            var result = await this.CombineOrderSharingExcute(shopAccount, shareCombineOrder, account, shareFlowId);

            //生成分账流水
            var shareProfitFlow = GenerateSharingProfitFlow(shareCombineOrder, shareFlowId);

            switch (result.Status)
            {
                case CommonResultState.Waiting:
                    shareCombineOrder.UpdateTime = DateTime.Now;
                    shareCombineOrder.ErrMsg = $"{result?.ErrCode}:{result?.ErrMsg}";
                    //默认分账系统自动重试
                    shareCombineOrder.ShareStatus = SharingProfitStatus.AutoRetry;
                    await sharingCombineProfitOrderRepository.InsertOrUpdateAsync(shareCombineOrder, false);
                    await _sharingProfitOrderRep.BatchUpdatSharingOrder(shareCombineOrder);

                    shareProfitFlow.ErrMsg = $"{result?.ErrCode}:{result?.ErrMsg}";
                    shareProfitFlow.Result = result?.ErrCode;
                    //生成分账流水
                    await _sharingProfitFlowRep.InsertOrUpdateAsync(shareProfitFlow);
                    return false;
                case CommonResultState.Failed:

                    //插入重试分账业务
                    if (result.IsNeedRetryShare)
                    {
                        shareCombineOrder.ShareStatus = SharingProfitStatus.AutoRetry;
                        shareCombineOrder.IsCanRetry = false;
                    }
                    else
                    {
                        shareCombineOrder.ShareStatus = SharingProfitStatus.Failed;
                        shareCombineOrder.IsCanRetry = false;
                    }
                    shareCombineOrder.UpdateTime = DateTime.Now;
                    shareCombineOrder.ErrMsg = $"{result.ErrCode}:{result.ErrMsg}";
                    await sharingCombineProfitOrderRepository.InsertOrUpdateAsync(shareCombineOrder, false);
                    await _sharingProfitOrderRep.BatchUpdatSharingOrder(shareCombineOrder);

                    shareProfitFlow.ErrMsg = $"{result.ErrCode}:{result.ErrMsg}";
                    shareProfitFlow.Result = result.ErrCode;
                    //生成分账流水
                    await _sharingProfitFlowRep.InsertOrUpdateAsync(shareProfitFlow);

                    task.ErrMsg = shareCombineOrder.ErrMsg;
                    //插入重试分账业务
                    if (result.IsNeedRetryShare)
                    {
                        var app = await _accountService.GetAccount(shareCombineOrder.PayTarget);
                        string appName = app?.IdPre ?? "";

                        task.IncreCount();
                        task.NextExeTime = DateTime.Now.AddDays(1).Date.AddHours(8);
                        task.ShareProfitFlowId = StringUtils.GenerateId(PayCenterConst.ShareProfitFlowOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey));
                        task.UpdateTime = DateTime.Now;
                        await _sharingProfitOrderTaskRep.InsertOrUpdateAsync(task);
                    }
                    return false;
                case CommonResultState.Success:

                    shareCombineOrder.UpdateTime = DateTime.Now;
                    shareCombineOrder.ShareStatus = SharingProfitStatus.Sharing;
                    shareCombineOrder.ChannelOrderId = result.order_id;
                    shareCombineOrder.ShareProfitFlowId = shareProfitFlow.ID;
                    shareCombineOrder.FinancedMchNo = result.FinancedMchNo;
                    shareCombineOrder.ErrMsg = SharingProfitStatus.Sharing.Description();

                    shareCombineOrder.ShareFlowId = shareFlowId;
                    await sharingCombineProfitOrderRepository.InsertOrUpdateAsync(shareCombineOrder, false);
                    await _sharingProfitOrderRep.BatchUpdatSharingOrder(shareCombineOrder);

                    shareProfitFlow.ErrMsg = "处理成功";
                    shareProfitFlow.Result = "处理成功";
                    //生成分账流水
                    await _sharingProfitFlowRep.InsertOrUpdateAsync(shareProfitFlow);

                    //生成分账查询任务
                    await _shareProfitOrderQueryTaskRep.InsertAsync(new SharingProfitOrderQueryTask()
                    {
                        ShareOrderId = shareCombineOrder.ID,
                        Channel = shareCombineOrder.Channel,
                        MallId = shareCombineOrder.MallId,
                        SharingChannel = task.SharingChannel,
                        NextExeTime = DateTime.Now.AddSeconds(5),
                        Interval = 15
                    });
                    return true;
            }
            return false;
        }

        /// <summary>
        /// 替换合单号
        /// </summary>
        /// <param name="input">合单号</param>
        /// <param name="newType">需替换的分账类型</param>
        /// <returns></returns>
        public static string ReplaceAfterFourthUnderscore(string input, ProfitShareType newType)
        {
            int count = 0;
            int index = -1;

            // 找到第四个 '_' 的位置
            while ((index = input.IndexOf('_', index + 1)) != -1)
            {
                count++;
                if (count == 4)
                {
                    // 截取前部分 + 新内容 + 时间部分
                    int nextUnderscore = input.IndexOf('_', index + 1);
                    if (nextUnderscore != -1)
                    {
                        // 包括第四个 '_'
                        string before = input.Substring(0, index + 1);
                        string afterTime = input.Substring(nextUnderscore);
                        return before + newType + afterTime;
                    }
                    else
                    {
                        // 没有第五个 '_'，直接替换到最后
                        return input.Substring(0, index + 1) + newType;
                    }
                }
            }

            throw new ArgumentException("输入字符串中不足四个 '_'");
        }

        /// <summary>
        /// 执行合并分账
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <param name="shareOrder"></param>
        /// <param name="account"></param>
        /// <param name="shareFlowId">分账流水单号</param>
        /// <returns></returns>
        public abstract Task<SharingResult> CombineOrderSharingExcute(ShopAccount shopAccount, SharingCombineProfitOrder shareOrder, TAccount account, string shareFlowId = "");


        #endregion

        #region 分账查询

        /// <summary>
        /// 查询分账结果
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<bool> CombineOrderSharingQuery(SharingProfitOrderQueryTask task)
        {
            //查询分账订单
            var shareCombineOrder = await sharingCombineProfitOrderRepository.FindCombineOrderById(task.ShareOrderId);
            if (shareCombineOrder == null)
            {
                task.ErrMsg = "分账订单为空";
                await IncreSharingOrderQueryTaskCount(task);
                return true;
            }

            if (shareCombineOrder.ShareStatus == SharingProfitStatus.Finished)
            {
                return true;
            }
            var account = await this.GetAccount(task.MallId, (int)task.SharingChannel) as TAccount;
            //查询分账
            var result = await this.CombineOrderSharingQuery(shareCombineOrder, account);
            //查询分账流水
            var shareProfitFlow = await _sharingProfitFlowRep.GetAsync(shareCombineOrder.ShareProfitFlowId);

            switch (result.Status)
            {
                case CommonResultState.Waiting:

                    task.ErrMsg = $"{result.ErrCode}:{result.ErrMsg}";
                    await IncreSharingOrderQueryTaskCount(task);
                    return false;
                case CommonResultState.Failed:

                    shareCombineOrder.UpdateTime = DateTime.Now;
                    shareCombineOrder.ShareStatus = SharingProfitStatus.Failed;
                    shareCombineOrder.ShareCheckStatus = SharingCheckStatus.Wait;
                    shareCombineOrder.ErrMsg = result.FailReason;

                    //插入重试分账业务
                    if (result.IsNeedRetryShare)
                    {
                        if (result.RetryType == RetryShareType.Manual)
                        {
                            shareCombineOrder.IsCanRetry = true;
                        }
                        else
                        {
                            shareCombineOrder.ShareStatus = SharingProfitStatus.AutoRetry;
                            shareCombineOrder.IsCanRetry = false;
                        }
                    }
                    await sharingCombineProfitOrderRepository.InsertOrUpdateAsync(shareCombineOrder, false);
                    await _sharingProfitOrderRep.BatchUpdatSharingFinshOrder(shareCombineOrder);

                    shareProfitFlow.ErrMsg = result.FailReason;
                    shareProfitFlow.Result = result.ErrCode;
                    shareProfitFlow.UpdateTime = DateTime.Now;
                    //生成分账流水
                    await _sharingProfitFlowRep.InsertOrUpdateAsync(shareProfitFlow);

                    //插入重试分账任务
                    if (result.IsNeedRetryShare && result.RetryType == RetryShareType.Auto)
                    {
                        await SharingRetryCheckTask(shareCombineOrder);
                    }
                    return true;
                case CommonResultState.Success:

                    shareCombineOrder.UpdateTime = DateTime.Now;
                    shareCombineOrder.ShareStatus = SharingProfitStatus.Finished;
                    shareCombineOrder.ShareCheckStatus = SharingCheckStatus.Finished;
                    shareCombineOrder.FinishTime = result.FinishTime;
                    shareCombineOrder.FinancedMchNo = result.FinancedMchNo;
                    shareCombineOrder.ErrMsg = "";
                    shareCombineOrder.DetailId = result.DetailId;

                    await sharingCombineProfitOrderRepository.InsertOrUpdateAsync(shareCombineOrder, false);
                    await _sharingProfitOrderRep.BatchUpdatSharingFinshOrder(shareCombineOrder);

                    shareProfitFlow.UpdateTime = DateTime.Now;
                    shareProfitFlow.FinancedMchNo = result.FinancedMchNo;
                    shareProfitFlow.FinishTime = result.FinishTime;
                    shareProfitFlow.ChannelShareOrderId = result.ChannelShareOrderId;
                    shareProfitFlow.DetailId = result.DetailId;
                    //更新分账流水
                    await _sharingProfitFlowRep.InsertOrUpdateAsync(shareProfitFlow);

                    //分账完成，写入消息队列，这里先开线程去通知异步处理
                    Task.Factory.StartNew(async () => { await SharingNotifyApp(shareCombineOrder); });
                    return true;
            }
            return false;
        }

        /// <summary>
        /// 重新开始分账任务
        /// </summary>
        /// <param name="shareCombineOrder"></param>
        /// <returns></returns>
        private async Task SharingRetryCheckTask(SharingCombineProfitOrder shareCombineOrder)
        {
            //获取当前时间
            var currentTime = DateTime.Now;

            int pageSize = 100;
            var totalCount = await _sharingProfitOrderRep.CountAsync(X => X.CombineSharingOrderId == shareCombineOrder.ID && X.ShareType == shareCombineOrder.ShareType);
            for (int pageIndex = 0; pageIndex < totalCount / pageSize + 1; pageIndex++)
            {
                var sharingOrders = await _sharingProfitOrderRep.GetPageListByCombineOrderId(pageIndex, pageSize, shareCombineOrder.ID, shareCombineOrder.ShareType);
                if (sharingOrders == null || !sharingOrders.Any())
                {
                    break;
                }

                List<SharingCombineCheckOrderTask> sharingOrderTaskList = new List<SharingCombineCheckOrderTask>();
                foreach (var shareOrder in sharingOrders)
                {
                    //插入分账重试任务 
                    SharingCombineCheckOrderTask shareOrderTask = new SharingCombineCheckOrderTask()
                    {
                        ID = Guid.NewGuid().ToString("N"),
                        Channel = shareOrder.Channel,
                        MallId = shareOrder.MallId,
                        SharingOrderId = shareOrder.ID,
                        PaymentOrderId = shareOrder.PayOrderId,
                        SharingChannel = shareCombineOrder.SharingChannel,
                        Interval = 10,
                        CreateTime = currentTime,
                        UpdateTime = currentTime,
                        NextExeTime = currentTime.AddMinutes(15),
                    };
                    sharingOrderTaskList.Add(shareOrderTask);
                }
                await sharingCombineCheckOrderTaskRep.InsertManyAsync(sharingOrderTaskList);
            }
        }

        /// <summary>
        /// 分账通知业务
        /// </summary>
        /// <param name="shareCombineOrder"></param>
        /// <returns></returns>
        public async Task<bool> SharingNotifyApp(SharingCombineProfitOrder shareCombineOrder)
        {
            //创建支付成功通知应用系统任务
            int pageSize = 100;
            var totalCount = await _sharingProfitOrderRep.CountAsync(X => X.CombineSharingOrderId == shareCombineOrder.ID && X.ShareType == shareCombineOrder.ShareType);
            for (int pageIndex = 0; pageIndex < totalCount / pageSize + 1; pageIndex++)
            {
                var sharingOrders = await _sharingProfitOrderRep.GetPageListByCombineOrderId(pageIndex, pageSize, shareCombineOrder.ID, shareCombineOrder.ShareType);
                if (sharingOrders == null || !sharingOrders.Any())
                {
                    break;
                }

                List<SharingCompleteNotifyTask> tasks = new List<SharingCompleteNotifyTask>();
                foreach (var shareOrder in sharingOrders)
                {
                    var order = await _paymentOrderRepository.GetAsync(shareOrder.PayOrderId);
                    if (order != null)
                    {
                        SharingCompleteNotifyTask task = new SharingCompleteNotifyTask()
                        {
                            PayTargetId = shareOrder.PayTarget,
                            OrderNo = order.OrderNo,
                            MallId = shareOrder.MallId,
                            PayOrderId = shareOrder.PayOrderId,
                            ShareOrderNo = shareOrder.ShareOrderNo,
                            PayShareFlowId = shareOrder.ShareFlowId,
                            PayShareOrderId = shareOrder.ID,
                            ShareCompletedTime = shareOrder.FinishTime.ToString("yyyy-MM-dd HH:dd:ss"),
                            Channel = shareOrder.Channel,
                            MchId = shareOrder.MchId,
                            MchNo = shareOrder.MchNo,
                            Amount = shareOrder.Amount,
                            ShareStatus = (int)SharingProfitStatus.Finished,
                            ChannelShareOrderId = shareOrder.ChannelOrderId
                        };

                        //发送MQ消息
                        bool notifyResult = SharingNotifyTask(task);
                        if (!notifyResult) tasks.Add(task);
                    }
                }
                await sharingCompleteNotifyTaskRepository.InsertManyAsync(tasks);
            }
            return true;
        }

        /// <summary>
        /// 生成分账通知任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private bool SharingNotifyTask(SharingCompleteNotifyTask task)
        {
            try
            {
                string exchange = "pay.profitsharing.result.notify";
                OrderSharingResultNotify notify = new OrderSharingResultNotify()
                {
                    PayTargetId = task.PayTargetId,
                    OrderNo = task.OrderNo,
                    MallId = task.MallId,
                    PayOrderId = task.PayOrderId,
                    ShareOrderNo = task.ShareOrderNo,
                    PayShareFlowId = task.PayShareFlowId,
                    PayShareOrderId = task.ID,
                    ShareCompletedTime = task.ShareCompletedTime,
                    Channel = task.Channel,
                    MchId = task.MchId,
                    MchNo = task.MchNo,
                    Amount = task.Amount,
                    ShareStatus = task.ShareStatus,
                    ChannelShareOrderId = task.ChannelShareOrderId
                };
                PayShareMQClient.Instance.MqClient.Publish(notify, task.PayTargetId.ToString(), exchange);

                //通知成功处理
                task.State = NotifyState.Success;
                task.ErrMsg = "通知成功";
                return true;
            }
            catch (Exception ex)
            {
                _log.Error("pay.profitsharing.result.notify 业务单号{0},分账完成通知异常:{1}", task.OrderNo, ex.Message, ex);
                //失败任务重试
                task.State = NotifyState.Watting;
                task.ErrMsg = ex.Message;
                task.NextNotifyTime = DateTime.Now.AddSeconds(5);
            }
            return false;
        }

        /// <summary>
        /// 查询分账结果
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<SharingQueryResult> CombineOrderSharingQuery(SharingCombineProfitOrder shareOrder, TAccount account);



        #endregion

        #region 分账回退
        /// <summary>
        /// 执行分账回退
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<CommonRspResult> DoOrderCombineSharingRefund(SharingProfitReturnTask task)
        {
            var refundOrder = await _refundOrderrepository.GetAsync(task.ID);
            if (refundOrder == null) 
            {
                return new CommonRspResult { IsSuccess = true, Message = ResponseCode.RefundOrderNotFound.Description() };
            }
            if (refundOrder.State != RefundState.Refunded)
            {
                return new CommonRspResult { IsSuccess = true, Message = "退款状态异常" };
            }
            //获取分账回退单
            var shareReturnOrders = await _sharingProfitReturnOrderRepository.GetOrdersByPayRefundOrderNo(refundOrder.RefundNo);

            var orderExtend = await _orderExtendRepository.GetOrderExtendByOrderId(refundOrder.PayOrderId);
            
            return await DoOrderSharingRefund(refundOrder, shareReturnOrders, orderExtend);
        }

        /// <summary>
        /// 分账退回
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<CommonRspResult> DoOrderSharingRefund(RefundOrder refundOrder, List<SharingProfitReturnOrder> shareReturnOrders, PayOrderExtend orderExtend);

        #endregion



        #region 完结分账

        /// <summary>
        /// 结束分账
        /// </summary>
        /// <param name="sharingOrder"></param>
        /// <returns></returns>
        public async Task<CommonRspResult> FinishCombineOrderSharing(FinishSharingOrderTask task)
        {
            //获取支付订单
            var payOrder = await _paymentOrderRepository.GetAsync(task.PayOrderId);
            //获取该订单下所有的分账单
            var shareOrderList = await _sharingProfitOrderRep.GetOrdersByPayOrderId(task.PayOrderId);
            //获取完结分账单
            var sharingFinishOrder = await _finishSharingOrderRepository.GetAsync(task.ID);

            return await FinishOrderSharing(sharingFinishOrder, payOrder, shareOrderList);
        }

        public abstract Task<CommonRspResult> FinishOrderSharing(FinishSharingOrder sharingFinishOrder, PaymentOrder payOrder, List<SharingProfitOrder> shareOrderList);


        #endregion


        /// <summary>
        /// 增加分账结果查询重试次数
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task IncreSharingOrderQueryTaskCount(SharingProfitOrderQueryTask task)
        {
            task.Interval *= 2;
            task.RetryCount++;
            if (task.Interval > 3600)
                task.Interval = 3600;
            task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
            await _shareProfitOrderQueryTaskRep.InsertOrUpdateAsync(task);
        }


        /// <summary>
        /// 生成分账流水
        /// </summary>
        /// <param name="shareCombineOrder"></param>
        /// <param name="shareFlowId"></param>
        /// <returns></returns>
        private SharingProfitFlow GenerateSharingProfitFlow(SharingCombineProfitOrder shareCombineOrder, string shareFlowId)
        {
            return new SharingProfitFlow()
            {
                ID = !string.IsNullOrEmpty(shareFlowId) ? shareFlowId : Guid.NewGuid().ToString("N"),
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                MchNo = shareCombineOrder.MchNo ?? "",
                MchId = shareCombineOrder.MchId,
                MallId = shareCombineOrder.MallId,
                ShareOrderId = shareCombineOrder.ID,
                PayTarget = shareCombineOrder.PayTarget,
                Amount = shareCombineOrder.Amount,
                Channel = shareCombineOrder.Channel,
            };
        }
    }
}
