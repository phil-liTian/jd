using Mc.Park.Service.ContractModel;
using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using Quartz;

namespace Mc.PayCenter.JobService
{
    [DisallowConcurrentExecution]
    public class SyncOrderJob : DistributeJob
    {
        readonly ISyncOrderRepository Repository;
        readonly IMcPayProcess PayProcess;
        readonly IPaymentOrderRepository OrderRepository;
        readonly IPayAccountService AccountService;
        readonly Log Log;
        bool _running;
        public SyncOrderJob()
        {
            var _services = GlobalAppContext.ServicesCollection;
            Repository = ObjectFactory.GetInstance<ISyncOrderRepository>(_services);
            PayProcess = ObjectFactory.GetInstance<IMcPayProcess>(_services);
            OrderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            AccountService = ObjectFactory.GetInstance<IPayAccountService>(_services);
            Log = new Log(nameof(SyncOrderJob));
        }

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            var list =
                await Repository.GetListAsync(a => a.State == NotifyState.Watting && a.NextExeTime < DateTime.Now);
            //Log.Info($"同步车场订单任务开始执行，list.Count:{list.Count},时间:{DateTime.Now}");
            foreach (var task in list)
            {
                try
                {
                    var order = await OrderRepository.GetAsync(task.OutTradeNo);
                    var result =
                    await
                        Mc.Park.Service.Client.ServiceClient.GetInstance.OrderSyncsync(new ParkFeeOrderSyncRequest
                        {
                            OrderNo = order.OrderNo,
                            MallID = task.MallId,
                            PayOrderID = task.OutTradeNo,
                            PaymentPlatformTradeNo = task.TransactionId,
                            PayTime = task.TimeEnd,
                            UserID = task.Buyer,
                        });
                    if (result.Code == 1)
                    {
                        var notify = new PaymentNotify
                        {
                            TimeEnd = task.TimeEnd,
                            AccountVersion = task.AccountVersion,
                            Buyer = task.Buyer,
                            Channel = task.Channel,
                            OutTradeNo = task.OutTradeNo,
                            SellerId = task.SellerId,
                            TradeState = task.TradeState,
                            TransactionId = task.TransactionId,
                        };
                        var account =
                            await
                                AccountService.GetPayAccountByVersion<AliPayAccount>(order.AccountId, task.Channel,
                                    task.AccountVersion);
                        await PayProcess.AutoRefundOrder(order, ResponseCode.NoSecRefund, account.AppId, account.SellerId, task.AccountVersion, notify);
                        await Repository.Remove(task);
                    }
                    else
                    {
                        Log.Info($"订单ID：{task.OutTradeNo},同步订单响应:{result.Code}_{result.Message}");
                    }
                    task.RetryCount++;
                    if (task.RetryCount > GlobalConfigContainerUtil.MaxNotifyCount)
                    {
                        await Repository.Remove(task);
                    }
                    else
                    {
                        task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
                        await Repository.InsertOrUpdateAsync(task, false);
                    }
                }
                catch (Exception ex)
                {
                    task.RetryCount++;
                    task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
                    await Repository.InsertOrUpdateAsync(task, false);
                    Log.Error(ex);
                }
            }
            _running = false;
        }
    }
}
