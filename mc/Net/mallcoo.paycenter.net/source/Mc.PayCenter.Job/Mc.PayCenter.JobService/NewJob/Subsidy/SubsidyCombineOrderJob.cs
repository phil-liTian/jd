using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 拆分支付合单补差业务
    /// </summary>
    [DependencyIoc(typeof(SubsidyCombineOrderJob))]
    public class SubsidyCombineOrderJob : JobBase<SubsidyCombineOrderTask>
    {
        ISubsidyCombineOrderTaskRepository _subsidyCombineOrderTaskRepository;
        IPayOrderExtendRepository _orderExtendRepository;
        ISubsidyOrderTaskRepository _subsidyOrderTaskRepository;
        ISubsidyOrderRepository _subsidyOrderRepository;
        ICombineOrderRepository _combineOrderRepository;
        ICacheService _cacheService;
        IAppAccountService _accountService;
        IPaymentOrderRepository _paymentOrderRepository;

        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;

        public SubsidyCombineOrderJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 1, 200, 20)
        {
            services = _services;
            _subsidyCombineOrderTaskRepository = ObjectFactory.GetInstance<ISubsidyCombineOrderTaskRepository>(_services);
            _orderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _subsidyOrderTaskRepository = ObjectFactory.GetInstance<ISubsidyOrderTaskRepository>(_services);
            _subsidyOrderRepository = ObjectFactory.GetInstance<ISubsidyOrderRepository>(_services);
            _combineOrderRepository = ObjectFactory.GetInstance<ICombineOrderRepository>(_services);
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            _accountService = ObjectFactory.GetInstance<IAppAccountService>(_services);
            _paymentOrderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
        }

        /// <summary>
        /// 获取执行的任务
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        protected override async Task<SubsidyCombineOrderTask> GetJobTask(int secons)
        {
            return await _subsidyCombineOrderTaskRepository.GetOneTask(secons);
        }

        protected override async Task RemoveTask(SubsidyCombineOrderTask task)
        {
            await _subsidyCombineOrderTaskRepository.Remove(task.ID);
        }

        /// <summary>
        /// 拆分合单补差订单
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(SubsidyCombineOrderTask task, CancellationTokenSource token)
        {
            //先查询所有的支付单信息
            var orderExtends = new List<PayOrderExtend>();
            var orderList = new List<PaymentOrder>();
            var subOrderList = new List<PaymentOrder>();

            CombinePaymentOrder combinePaymentOrder = null;
            if (task.IsCombineOrder)
            {
                orderExtends = await _orderExtendRepository.GetOrderExtendByCombineOrderId(task.ID);
                combinePaymentOrder = await _combineOrderRepository.GetByOrderNo(task.ID);
                orderList = combinePaymentOrder.PaymentOrderList;
                subOrderList = combinePaymentOrder.PaymentOrderList.Where(a => a.MainOrderFlag == 0).ToList();
            }
            else
            {
                orderExtends = new List<PayOrderExtend>() { await _orderExtendRepository.GetAsync(task.ID) };
                orderList = new List<PaymentOrder>() { await _paymentOrderRepository.GetAsync(task.ID) };
            }
            
            if (combinePaymentOrder != null && combinePaymentOrder.SharingChannel > 0)
            {
                //合单支付补差方式
                return await CombineRunTask(task, subOrderList, orderExtends, combinePaymentOrder);
            }

            //添加补差订单和补差任务
            List<SubsidyOrder> subsidyOrders = new List<SubsidyOrder>();
            List<SubsidyOrderTask> subsidyOrderTasks = new List<SubsidyOrderTask>();
            var app = await _accountService.GetAccount(orderList.FirstOrDefault().PayTarget);
            string appName = app?.IdPre ?? "";
            foreach (var orderExtend in orderExtends)
            {
                var paymentOrder = orderList.FirstOrDefault(l => l.Id == orderExtend.ID);

                if (!orderExtend.SubsidyExtend.NeedSubsidy || orderExtend.SubsidyExtend.SubsidyDataStatus != Enum.SubsidyDataStatus.DataComplete)
                {
                    //如果没有补差，但是商圈收付通支付渠道，则设置可以开始分账状态
                    if (paymentOrder.Channel== (int)PayChannel.WxBusinessCirclePay)
                    {
                        await _orderExtendRepository.CanBeginSharing(orderExtend.ID);
                    }
                    continue;
                }
                
                SubsidyOrder subsidyOrder = new SubsidyOrder()
                {
                    Amount = orderExtend.SubsidyExtend.SubsidyAmount,
                    Channel = paymentOrder.Channel,
                    CreateTime = DateTime.Now,
                    Description = orderExtend.SubsidyExtend.SubsidyDescription,
                    PayOrderId = paymentOrder.Id,
                    SubMchId = orderExtend.SharingExtend.MchNo,
                    UpdateTime = DateTime.Now,
                    ID = StringUtils.GenerateId(PayCenterConst.SubsidyOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                    MallId = task.MallId,
                    ShopMchId = orderExtend.SharingExtend.MchId,
                    CanReturnSubsidyAmount = orderExtend.SubsidyExtend.SubsidyAmount,
                    PayChannelSubsidy = new PayChannelSubsidy()
                    {
                        Code = "",
                        CreateTime = DateTime.Now,
                        SubsidiesStatus = SubsidiesStatus.None,
                        Message = SubsidiesStatus.None.Description()
                    },
                    SettlementSubsidy = new SettlementSubsidy()
                    {
                        SubsidyBusiness = orderExtend.SubsidyExtend.SubsidyBusiness,
                        SubsidyPlatform = orderExtend.SubsidyExtend.SubsidyPlatform,
                        SubsidyDataStatus = Enum.SubsidyDataStatus.None,
                        Message = Enum.SubsidyDataStatus.None.Description()
                    },
                    SubsidyOrderNo = string.Empty,
                    SPMchNo = orderExtend.SPMchNo,
                };

                SubsidyOrderTask subsidyOrderTask = new SubsidyOrderTask()
                {
                    ID = subsidyOrder.ID,
                    Channel = task.Channel,
                    Amount = orderExtend.SubsidyExtend.SubsidyAmount,
                    MallId = task.MallId,
                    PayOrderId = orderExtend.ID,
                    MchNo = orderExtend.SharingExtend.MchNo,
                    Creator = app.Name,//这边可能写业务
                    CreatorId = 0,
                    SubsidyBusiness = orderExtend.SubsidyExtend.SubsidyBusiness,
                    SubsidyPlatform = orderExtend.SubsidyExtend.SubsidyPlatform,
                    Transaction = paymentOrder.TransactionId,
                    Description = orderExtend.SubsidyExtend.SubsidyDescription,
                    SPMchNo = orderExtend.SPMchNo,
                    Locked = true,
                    LockedTime = DateTime.Now.AddSeconds(60),
                    NextExeTime = DateTime.Now.AddSeconds(60)
                };
                subsidyOrder.SetCommonData();
                subsidyOrders.Add(subsidyOrder);
                subsidyOrderTasks.Add(subsidyOrderTask);
            }

            //有实际的补差订单的时候
            if (subsidyOrders.Count > 0)
            {
                await _subsidyOrderRepository.InsertManyAsync(subsidyOrders);
                await _subsidyOrderTaskRepository.InsertManyAsync(subsidyOrderTasks);
            }
            return true;
        }

        /// <summary>
        /// 通联支付补差
        /// </summary>
        /// <param name="task"></param>
        /// <param name="subOrderList"></param>
        /// <param name="orderExtends"></param>
        /// /// <param name="combinePaymentOrder"></param>
        /// <returns></returns>
        private async Task<bool> CombineRunTask(SubsidyCombineOrderTask task, List<PaymentOrder> subOrderList, List<PayOrderExtend> orderExtends, CombinePaymentOrder combinePaymentOrder)
        {
            var combineProvider = ObjectFactory.GetInstance<ICombineSubsidyProvider>(services, (int)combinePaymentOrder.SharingChannel);
            var combineResult = await combineProvider.CreateSubsidyOrderInfo(combinePaymentOrder, subOrderList, orderExtends);
            if (!combineResult.IsSuccess)
            {
                task.ErrMsg = combineResult.Message;
                await IncremTaskCount(task);
                return false;
            }
            return true;
        }

        /// <summary>
        /// 设置下次执行时间
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        async Task<bool> IncremTaskCount(SubsidyCombineOrderTask task)
        {
            try
            {
                if (task.Interval <= 0)
                {
                    task.Interval = 5;
                }
                task.Interval *= 2;
                task.RetryCount++;
                task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
                if (task.Interval >= 3600)
                {
                    task.Interval = 3600;
                }
                await _subsidyCombineOrderTaskRepository.InsertOrUpdateAsync(task, false);
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 解锁
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        protected override Task UnLockTask(SubsidyCombineOrderTask task)
        {
            task.Locked = false;
            return _subsidyCombineOrderTaskRepository.InsertOrUpdateAsync(task, false);
        }
    }
}
