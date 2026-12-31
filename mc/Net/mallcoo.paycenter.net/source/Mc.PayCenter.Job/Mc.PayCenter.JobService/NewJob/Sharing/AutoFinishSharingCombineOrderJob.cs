using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Data.MongoRepositorys.Sharing;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using MongoDB.Driver.Linq;
using StackExchange.Redis;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 自动解冻任务
    /// </summary>
    [DependencyIoc(typeof(AutoFinishSharingCombineOrderJob))]
    public class AutoFinishSharingCombineOrderJob : JobBase<AutoFinishSharingCombineOrderTask>
    {
        IPayOrderExtendRepository _orderExtendRepository;
        ICombineOrderRepository _combineOrderRepository;
        IAutoFinishSharingCombineOrderTaskRepository autoFinishSharingCombineOrderTask;
        IFinishSharingOrderRepository _finishSharingOrderRepository;
        IAppAccountService _accountService;
        ICacheService _cacheService;
        IFinishSharingOrderTaskRepository _finishSharingOrderTaskRepository;
        ISharingCombineProfitOrderRepository sharingCombineProfitOrder;
        ISharingProfitOrderRepository _sharingProfitOrderRep;
        IPaymentOrderRepository _paymentOrderRepository;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public AutoFinishSharingCombineOrderJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 1, 200, 20)
        {
            _orderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _combineOrderRepository = ObjectFactory.GetInstance<ICombineOrderRepository>(_services);
            autoFinishSharingCombineOrderTask = ObjectFactory.GetInstance<IAutoFinishSharingCombineOrderTaskRepository>(_services);
            _finishSharingOrderRepository = ObjectFactory.GetInstance<IFinishSharingOrderRepository>(_services);
            _accountService = ObjectFactory.GetInstance<IAppAccountService>(_services);
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            _finishSharingOrderTaskRepository = ObjectFactory.GetInstance<IFinishSharingOrderTaskRepository>(_services);
            services = _services;
            sharingCombineProfitOrder = ObjectFactory.GetInstance<ISharingCombineProfitOrderRepository>(_services);
            _sharingProfitOrderRep = ObjectFactory.GetInstance<ISharingProfitOrderRepository>(_services);
            _paymentOrderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
        }

        protected override async Task<AutoFinishSharingCombineOrderTask> GetJobTask(int secons)
        {
            return await autoFinishSharingCombineOrderTask.GetOneTask(secons);
        }

        protected override async Task RemoveTask(AutoFinishSharingCombineOrderTask task)
        {
            await autoFinishSharingCombineOrderTask.Remove(task.ID);
        }

        protected override async Task<bool> RunTask(AutoFinishSharingCombineOrderTask task, CancellationTokenSource token)
        {
            //这个任务不支持重试，所以暂时不能有异常，如果有异常，目前直接忽略，防止出现多次解冻
            try
            {
                if (task.SharingChannel > 0)
                {
                    return await RunCobineTask(task);
                }

                var orderExtends = await _orderExtendRepository.GetOrderExtendByCombineOrderId(task.ID);
                var orderList = (await _combineOrderRepository.GetByOrderNo(task.ID)).PaymentOrderList;
                var app = await _accountService.GetAccount(orderList.FirstOrDefault().PayTarget);
                string appName = app?.IdPre ?? "";
                foreach (var orderExtend in orderExtends)
                {
                    var paymentOrder = orderList.FirstOrDefault(l => l.Id == orderExtend.ID);

                    //如果不需要冻结，并且需要补差，这边的订单需要系统自动解冻，需要创建自动解冻任务
                    //if (!orderExtend.SharingExtend.NeedFreeze && orderExtend.SubsidyExtend.NeedSubsidy)
                    if (!orderExtend.SharingExtend.NeedFreeze && (orderExtend.SubsidyExtend.NeedSubsidy || orderExtend.FundOverseaExtend.NeedFundOversea || paymentOrder.Channel == (int)PayChannel.WxBusinessCirclePay))
                    {
                        //创建完结分账任务
                        string finishSharingOrderId = StringUtils.GenerateId(PayCenterConst.ShareOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey));
                        FinishSharingOrder sharingOrder = new FinishSharingOrder()
                        {
                            ID = finishSharingOrderId,
                            PayOrderId = paymentOrder.Id,
                            Description = "系统自动解冻",
                            //MchId = orderExtend.MchId,
                            MallId = paymentOrder.MallId,
                            MchNo = orderExtend.SharingExtend.MchNo,
                            SharingNo = "",
                            SharingStatus = SharingStatus.None,
                            TransacationNo = paymentOrder.TransactionId,
                            Channel = paymentOrder.Channel,
                            FinishDate = DateTime.Now,
                            SharingOrderNo = finishSharingOrderId
                        };
                        await _finishSharingOrderRepository.Add(sharingOrder);
                        ISharingProfitProvider provider = ObjectFactory.GetInstance<ISharingProfitProvider>(services,paymentOrder.Channel);
                        if (provider == null)
                        {
                            continue;
                        }

                        // 转换成任务
                        FinishSharingOrderTask finishSharingOrderTask = new FinishSharingOrderTask()
                        {
                            ID = sharingOrder.ID,
                            Channel = sharingOrder.Channel,
                            Description = sharingOrder.Description,
                            MchNo = sharingOrder.MchNo,
                            MallId = sharingOrder.MallId,
                            PayOrderId = sharingOrder.PayOrderId,
                            TransactionId = sharingOrder.TransacationNo
                        };
                        await _finishSharingOrderTaskRepository.Add(finishSharingOrderTask);
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error($"自动解冻业务：{task.ID},错误：{ex}");
            }
            return true;
        }

        private async Task<bool> RunCobineTask(AutoFinishSharingCombineOrderTask task)
        {

            var orderExtends = await _orderExtendRepository.GetOrderExtendByCombineOrderId(task.ID);
            var orderList = (await _combineOrderRepository.GetByOrderNo(task.ID)).PaymentOrderList.Where(a => a.MainOrderFlag == 0).ToList();
            var app = await _accountService.GetAccount(orderList.FirstOrDefault().PayTarget);
            string appName = app?.IdPre ?? "";
            foreach (var orderExtend in orderExtends.Where(a => !a.IgnoreSharingForAllIn))
            {
                var paymentOrder = orderList.FirstOrDefault(l => l.Id == orderExtend.ID);

                //如果不需要冻结，这边的订单需要系统自动解冻，需要创建自动解冻任务
                if (!orderExtend.SharingExtend.NeedFreeze)
                {
                    var finishShareOrder = await _finishSharingOrderRepository.GetOrderByPayOrderId(paymentOrder.Id);
                    if (finishShareOrder != null)
                    {
                        continue;
                    }

                    //创建完结分账任务
                    string finishSharingOrderId = StringUtils.GenerateId(PayCenterConst.ShareOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey));
                    FinishSharingOrder sharingOrder = new FinishSharingOrder()
                    {
                        ID = finishSharingOrderId,
                        PayOrderId = paymentOrder.Id,
                        Description = "系统自动解冻",
                        //MchId = orderExtend.MchId,
                        MallId = paymentOrder.MallId,
                        MchNo = orderExtend.SharingExtend.MchNo,
                        SharingNo = "",
                        SharingStatus = SharingStatus.None,
                        TransacationNo = paymentOrder.TransactionId,
                        Channel = paymentOrder.Channel,
                        FinishDate = DateTime.Now,
                        SharingOrderNo = finishSharingOrderId
                    };
                    await _finishSharingOrderRepository.Add(sharingOrder);

                    // 转换成任务
                    FinishSharingOrderTask finishSharingOrderTask = new FinishSharingOrderTask()
                    {
                        ID = sharingOrder.ID,
                        Channel = sharingOrder.Channel,
                        SharingChannel = paymentOrder.SharingChannel,
                        Description = sharingOrder.Description,
                        MchNo = sharingOrder.MchNo,
                        MallId = sharingOrder.MallId,
                        PayOrderId = sharingOrder.PayOrderId,
                        TransactionId = sharingOrder.TransacationNo
                    };
                    await _finishSharingOrderTaskRepository.Add(finishSharingOrderTask);
                }
            }
            return true;
        }

        protected override Task UnLockTask(AutoFinishSharingCombineOrderTask task)
        {
            task.Locked = false;
            return autoFinishSharingCombineOrderTask.InsertOrUpdateAsync(task, false);
        }
    }
}
