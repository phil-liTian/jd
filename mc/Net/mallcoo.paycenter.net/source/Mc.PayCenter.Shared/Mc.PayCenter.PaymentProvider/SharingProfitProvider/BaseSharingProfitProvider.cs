using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Data.MongoRepositorys.Sharing;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol.EventHandle;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.MQ;

namespace Mc.PayCenter.PaymentProvider.SharingProfitProvider
{
    /// <summary>
    /// 分账基础实现
    /// </summary>
    /// <typeparam name="TAccount"></typeparam>
    public abstract class BaseSharingProfitProvider<TAccount> : ISharingProfitProvider where TAccount : BasePayAccount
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

        public BaseSharingProfitProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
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
            //判断是否需要分账
            //bool needShare = orderExtends.Where(p => p.SharingExtend.NeedShare && p.SharingExtend.SharingData.Count > 0).Count() > 0;

            //if (needShare)
            //{
            //    return await CreateSharingProfitOrderInfo(orderExtends, combineOrder);
            //}
            //return new CommonRspResult { IsSuccess = true, Message = "不需要分账" };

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
        /// 创建分账回退订单
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        public async Task<CommonRspResult> CreateSharingProfitReturnOrderInfo(RefundOrder refundOrder)
        {
            //先查询所有的分账订单
            var shareOrders = await _sharingProfitOrderRep.GetOrdersByPayOrderId(refundOrder.PayOrderId);
            //判断是否有分账未成功的订单
            var notReturnedOrders = shareOrders.Where(p => p.ShareStatus != SharingProfitStatus.Finished).ToList();
            if (notReturnedOrders != null && notReturnedOrders.Count > 0)
            {
                CommonRspResult result = new CommonRspResult()
                {
                    IsSuccess = false,
                    Message = "等待分账成功以后再进行分账回退。"
                };
                return result;
            }

            //首先判断当前退款订单是否需要分账
            var refundOrderExtend = await refundOrderExtendRepository.GetRefundOrderExtend(refundOrder.Id, refundOrder.MallId);

            //if (refundOrderExtend.RefundSharingData == null || refundOrderExtend.RefundSharingData.Count <= 0)
            //{
            //    return new CommonRspResult { IsSuccess = true, Message = "不需要分账回退" };
            //}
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
        /// 执行分账
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<bool> OrderSharingProfitExcute(SharingProfitOrderTask task)
        {
            var shareOrder = await _sharingProfitOrderRep.GetAsync(task.SharingOrderId);
            if (shareOrder == null || (shareOrder.ShareStatus != SharingProfitStatus.WaitShare && shareOrder.ShareStatus != SharingProfitStatus.Failed)
                && shareOrder.ShareStatus != SharingProfitStatus.AutoRetry)
            {
                task.IncreCount();
                task.ErrMsg = "分账状态错误";
                await _sharingProfitOrderTaskRep.InsertOrUpdateAsync(task);
                return true;
            }

            var shopAccount = await _ShopAccountRepository.GetShopAccountById(shareOrder.MchId);
            if (shopAccount == null)
            {
                throw new McPayException(ResponseCode.ShopPayAccountIsNotExist);
            }
            var account = await this.GetAccount(shareOrder.MallId, shareOrder.Channel) as TAccount;
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }

            string shareFlowId = string.IsNullOrEmpty(task.ShareProfitFlowId) ? "" : task.ShareProfitFlowId;

            //执行分账
            var result = await this.OrderSharingExcute(shopAccount, shareOrder, account, shareFlowId);

            //生成分账流水
            var shareProfitFlow = GenerateSharingProfitFlow(shareOrder, shareFlowId);

            switch (result.Status)
            {
                case CommonResultState.Waiting:
                    shareOrder.UpdateTime = DateTime.Now;
                    shareOrder.ErrMsg = $"{result?.ErrCode}:{result?.ErrMsg}";
                    //默认分账系统自动重试
                    shareOrder.ShareStatus = SharingProfitStatus.AutoRetry;
                    await _sharingProfitOrderRep.InsertOrUpdateAsync(shareOrder, false);

                    shareProfitFlow.ErrMsg = $"{result?.ErrCode}:{result?.ErrMsg}";
                    shareProfitFlow.Result = result?.ErrCode;
                    //生成分账流水
                    await _sharingProfitFlowRep.InsertOrUpdateAsync(shareProfitFlow);
                    return false;
                case CommonResultState.Failed:

                    //插入重试分账业务
                    if (result.IsNeedRetryShare)
                    {
                        if (result.RetryType == RetryShareType.Manual)
                        {
                            shareOrder.ShareStatus = SharingProfitStatus.Failed;
                            shareOrder.IsCanRetry = true;
                        }
                        else
                        {
                            shareOrder.ShareStatus = SharingProfitStatus.AutoRetry;
                            shareOrder.IsCanRetry = false;
                        }
                    }
                    else
                    {
                        shareOrder.ShareStatus = SharingProfitStatus.AutoRetry;
                        shareOrder.IsCanRetry = false;
                    }
                    shareOrder.UpdateTime = DateTime.Now;
                    shareOrder.ErrMsg = $"{result.ErrCode}:{result.ErrMsg}";
                    await _sharingProfitOrderRep.InsertOrUpdateAsync(shareOrder, false);

                    shareProfitFlow.ErrMsg = $"{result.ErrCode}:{result.ErrMsg}";
                    shareProfitFlow.Result = result.ErrCode;
                    //生成分账流水
                    await _sharingProfitFlowRep.InsertOrUpdateAsync(shareProfitFlow);

                    task.ErrMsg = shareOrder.ErrMsg;
                    //插入重试分账业务
                    if (result.IsNeedRetryShare)
                    {
                        if (result.RetryType == RetryShareType.Manual)
                        {
                            return true;
                        }
                        var app = await _accountService.GetAccount(shareOrder.PayTarget);
                        string appName = app?.IdPre ?? "";

                        task.IncreCount();
                        task.NextExeTime = DateTime.Now.AddDays(1).Date.AddHours(8);
                        task.ShareProfitFlowId = StringUtils.GenerateId(PayCenterConst.ShareProfitFlowOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey));
                        task.UpdateTime = DateTime.Now;
                        await _sharingProfitOrderTaskRep.InsertOrUpdateAsync(task);
                        return false;
                    }
                    return false;
                case CommonResultState.Success:

                    shareOrder.UpdateTime = DateTime.Now;
                    shareOrder.ShareStatus = SharingProfitStatus.Sharing;
                    shareOrder.ChannelOrderId = result.order_id;
                    shareOrder.ShareProfitFlowId = shareProfitFlow.ID;
                    shareOrder.FinancedMchNo = result.FinancedMchNo;
                    shareOrder.ErrMsg = SharingProfitStatus.Sharing.Description();

                    shareOrder.ShareFlowId = shareFlowId;
                    await _sharingProfitOrderRep.InsertOrUpdateAsync(shareOrder, false);

                    shareProfitFlow.ErrMsg = "处理成功";
                    shareProfitFlow.Result = "处理成功";
                    //生成分账流水
                    await _sharingProfitFlowRep.InsertOrUpdateAsync(shareProfitFlow);

                    //生成分账查询任务
                    await _shareProfitOrderQueryTaskRep.InsertAsync(new SharingProfitOrderQueryTask()
                    {
                        ShareOrderId = shareOrder.ID,
                        Channel = shareOrder.Channel,
                        MallId = shareOrder.MallId,
                        NextExeTime = DateTime.Now.AddSeconds(5),
                        Interval = 15
                    });
                    return true;
            }
            return false;
        }

        /// <summary>
        /// 执行分账
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <param name="shareOrder"></param>
        /// <param name="account"></param>
        /// <param name="shareFlowId">分账流水单号</param>
        /// <returns></returns>
        public abstract Task<SharingResult> OrderSharingExcute(ShopAccount shopAccount, SharingProfitOrder shareOrder, TAccount account, string shareFlowId = "");


        #endregion

        #region 分账查询

        /// <summary>
        /// 查询分账结果
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<bool> OrderSharingQuery(SharingProfitOrderQueryTask task)
        {

            //查询分账订单
            var shareOrder = await _sharingProfitOrderRep.GetAsync(task.ShareOrderId);
            if (shareOrder == null)
            {
                task.ErrMsg = "分账订单为空";
                await IncreSharingOrderQueryTaskCount(task);
                return false;
            }

            if (shareOrder.ShareStatus == SharingProfitStatus.Finished)
            {
                return true;
            }
            var account = await this.GetAccount(task.MallId, task.Channel) as TAccount;
            //查询分账
            var result = await this.OrderSharingQuery(shareOrder, account);
            //查询分账流水
            var shareProfitFlow = await _sharingProfitFlowRep.GetAsync(shareOrder.ShareProfitFlowId);


            switch (result.Status)
            {
                case CommonResultState.Waiting:

                    task.ErrMsg = $"{result.ErrCode}:{result.ErrMsg}";
                    await IncreSharingOrderQueryTaskCount(task);
                    return false;
                case CommonResultState.Failed:

                    shareOrder.UpdateTime = DateTime.Now;
                    shareOrder.ShareStatus = SharingProfitStatus.Failed;
                    shareOrder.ErrMsg = result.FailReason;

                    //插入重试分账业务
                    if (result.IsNeedRetryShare)
                    {
                        if (result.RetryType == RetryShareType.Manual)
                        {
                            shareOrder.IsCanRetry = true;
                        }
                        else
                        {
                            shareOrder.ShareStatus = SharingProfitStatus.AutoRetry;
                            shareOrder.IsCanRetry = false;
                        }
                    }
                    await _sharingProfitOrderRep.InsertOrUpdateAsync(shareOrder, false);

                    shareProfitFlow.ErrMsg = result.FailReason;
                    shareProfitFlow.Result = result.ErrCode;
                    shareProfitFlow.UpdateTime = DateTime.Now;
                    //生成分账流水
                    await _sharingProfitFlowRep.InsertOrUpdateAsync(shareProfitFlow);

                    //插入重试分账业务
                    if (result.IsNeedRetryShare && result.RetryType == RetryShareType.Auto)
                    {
                        var app = await _accountService.GetAccount(shareOrder.PayTarget);
                        string appName = app?.IdPre ?? "";

                        //获取当前时间
                        var currentTime = DateTime.Now;
                        int week = Convert.ToInt32(currentTime.DayOfWeek);
                        week = week == 0 ? 7 : week;

                        //插入分账重试任务 
                        await _sharingProfitOrderTaskRep.InsertAsync(new SharingProfitOrderTask()
                        {
                            ID = Guid.NewGuid().ToString("N"),
                            Channel = shareOrder.Channel,
                            MallId = shareOrder.MallId,
                            SharingOrderId = shareOrder.ID,
                            ShareProfitFlowId = StringUtils.GenerateId(PayCenterConst.ShareProfitFlowOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                            PaymentOrderId = shareOrder.PayOrderId,
                            NextExeTime = currentTime.AddDays(1 - week + 7).Date.AddHours(8),   //重试时间改为下周一早上八点
                            CreateTime = currentTime,
                            UpdateTime = currentTime
                        });
                    }
                    return true;
                case CommonResultState.Success:

                    shareOrder.UpdateTime = DateTime.Now;
                    shareOrder.ShareStatus = SharingProfitStatus.Finished;
                    shareOrder.FinishTime = result.FinishTime;
                    shareOrder.FinancedMchNo = result.FinancedMchNo;
                    shareOrder.ErrMsg = "";
                    shareOrder.DetailId = result.DetailId;

                    await _sharingProfitOrderRep.InsertOrUpdateAsync(shareOrder, false);

                    shareProfitFlow.UpdateTime = DateTime.Now;
                    shareProfitFlow.FinancedMchNo = result.FinancedMchNo;
                    shareProfitFlow.FinishTime = result.FinishTime;
                    shareProfitFlow.ChannelShareOrderId = result.ChannelShareOrderId;
                    shareProfitFlow.DetailId = result.DetailId;
                    //更新分账流水
                    await _sharingProfitFlowRep.InsertOrUpdateAsync(shareProfitFlow);

                    //生成查询所有分账单是否完结任务
                    bool isExistTask = await _sharingProfitFinishCheckTaskRep.ExistTaskByPayOrderId(shareOrder.PayOrderId);
                    if (!isExistTask)
                    {
                        await _sharingProfitFinishCheckTaskRep.InsertAsync(new SharingProfitFinishCheckTask()
                        {

                            MallId = shareOrder.MallId,
                            PayOrderId = shareOrder.PayOrderId,
                            Interval = 15,
                            NextExeTime = DateTime.Now.AddSeconds(10),
                            Channel = shareOrder.Channel
                        });
                    }

                    //分账完成，写入消息队列
                    try
                    {

                        var order = await _paymentOrderRepository.GetAsync(shareOrder.PayOrderId);
                        if (order != null)
                        {
                            string exchange = "pay.profitsharing.result.notify";
                            OrderSharingResultNotify notify = new OrderSharingResultNotify()
                            {
                                PayTargetId = shareOrder.PayTarget,
                                OrderNo = order.OrderNo,
                                MallId = shareOrder.MallId,
                                PayOrderId = shareOrder.PayOrderId,
                                ShareOrderNo = shareOrder.ShareOrderNo,
                                PayShareFlowId = shareOrder.ShareFlowId,
                                PayShareOrderId=shareOrder.ID,
                                ShareCompletedTime = result.FinishTime.ToString("yyyy-MM-dd HH:dd:ss"),
                                Channel = shareOrder.Channel,
                                MchId = shareOrder.MchId,
                                MchNo = shareOrder.MchNo,
                                Amount = shareOrder.Amount,
                                ShareStatus = (int)SharingProfitStatus.Finished,
                                ChannelShareOrderId = shareOrder.ChannelOrderId
                            };
                            PayShareMQClient.Instance.MqClient.Publish(notify, shareOrder.PayTarget.ToString(), exchange);
                        }
                    }
                    catch { }
                    return true;
            }
            return false;
        }

        /// <summary>
        /// 查询分账结果
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<SharingQueryResult> OrderSharingQuery(SharingProfitOrder shareOrder, TAccount account);


        #endregion

        #region 分账回退
        /// <summary>
        /// 执行分账回退
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<bool> DoOrderSharingRefund(SharingProfitReturnOrder returnOrder)
        {
            var account = await this.GetAccount(returnOrder.MallId, returnOrder.Channel) as TAccount;
            var result = await this.DoOrderSharingRefund(returnOrder, account);
            if (result.Status == CommonResultState.Success)
            {
                returnOrder.UpdateTime = DateTime.Now;
                returnOrder.ReturnStatus = ShareProfitReturnStatus.Refunding;
                returnOrder.ChannelShareReturnId = result.ChannelShareReturnId;
                returnOrder.Result = result.Result;
                await _sharingProfitReturnOrderRepository.InsertOrUpdateAsync(returnOrder, false);

                //生成查询回退任务
                await _sharingProfitReturnQueryTaskRep.InsertAsync(new SharingProfitReturnQueryTask()
                {
                    MallId = returnOrder.MallId,
                    ID = returnOrder.ID,
                    Interval = 15,
                    NextExeTime = DateTime.Now.AddSeconds(3),
                    Channel = returnOrder.Channel
                });
                return true;
            }
            else if (result.Status == CommonResultState.Failed)
            {
                returnOrder.UpdateTime = DateTime.Now;
                returnOrder.ReturnStatus = ShareProfitReturnStatus.RetryReturning;
                returnOrder.ErrMsg = $"{result.ErrCode}:{result.ErrMsg}";
                returnOrder.ErrCode = result.ErrCode;
                returnOrder.Result = result.Result;
                returnOrder.ChannelShareReturnId = result.ChannelShareReturnId;
                await _sharingProfitReturnOrderRepository.InsertOrUpdateAsync(returnOrder, false);

                throw new McPayException(ResponseCode.RetryShareReturning);
            }
            else
            {
                throw new McPayException(ResponseCode.ShareError, $"{result.ErrCode},{result.ErrMsg}");
            }
        }

        /// <summary>
        /// 分账退回
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<SharingReturnResult> DoOrderSharingRefund(SharingProfitReturnOrder returnOrder, TAccount account);




        /// <summary>
        /// 处理分账回退单数据
        /// </summary>
        /// <param name="shareReturnOrder"></param>
        /// <returns></returns>
        public async Task<bool> ProcessReturnOrderShareData(SharingProfitReturnOrder shareReturnOrder)
        {
            return await ReturnOrderProcessShareData(shareReturnOrder);
        }

        /// <summary>
        /// 回退订单处理分账数据
        /// </summary>
        /// <param name="shareReturnOrder"></param>
        /// <returns></returns>
        public abstract Task<bool> ReturnOrderProcessShareData(SharingProfitReturnOrder shareReturnOrder);


        /// <summary>
        /// 查询分账回退结果
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<bool> OrderSharingReturnQuery(SharingProfitReturnOrder returnOrder)
        {

            var account = await this.GetAccount(returnOrder.MallId, returnOrder.Channel) as TAccount;
            var result = await this.OrderSharingReturnQuery(returnOrder, account);

            if (result.Status == CommonResultState.Success)
            {
                returnOrder.UpdateTime = DateTime.Now;
                returnOrder.ReturnStatus = ShareProfitReturnStatus.Returned;
                returnOrder.ChannelShareReturnId = result.ChannelShareReturnId;
                returnOrder.Result = result.Result;
                returnOrder.FinishTime = result.FinishTime;
                await _sharingProfitReturnOrderRepository.InsertOrUpdateAsync(returnOrder, false);
                return true;
            }
            else if (result.Status == CommonResultState.Failed)
            {
                returnOrder.UpdateTime = DateTime.Now;
                returnOrder.ReturnStatus = ShareProfitReturnStatus.RetryReturning;
                returnOrder.ErrMsg = $"{result.ErrCode}:{result.ErrMsg}";
                returnOrder.ErrCode = result.ErrCode;
                returnOrder.Result = result.Result;
                returnOrder.ChannelShareReturnId = result.ChannelShareReturnId;
                await _sharingProfitReturnOrderRepository.InsertOrUpdateAsync(returnOrder, false);

                throw new McPayException(ResponseCode.RetryShareReturning);
            }
            else
            {
                throw new McPayException(ResponseCode.ShareError, $"{result.ErrCode},{result.ErrMsg}");
            }
        }
        /// <summary>
        /// 分账退回查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<SharingReturnResult> OrderSharingReturnQuery(SharingProfitReturnOrder order, TAccount account);




        #endregion



        #region 完结分账

        /// <summary>
        /// 结束分账
        /// </summary>
        /// <param name="sharingOrder"></param>
        /// <returns></returns>
        public async Task<bool> FinishOrderSharing(FinishSharingOrderTask sharingOrder)
        {
            //先查询当前订单是否满足完结分账条件，检查订单信息中的一个字段
            var payOrderExtend = await _orderExtendRepository.GetAsync(sharingOrder.PayOrderId);
            if (!payOrderExtend.SharingExtend.CanFinishSharing)
            {
                return false;
            }
            //获取该订单下所有的分账单
            var shareOrderList = await _sharingProfitOrderRep.GetOrdersByPayOrderId(sharingOrder.PayOrderId);
            //订单号下分账单有未成功的，即存在分账中以及分账失败的
            if (shareOrderList != null && shareOrderList.Count > 0 && shareOrderList.Any(p => p.ShareStatus != SharingProfitStatus.Finished))
            {
                return false;
            }
            var account = await this.GetAccount(sharingOrder.MallId, sharingOrder.Channel);
            if (account == null)
            {
                return false;
            }

            var response = await FinishOrderSharing(sharingOrder,payOrderExtend, account);

            //将执行结果写入写入finishSharingOrder中
            FinishSharingOrder finishSharingOrder = new FinishSharingOrder()
            {
                ID = sharingOrder.ID,
                SharingNo = response.SharingOrderNo,
                SharingStatus = response.IsSuccess ? SharingStatus.None : SharingStatus.FAIL,
                ChannelFinishSharing = new ChannelFinishSharing()
                {
                    Code = response.Code,
                    Message = response.Message,
                    UpdateTime = DateTime.Now
                }
            };

            if (response.IsSuccess && response.IsAllShared && string.IsNullOrEmpty(finishSharingOrder.SharingNo))
            {
                //100%分账，并且分账成功
                finishSharingOrder.SharingStatus = SharingStatus.FINISHED;
                finishSharingOrder.SharingNo = Guid.NewGuid().ToString("N");
            }
            await _finishSharingOrderRepository.FillSharingNo(sharingOrder.ID, finishSharingOrder);
            if (response.IsSuccess && !string.IsNullOrEmpty(response.SharingOrderNo))
            {
                //创建完结分账查询任务
                await _finishSharingOrderStatusQueryTaskRepository.InsertAsync(new FinishSharingOrderStatusQueryTask()
                {
                    ID = sharingOrder.ID,
                    Channel = sharingOrder.Channel,
                    MchNo = sharingOrder.MchNo,
                    MallId = sharingOrder.MallId,
                    PayOrderId = sharingOrder.PayOrderId,
                    SharingNo = response.SharingOrderNo,
                    TransactionId = sharingOrder.TransactionId
                });
            }
            return !response.NeedRetry;//返回false，不会自动重试，表示可以终结
        }

        public abstract Task<FinishSharingResult> FinishOrderSharing(FinishSharingOrderTask sharingOrder, PayOrderExtend orderExtend, TAccount account);

        /// <summary>
        /// 完结分账接口查询
        /// 逻辑发生修改，目前会记录每次执行的状态，并且只当终结状态的时候才进行删除
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task<bool> FinishOrderSharingQuery(FinishSharingOrderStatusQueryTask task)
        {
            var account = await this.GetAccount(task.MallId, task.Channel);
            if (account == null)
            {
                return false;
            }
            var response = await FinishOrderSharingQuery(task, account);

            //处理中的情况
            if (response.SharingStatus != SharingStatus.None)
            {
                //获取到最新的分账完结状态，尝试去更新相关数据
                var finishSharingOrder = await _finishSharingOrderRepository.GetAsync(task.ID);
                finishSharingOrder.SharingStatus = response.SharingStatus;
                finishSharingOrder.CloseReason = response.CloseReason;
                finishSharingOrder.ChannelFinishSharingQuery = new ChannelFinishSharingQuery()
                {
                    Code = response.Code,
                    Message = response.Message,
                    UpdateTime = DateTime.Now
                };
                await _finishSharingOrderRepository.FillSharingStatus(finishSharingOrder);

                if (finishSharingOrder.SharingStatus == SharingStatus.FINISHED)
                {
                    //获取支付单下分账单列表
                    var paymentShareOrders = await _sharingProfitOrderRep.GetOrdersByPayOrderId(finishSharingOrder.PayOrderId);
                    foreach (var itemShareOrder in paymentShareOrders)
                    {
                        itemShareOrder.FinishSharingStatus = SharingStatus.FINISHED;
                        itemShareOrder.FinishSharingTime = DateTime.Now;
                        itemShareOrder.UpdateTime = DateTime.Now;
                    }
                    await _sharingProfitOrderRep.UpdateManyAsync(paymentShareOrders);

                    //插入完结分账处理任务
                    //await _finishSharingHandleTaskRep.InsertAsync(new FinishSharingHandleTask()
                    //{
                    //    ID = finishSharingOrder.ID,
                    //    PayOrderId=finishSharingOrder.PayOrderId,
                    //    CreateTime = DateTime.Now,
                    //    Interval = 10,
                    //    MallId = finishSharingOrder.MallId,
                    //    NextExeTime = DateTime.Now.AddSeconds(5),
                    //});

                    //插入资金出境填充任务
                    await _fundOverseaPayOrderFillTaskRep.InsertAsync(new FundOverseaPayOrderFillTask()
                    {
                        ID = finishSharingOrder.PayOrderId,
                        CreateTime = DateTime.Now,
                        Interval = 10,
                        MallId = finishSharingOrder.MallId,
                        NextExeTime = DateTime.Now.AddSeconds(10),
                    });

                    //完结分账，写入消息队列
                    try
                    {
                        string exchange = "pay.finish.profitsharing.result.notify";
                        var order = await _paymentOrderRepository.GetAsync(finishSharingOrder.PayOrderId);

                        if (order != null)
                        {
                            FinishOrderSharingResultNotify notify = new FinishOrderSharingResultNotify()
                            {
                                PayTargetId = order.PayTarget,
                                OrderNo = order.OrderNo,
                                MallId = finishSharingOrder.MallId,
                                PayOrderId = finishSharingOrder.PayOrderId,
                                ShareOrderNo = finishSharingOrder.SharingOrderNo,
                                PayShareOrderId = finishSharingOrder.ID,
                                FinishSharingTime = finishSharingOrder.FinishDate.ToString("yyyy-MM-dd HH:dd:ss"),
                                Channel = finishSharingOrder.Channel,
                                FinishSharingStatus = (int)SharingStatus.FINISHED,
                                ChannelShareOrderId = finishSharingOrder.SharingNo
                            };
                            PayMQClient.Instance.MqClient.Publish(notify, order.PayTarget.ToString(), exchange);
                        }
                    }
                    catch { }
                }
            }

            var statusNotComplete = new SharingStatus[]
            {
                SharingStatus.None,
                SharingStatus.ACCEPTED,
                SharingStatus.PROCESSING
            };
            if (!statusNotComplete.Contains(response.SharingStatus))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 完结分账
        /// </summary>
        /// <param name="orderQueryTask"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<SharingOrderStatus> FinishOrderSharingQuery(FinishSharingOrderStatusQueryTask orderQueryTask, TAccount account);


        #endregion



        #region 维护分账接收方



        /// <summary>
        /// 激活分账接收方
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ChannelCommonRspResult> AddSharePayAccount(Protocol.AddShopPayAccountRequest request)
        {
            var account = await this.GetAccount(request.MallId, request.Channel) as TAccount;
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            return await AddSharePayAccount(request, account);
        }

        /// <summary>
        /// 激活分账接收方
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<ChannelCommonRspResult> AddSharePayAccount(Protocol.AddShopPayAccountRequest request, TAccount account);


        /// <summary>
        /// 激活分账接收方
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ChannelCommonRspResult> ActiveShareReceiver(Protocol.ActiveShareReceiverRequest request)
        {
            var shopAccount = await _ShopAccountRepository.GetAccountByShopId(request.MchId, request.ShopId);
            if (shopAccount == null)
            {
                throw new McPayException(ResponseCode.ShopPayAccountIsNotExist);
            }
            var account = await this.GetAccount(request.MallId, request.Channel) as TAccount;
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }

            string shareMchId = $"{shopAccount.ID}_{(int)request.Channel}";
            //平台类型主键
            if (shopAccount.AccountType == MerchantAccountType.MallcooPlatform)
            {
                shareMchId = $"{shopAccount.ID}_{(int)request.Channel}_{request.MallId}";
            }
            var shareReceiverAccount = await _sharingReceiverPayAccountRep.GetAsync(shareMchId);

            if (shareReceiverAccount == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }

            if (shareReceiverAccount.Status == ReceiverActiveState.Actived)
            {
                return new ChannelCommonRspResult()
                {
                    IsSuccess = true,
                    Message = "激活成功"
                };
            }
            return await ActiveShareReceiver(shopAccount, shareReceiverAccount, account);
        }

        /// <summary>
        /// 激活分账接收方
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<ChannelCommonRspResult> ActiveShareReceiver(ShopAccount shopAccount, SharingReceiverPayAccount receiverPayAccount, TAccount account);

        /// <summary>
        /// 删除分账接收方
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<ChannelCommonRspResult> DeleteShareReceiver(ShopAccount shopAccount, SharingReceiverPayAccount receiverPayAccount, TAccount account);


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
        /// <param name="order"></param>
        /// <param name="mchNo"></param>
        /// <returns></returns>
        private SharingProfitFlow GenerateSharingProfitFlow(SharingProfitOrder order, string shareFlowId)
        {
            return new SharingProfitFlow()
            {
                ID = !string.IsNullOrEmpty(shareFlowId) ? shareFlowId : Guid.NewGuid().ToString("N"),
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                MchNo = order.MchNo ?? "",
                MchId = order.MchId,
                MallId = order.MallId,
                ShareOrderId = order.ID,
                TransactionId = order.TransactionId,
                PayTarget = order.PayTarget,
                Amount = order.Amount,
                Channel = order.Channel,
                PayOrderId = order.PayOrderId,

            };
        }
    }
}
