using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Data.MongoRepositorys.Subsidy;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.Subsidies;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.Repository.Mongo.Subsidy;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.ChannelPay;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.SubsidyProvider
{
    /// <summary>
    /// 基类补差实现
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class BaseCombineSusbsidyProvider<TAccount> : ICombineSubsidyProvider where TAccount : BasePayAccount
    {
        protected readonly ISubsidyOrderRepository subsidyOrderRepository;
        protected readonly IPlatformAccountService _platformAccountService;
        protected readonly IPayOrderExtendRepository _OrderExtendRepository;
        protected readonly ISubsidyOrderQueryTaskRepository subsidyOrderQueryTaskRepository;
        protected readonly Log _log;
        protected readonly ISubsidyCombineOrderRepository subsidyCombineOrderRepository;
        //商场支付渠道管理配置
        protected readonly IShopMallPayChannelConfigRepository _shopMallPayChannelConfigRep;
        //商户支付渠道账号配置表
        protected readonly IShopChannelPayAccountConfigRepository _shopChannelPayAccountConfigRep;
        //支付订单
        protected readonly IPaymentOrderRepository _paymentOrderRepository;
        protected readonly IPayOrderExtendRepository _payOrderExtendRepository;
        protected readonly ISubsidyCombineOrderRepository _subsidyCombineOrderRepository;
        protected readonly IShopAccountRepository _ShopAccountRepository;
        protected readonly ICacheService _cacheService;
        protected readonly ISubsidyOrderTaskRepository _subsidyOrderTaskRepository;
        protected readonly IAppAccountService _accountService;
        protected readonly ISubsidyCombineCheckOrderTaskRepository subsidyCombineCheckOrderTaskRepository;
        protected readonly IHttpLogService _httpLogService;

        public BaseCombineSusbsidyProvider(Log log, Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _log = log;
            subsidyOrderRepository = ObjectFactory.GetInstance<ISubsidyOrderRepository>(_services);
            _platformAccountService = ObjectFactory.GetInstance<IPlatformAccountService>(_services);
            _OrderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            subsidyOrderQueryTaskRepository = ObjectFactory.GetInstance<ISubsidyOrderQueryTaskRepository>(_services);
            subsidyCombineOrderRepository = ObjectFactory.GetInstance<ISubsidyCombineOrderRepository>(_services);
            //商场支付渠道管理配置
            _shopMallPayChannelConfigRep = ObjectFactory.GetInstance<IShopMallPayChannelConfigRepository>(_services);
            _shopChannelPayAccountConfigRep = ObjectFactory.GetInstance<IShopChannelPayAccountConfigRepository>(_services);
            _paymentOrderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _payOrderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _subsidyCombineOrderRepository = ObjectFactory.GetInstance<ISubsidyCombineOrderRepository>(_services);
            _ShopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            _subsidyOrderTaskRepository = ObjectFactory.GetInstance<ISubsidyOrderTaskRepository>(_services);
            _accountService = ObjectFactory.GetInstance<IAppAccountService>(_services);
            _httpLogService = ObjectFactory.GetInstance<IHttpLogService>(_services);
            subsidyCombineCheckOrderTaskRepository = ObjectFactory.GetInstance<ISubsidyCombineCheckOrderTaskRepository>(_services);
        }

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

        /// <summary>
        /// 补差创建
        /// </summary>
        /// <param name="MallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<CommonRspResult> CreateSubsidyOrderInfo(CombinePaymentOrder combinePaymentOrder, List<PaymentOrder> subOrderList, List<PayOrderExtend> orderExtends)
        {
            // 查询已经生成的补差订单
            List<string> existPayOrderIds = await subsidyOrderRepository.GetPayOrderIdByCombineId(combinePaymentOrder.Id);

            return await CreateSubsidyOrderInfo(combinePaymentOrder, subOrderList, orderExtends, existPayOrderIds);
        }

        /// <summary>
        /// 补差创建
        /// </summary>
        /// <param name="orderExtend"></param>
        /// <param name="subsidyOrder"></param>
        /// <returns></returns>
        protected abstract Task<CommonRspResult> CreateSubsidyOrderInfo(CombinePaymentOrder combinePaymentOrder, List<PaymentOrder> subOrderList, List<PayOrderExtend> orderExtends, List<string> existPayOrderIds);

        /// <summary>
        /// 补差检查
        /// </summary>
        /// <param name="MallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<CommonRspResult> CheckSubsidyProfitOrderInfo(SubsidyCombineCheckOrderTask task)
        {
            //先查询支付单信息
            var orderExtend = await _OrderExtendRepository.GetOrderExtendByOrderId(task.PaymentOrderId);
            if (orderExtend == null || orderExtend.SubsidyExtend == null)
            {
                return new CommonRspResult { IsSuccess = true, Message = "不需要补差" };
            }

            //获取补差单
            var subsidyOrder = await subsidyOrderRepository.GetAsync(task.SubsidyOrderId);
            //检查分账单状态
            if (subsidyOrder.SubsidyCombineStatus != SubsidyCombineStatus.SubsidyWait && subsidyOrder.SubsidyCombineStatus != SubsidyCombineStatus.SubsidyFail)
            {
                return new CommonRspResult { IsSuccess = true, Message = "补差状态错误" };
            }
            if (subsidyOrder.CanReturnSubsidyAmount < 0)
            {
                return new CommonRspResult { IsSuccess = true, Message = "补差金额不能小于零" };
            }
            if (subsidyOrder.CanReturnSubsidyAmount != orderExtend.SubsidyExtend.SubsidyReturnableAmonut)
            {
                return new CommonRspResult { IsSuccess = false, Message = "订单正在退款中, 暂时无法进行补差" };
            }
            //补差资金解冻
            if (!orderExtend.SubsidyExtend.SubsidyUnFreeze)
            {
                return new CommonRspResult { IsSuccess = false, Message = "补差资金已冻结，请完成解冻后，系统自动重试" };
            }
            return await CheckSubsidyProfitOrderInfo(orderExtend, subsidyOrder);
        }

        /// <summary>
        /// 补差检查
        /// </summary>
        /// <param name="orderExtend"></param>
        /// <param name="subsidyOrder"></param>
        /// <returns></returns>
        protected abstract Task<CommonRspResult> CheckSubsidyProfitOrderInfo(PayOrderExtend orderExtend, SubsidyOrder subsidyOrder);


        /// <summary>
        /// 补差接口  (无需调用结算中心)
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task<bool> SubsidyCreateWithoutSettlement(SubsidyOrderTask task)
        {
            var subsidyCombineOrder = await subsidyCombineOrderRepository.FindCombineOrderById(task.ID);
            if (subsidyCombineOrder == null || (subsidyCombineOrder.SubsidyCombineStatus != SubsidyCombineStatus.SubsidyWait
                && subsidyCombineOrder.SubsidyCombineStatus != SubsidyCombineStatus.SubsidyFail))
            {
                return true;
            }

            //补差金额对账
            long totalSusidyAmount = 0;
            int pageSize = 1000;
            var totalCount = await subsidyOrderRepository.CountAsync(X => X.CombineSubsidyOrderId == subsidyCombineOrder.ID && (X.SubsidyCombineStatus == SubsidyCombineStatus.SubsidyWait || X.SubsidyCombineStatus == SubsidyCombineStatus.SubsidyFail));
            for (int pageIndex = 0; pageIndex < totalCount / pageSize + 1; pageIndex++)
            {
                var subsidyOrders = await subsidyOrderRepository.GetPageByCombineOrderId(pageIndex, pageSize, subsidyCombineOrder.ID);
                if (subsidyOrders == null || !subsidyOrders.Any())
                {
                    break;
                }
                totalSusidyAmount = totalSusidyAmount + subsidyOrders.Select(t => t.CanReturnSubsidyAmount).Sum();
            }
            if (totalSusidyAmount - subsidyCombineOrder.CanReturnSubsidyAmount != 0)
            {
                _log.Error($"补差对账金额不一致：待补差金额{subsidyCombineOrder.CanReturnSubsidyAmount}，汇总补差金额{totalSusidyAmount},补差合单号{subsidyCombineOrder.ID}");
                subsidyCombineOrder.Message = "补差对账金额不一致";
                await subsidyCombineOrderRepository.InsertOrUpdateAsync(subsidyCombineOrder, false);
                //todo 告警群通知 & 记录对账日志
                return true;
            }

            var account = await this.GetAccount(task.MallId, (int)task.SharingChannel);
            AllInSharingAccount allInSharingAccount = account as AllInSharingAccount;
            //先去查询转出账户金额，并且记录相关数据，如果余额足够，就进行补差接口调用
            var preResponse = await ChannelPayService.Instance.GetAllInPayBalance(subsidyCombineOrder.SPMchNo, allInSharingAccount.OrgId, task.SharingChannel.ToString());

            //继续请求渠道方的补差接口
            if (preResponse.Code != 1)
            {
                subsidyCombineOrder.Code = preResponse.Code.ToString();
                subsidyCombineOrder.Message = preResponse.Message;
                subsidyCombineOrder.SubsidyCombineStatus = SubsidyCombineStatus.SubsidyFail;
                await subsidyCombineOrderRepository.InsertOrUpdateAsync(subsidyCombineOrder, false);
                await subsidyOrderRepository.BatchUpdatSubsidyingOrder(subsidyCombineOrder);
                return false;
            }

            //判断余额是否足够
            if (preResponse.Data.AvailableBalance < subsidyCombineOrder.CanReturnSubsidyAmount)
            {
                //如果余额不足失败了，只记录后返回结果，自动重试
                subsidyCombineOrder.Message = SubsidyDataStatus.TransferAmountNotEnough.Description();
                subsidyCombineOrder.SubsidyCombineStatus = SubsidyCombineStatus.SubsidyFail;
                await subsidyCombineOrderRepository.InsertOrUpdateAsync(subsidyCombineOrder, false);
                await subsidyOrderRepository.BatchUpdatSubsidyingOrder(subsidyCombineOrder);
                return false;
            }

            //发起补差
            var result = await SubsidyCreate(task, account);

            //这边补充相关逻辑
            subsidyCombineOrder.UpdateTime = DateTime.Now;
            if (result.IsSuccess)
            {
                subsidyCombineOrder.Code = result.Code;
                subsidyCombineOrder.Message = result.Message;
                subsidyCombineOrder.SubsidyOrderNo = result.SubsidyNo;
                subsidyCombineOrder.SubsidyCombineStatus = SubsidyCombineStatus.Subsiding;
                await subsidyCombineOrderRepository.InsertOrUpdateAsync(subsidyCombineOrder, false);
                await subsidyOrderRepository.BatchUpdatSubsidyingOrder(subsidyCombineOrder);
                //新增补差查询任务
                SubsidyOrderQueryTask subsidyOrderQueryTask = new SubsidyOrderQueryTask()
                {
                    ID = subsidyCombineOrder.ID,
                    Channel = task.Channel,
                    Amount = subsidyCombineOrder.Amount,
                    MallId = task.MallId,
                    MchNo = task.MchNo,
                    SharingChannel = task.SharingChannel,
                    FinancedMchNo = result.FinancedMchNo,
                    Creator = task.Creator,//这边可能写业务
                    CreatorId = 0,
                    SubsidyBusiness = task.SubsidyBusiness,
                    SubsidyPlatform = task.SubsidyPlatform,
                    Transaction = task.Transaction,
                    Description = task.Description,
                    SPMchNo = task.SPMchNo,
                    Locked = true,
                    LockedTime = DateTime.Now.AddSeconds(5),
                    NextExeTime = DateTime.Now.AddSeconds(5),
                    Interval = 15
                };
                await subsidyOrderQueryTaskRepository.InsertAsync(subsidyOrderQueryTask);
                return true;
            }
            else
            {
                subsidyCombineOrder.Code = result.Code;
                subsidyCombineOrder.Message = result.Message;
                subsidyCombineOrder.SubsidyCombineStatus = SubsidyCombineStatus.SubsidyFail;
                subsidyCombineOrder.SubsidyOrderNo = result.SubsidyNo;
                subsidyCombineOrder.SubsidyCombineCompleteTime = DateTime.Now;
                await subsidyCombineOrderRepository.InsertOrUpdateAsync(subsidyCombineOrder);
                await subsidyOrderRepository.BatchUpdatSubsidyingOrder(subsidyCombineOrder);
                return false;
            }
        }

        /// <summary>
        /// 请求补差
        /// </summary>
        /// <param name="task"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected abstract Task<SubsidyCreatModel> SubsidyCreate(SubsidyOrderTask task, TAccount account);

        /// <summary>
        /// 补差结果查询
        /// </summary>
        /// <param name="task"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<bool> SubsidyQuery(SubsidyOrderQueryTask task)
        {
            var subsidyCombineOrder = await subsidyCombineOrderRepository.FindCombineOrderById(task.ID);
            if (subsidyCombineOrder == null)
            {
                task.ErrMsg = "补差合并订单为空";
                return true;
            }
            if (subsidyCombineOrder.SubsidyCombineStatus == Enum.SubsidyCombineStatus.SubsidySucces)
            {
                return true;
            }

            var account = await this.GetAccount(task.MallId, (int)task.SharingChannel) as TAccount;
            //查询补差结果
            var result = await SubsidyQuery(subsidyCombineOrder, account);

            subsidyCombineOrder.Code = result.Code;
            subsidyCombineOrder.Message = result.Message;
            subsidyCombineOrder.UpdateTime = DateTime.Now;
            subsidyCombineOrder.SubsidyOrderNo = result.SubsidyNo;
            //这边补充相关逻辑
            if (result.IsSuccess)
            {
                //将订单修改为可以进行分账
                var orderIds = await subsidyOrderRepository.GetPayOrderIdByCombineSubsidyId(task.ID);
                await _OrderExtendRepository.CanBeginBatchSharing(orderIds);

                subsidyCombineOrder.SubsidyCombineStatus = SubsidyCombineStatus.SubsidySucces;
                subsidyCombineOrder.SubsidyCombineCompleteTime = result.SuccessTime;
                await subsidyCombineOrderRepository.InsertOrUpdateAsync(subsidyCombineOrder, false);
                await subsidyOrderRepository.BatchUpdatSubsidFinshOrder(subsidyCombineOrder);
                return true;
            }
            else
            {
                if (result.IsNeedRetryShare)
                {
                    await subsidyCombineOrderRepository.InsertOrUpdateAsync(subsidyCombineOrder, false);
                    await subsidyOrderRepository.BatchUpdatSubsidFinshOrder(subsidyCombineOrder);
                    await IncreSubsidyOrderQueryTaskCount(task);
                    return false;
                }
                subsidyCombineOrder.SubsidyCombineStatus = SubsidyCombineStatus.SubsidyFail;
                subsidyCombineOrder.SubsidyCombineCompleteTime = result.SuccessTime;
                await subsidyCombineOrderRepository.InsertOrUpdateAsync(subsidyCombineOrder);
                await subsidyOrderRepository.BatchUpdatSubsidFinshOrder(subsidyCombineOrder);
                //插入重试补差任务
                await SubsidyRetryCheckTask(subsidyCombineOrder);
                return true;
            }
        }

        /// <summary>
        /// 重新开始补差任务
        /// </summary>
        /// <param name="shareCombineOrder"></param>
        /// <returns></returns>
        private async Task SubsidyRetryCheckTask(SubsidyCombineOrder subsidyCombineOrder)
        {
            //获取当前时间
            var currentTime = DateTime.Now;

            int pageSize = 100;
            var totalCount = await subsidyOrderRepository.CountAsync(X => X.CombineSubsidyOrderId == subsidyCombineOrder.ID);
            for (int pageIndex = 0; pageIndex < totalCount / pageSize + 1; pageIndex++)
            {
                var subsidyOrders = await subsidyOrderRepository.GetPageListByCombineOrderId(pageIndex, pageSize, subsidyCombineOrder.ID);
                if (subsidyOrders == null || !subsidyOrders.Any())
                {
                    break;
                }

                List<SubsidyCombineCheckOrderTask> subsidyOrderTaskList = new List<SubsidyCombineCheckOrderTask>();
                foreach (var subsidyOrder in subsidyOrders)
                {
                    //插入分账重试任务 
                    SubsidyCombineCheckOrderTask subsidyOrderTask = new SubsidyCombineCheckOrderTask()
                    {
                        ID = Guid.NewGuid().ToString("N"),
                        Channel = subsidyOrder.Channel,
                        MallId = subsidyOrder.MallId,
                        SubsidyOrderId = subsidyOrder.ID,
                        PaymentOrderId = subsidyOrder.PayOrderId,
                        SharingChannel = subsidyCombineOrder.SharingChannel,
                        Interval = 10,
                        CreateTime = currentTime,
                        NextExeTime = currentTime.AddMinutes(15),
                    };
                    subsidyOrderTaskList.Add(subsidyOrderTask);
                }
                await subsidyCombineCheckOrderTaskRepository.InsertManyAsync(subsidyOrderTaskList);
            }
        }

        /// <summary>
        /// 补差结果查询
        /// </summary>
        /// <param name="task"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected abstract Task<SubsidyCreatModel> SubsidyQuery(SubsidyCombineOrder order, TAccount account);


        /// <summary>
        /// 增加补差结果查询重试次数
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task IncreSubsidyOrderQueryTaskCount(SubsidyOrderQueryTask task)
        {
            task.Interval *= 2;
            task.RetryCount++;
            if (task.Interval > 3600)
                task.Interval = 3600;
            task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
            await subsidyOrderQueryTaskRepository.InsertOrUpdateAsync(task);
        }
    }
}
