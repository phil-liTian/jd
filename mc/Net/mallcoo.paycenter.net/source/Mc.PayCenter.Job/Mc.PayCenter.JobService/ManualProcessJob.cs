using Mc.PayCenter.BaseRepository.EntityFramework;
using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Data.MySqlRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Entity.Logs;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;
using Quartz;

namespace Mc.PayCenter.JobService
{
    /// <summary>
    /// 手动退款单处理任务
    /// </summary>
    [DisallowConcurrentExecution]
    public class ManualProcessJob : DistributeJob
    {
        readonly IManualProcessTaskRepository _processTaskRepository;
        readonly IUserRefundMessageTaskRepository _refundMessageTaskRepository;
        readonly IManualResultRepository _resultRepository;
        readonly IManualRefundOrderRepository _orderRepository;
        readonly IAppRefundNotifyTaskRepository _notifyTaskRepository;
        readonly IRefundOrderRepository _refundOrderRepository;
        readonly IAppAccountRepository _accountRepository;
        readonly IPaymentOrderRepository _payorderRepository;
        readonly IOrderLogService _orderLogService;
        readonly ICacheService _cacheService;
        static bool _isExecuting = false;
        static int _currentTaskCount = 0;
        static readonly AutoResetEvent AutoReset = new AutoResetEvent(false);
        static int pageSize = 100;
        readonly Log _log;
        readonly IPayChannelRepository payChannelRepository;



        public ManualProcessJob()
        {
            var _services = GlobalAppContext.ServicesCollection;
            _processTaskRepository = ObjectFactory.GetInstance<IManualProcessTaskRepository>(_services);
            _refundMessageTaskRepository = ObjectFactory.GetInstance<IUserRefundMessageTaskRepository>(_services);
            _resultRepository = ObjectFactory.GetInstance<IManualResultRepository>(_services);
            _orderRepository = ObjectFactory.GetInstance<IManualRefundOrderRepository>(_services);
            _notifyTaskRepository = ObjectFactory.GetInstance<IAppRefundNotifyTaskRepository>(_services);
            _refundOrderRepository = ObjectFactory.GetInstance<IRefundOrderRepository>(_services);
            _accountRepository = ObjectFactory.GetInstance<IAppAccountRepository>(_services);
            _payorderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _orderLogService = ObjectFactory.GetInstance<IOrderLogService>(_services);
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            _log = new Log(nameof(ManualProcessJob));
            payChannelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);
        }


        static long lastId = 0;
        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_isExecuting)
                return;
            _isExecuting = true;
            try
            {
                if (_currentTaskCount >= pageSize)
                    AutoReset.WaitOne();
                var tasks = await _processTaskRepository.GetWattingTasks(pageSize - _currentTaskCount, lastId);
                if (tasks.Count > 0)
                {
                    foreach (var item in tasks)
                    {
                        ProcessTask(item);
                        //Interlocked.Increment(ref _currentTaskCount);
                        //ThreadPool.QueueUserWorkItem(ProcessTask, item);
                    }
                    lastId = tasks.Last().ID;
                }

                //while (_currentTaskCount > 0)
                //{
                //    Thread.Sleep(200);
                //}
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            finally
            {
                _isExecuting = false;
            }

        }
        /// <summary>
        /// 处理任务
        /// </summary>
        /// <param name="obj">ManualProcessTask的实例</param>
        private void ProcessTask(object obj)
        {
            var task = obj as ManualRefundProcessTask;
            if (task == null)
                return;
            try
            {
                //如果未竞争到锁，跳出本次任务
                string distributedLockKey = $"manualprocesstask_{task.ID}";
                TimeSpan distributedLockTime = new TimeSpan(0, 0, 1);
                using (var lockResult = _cacheService.DistributedLock(distributedLockKey, distributedLockTime))
                {
                    //如果未竞争到锁，跳出本次任务
                    if (!lockResult.GetLockResult())
                        return;
                    //取上传的处理结果
                    long lastId = 0;
                    List<ManualResult> results;

                    results = _resultRepository.GetResultsByTaskId(pageSize, lastId, task.ID).Result;
                    if (results.Count > 0)
                    {
                        var oids = results.Select(a => a.RefundNo).ToList();
                        var orders = _orderRepository.GetOrderByIds(oids).Result.ToList();
                        var waitOrders = new List<ManualRefundOrder>();
                        foreach (var result in results)
                        {
                            try
                            {
                                var order = orders.FirstOrDefault(a => a.Id == result.RefundNo);
                                if (order == null)
                                {
                                    result.ErrorMsg = "未找到手动退款单";
                                    result.Result = "处理失败";
                                    continue;
                                }
                                if (ProcessResult(result, order, task))
                                {
                                    waitOrders.Add(order);
                                }
                            }
                            catch (Exception ex)
                            {
                                _log.Error(ex);
                                result.Result = "处理失败";
                                result.ErrorMsg = ex.Message;
                            }
                        }
                        //处理退款单列表
                        ProcessOrders(waitOrders).Wait();
                        // 保存退款结果信息
                        _resultRepository.UpdateManyAsync(results).Wait();

                        lastId = results.Last().ID;
                    }

                    // 保存任务成功信息
                    task.State = ManualRefundState.Processed;
                    task.ProcessTime = DateTime.Now;

                    _processTaskRepository.InsertOrUpdateAsync(task).Wait();
                }
            }
            catch (Exception ex)
            {
                task.State = ManualRefundState.Canceled;
                task.ErrorMsg = ex.Message;
                task.ProcessTime = DateTime.Now;
                _processTaskRepository.InsertOrUpdateAsync(task);
            }
            finally
            {
                Interlocked.Decrement(ref _currentTaskCount);
                AutoReset.Set();
            }
        }

        /// <summary>
        /// 处理上传的结果以及订单信息
        /// </summary>
        /// <param name="result"></param>
        /// <param name="order"></param>
        /// <param name="task"></param>
        private bool ProcessResult(ManualResult result, ManualRefundOrder order, ManualRefundProcessTask task)
        {
            //退款单已处理
            if (order.State != ManualRefundState.Processing)
            {
                result.Result = "处理失败";
                result.ErrorMsg = "退款单已经处理过";
                return false;
            }
            //上传退款完成
            if (result.IsSuccess)
            {
                if (string.IsNullOrEmpty(result.AccountNo) || string.IsNullOrEmpty(result.TradeNo) ||
                    string.IsNullOrEmpty(result.Channel))
                {
                    result.Result = "处理失败";
                    result.ErrorMsg = "退款账号、退款流水号、退款渠道 不能为空";
                    return false;
                }
                order.State = ManualRefundState.Processed;
                result.Result = "处理成功";
            }
            //上传取消退款
            else
            {
                if (string.IsNullOrEmpty(result.Remark))
                {
                    result.Result = "处理失败";
                    result.ErrorMsg = "取消退款必须填写备注";
                    return false;
                }
                order.State = ManualRefundState.Canceled;
            }
            order.RefundTime = result.ProcessTime;
            order.ProcessUserId = task.CreateUserId;
            order.ProcesserName = task.UserName;
            order.ProcessTime = task.CreateTime;
            if (!string.IsNullOrEmpty(result.ReciveAccount))
                order.ReciveThirdId = result.ReciveAccount;
            order.RefundTransactionId = result.TradeNo;
            order.RefundChannel = result.Channel;
            order.RefundSellerId = result.AccountNo;
            result.Result = "处理成功";
            return true;
            // 退款单处理完成
            //ManualRefundCompleted(order).Wait();
        }

        private async Task ProcessOrders(List<ManualRefundOrder> orders)
        {
            //已处理的手动退款单
            var processOrders =
                orders.Where(a => a.State != ManualRefundState.None && a.State != ManualRefundState.Processing).ToList();
            if (processOrders.Count == 0)
                return;
            //应用系统ID
            var aids = processOrders.Select(a => a.PayTarget).Distinct().ToList();
            //已处理的退款单ID
            var oids = processOrders.Select(a => a.Id).ToList();
            var payOids = orders.Select(a => a.OrderNo).ToList();
            var refundOrders = await _refundOrderRepository.GetRefundOrderByIds(oids);
            var accounts = await _accountRepository.GetListAsync(a => aids.Contains(a.ID));
            var payOrders = await _payorderRepository.GetOrdersByNo(payOids);
            var notifys = new List<AppRefundNotifyTaskModel>();
            var logs = new List<OrderLog>();
            foreach (var order in processOrders)
            {
                var refundOrder = refundOrders.FirstOrDefault(a => a.Id == order.Id);
                if (refundOrder == null)
                    continue;
                var payOrder = payOrders.FirstOrDefault(a => a.Id == order.OrderNo);
                var account = accounts.FirstOrDefault(a => a.ID == order.PayTarget);
                await ManualRefundCompleted(order, refundOrder, account, notifys, payOrder, logs);
            }
            if (logs.Count > 0)
                await _orderLogService.InsertMany(logs);
            if (notifys.Count > 0)
                await _notifyTaskRepository.InsertManyAsync(notifys);
        }

        /// <summary>
        /// 手动退款单处理完成
        /// </summary>
        /// <param name="order"></param>
        /// <param name="refundOrder"></param>
        /// <param name="appAccount"></param>
        /// <param name="notifys"></param>
        /// <param name="payOrder"></param>
        /// <returns></returns>
        private async Task ManualRefundCompleted(ManualRefundOrder order, RefundOrder refundOrder,
            AppAccount appAccount, List<AppRefundNotifyTaskModel> notifys, PaymentOrder payOrder, List<OrderLog> logs)
        {
            string channelDetailName = (await payChannelRepository.GetByEnum(order.Channel))?.DetailName;
            // 保存退款单信息,保存手动退款流水
            if (order.State == ManualRefundState.Processed)
            {
                var flow = CreateRefundFlow(order);
                using (var conn = new PayCenterConnection())
                {
                    var tran = conn.BeginTransaction();
                    await conn.UpdateAsync(order, tran);
                    await conn.InsertAsync(flow, tran);
                    tran.Commit();
                }
                await _refundMessageTaskRepository.InsertOrUpdateAsync(new UserRefundMessageTaskModel
                {
                    RefundNo = refundOrder.RefundNo,
                    MallId = refundOrder.MallId,
                    UserId = refundOrder.ApplyUser,
                    AppType = appAccount.Name,
                    Channel = channelDetailName,
                    RefundReason = refundOrder.RefundDes,
                    RetryCount = 0,
                    Amount = order.RefundAmount,
                    RefundApplyTime = refundOrder.CreateTime,
                    RefundContent = refundOrder.RefundDes,
                    RefundTime = DateTime.Now,
                    State = NotifyState.Watting,
                    Interval = GlobalConfigContainerUtil.NotifyInterval,
                    NextRemindTime = DateTime.Now,
                    CreateTime = DateTime.Now
                });
                logs.Add(await _orderLogService.AddManualSuccessLog(refundOrder.PayOrderId, refundOrder.Id, order.Channel, order.ProcessTime, refundOrder.RefundType, false));
            }
            else
            {
                if (order.State == ManualRefundState.Canceled && refundOrder.RefundType == RefundType.Reply)
                {
                    if (payOrder != null)
                    {
                        using (var conn = new PayCenterConnection())
                        {
                            var tran = conn.BeginTransaction();
                            await conn.UpdateAsync(order, tran);
                            await conn.UpdateAsync(payOrder, tran);
                            tran.Commit();
                        }
                    }
                    else
                    {
                        await _orderRepository.UpdateAsync(order);
                    }
                }
                else
                {
                    await _orderRepository.UpdateAsync(order);
                }
                logs.Add(await _orderLogService.AddManualCancelLog(refundOrder.PayOrderId, refundOrder.Id, order.Channel, order.ProcessTime, order.Remark, refundOrder.RefundType, false));
            }
            if (refundOrder.RefundType == RefundType.Reply)
                //添加通知任务
                notifys.Add(CreateRefundNotifyTask(refundOrder, order.State == ManualRefundState.Processed, appAccount?.RefundNotifyHost,
                    appAccount?.RefundNotifyUri, order));
        }
        private AppRefundNotifyTaskModel CreateRefundNotifyTask(RefundOrder order, bool isSuccess, string notifyHost,
          string notifyUrl, ManualRefundOrder manualOrder = null)
        {
            var task = new AppRefundNotifyTaskModel
            {
                ID = Guid.NewGuid().ToString("N"),
                RefundId = order.Id,
                RefundNo = order.RefundNo,
                CreateTime = DateTime.Now,
                Interval = GlobalConfigContainerUtil.NotifyInterval,
                IsSuccess = isSuccess,
                NextNotifyTime = DateTime.Now,
                //NotifyHost = notifyHost,
                NotifyUrl = notifyUrl,
                RefundTime = order.UpdateTime,
                RetryCount = 0,
                State = NotifyState.Watting,
                ErrMsg = order.ErrMsg,
                Channel = order.Channel.ToString(),
            };
            task.SetHost(notifyHost, GlobalConfigContainerUtil.Instance().Tracing.Environment);
            if (manualOrder != null)
            {
                task.ErrMsg = manualOrder.Remark;
                task.TransactionId = manualOrder.RefundTransactionId;
                task.Channel = manualOrder.RefundChannel;
            }
            return task;
        }
        private ManualRefundFlow CreateRefundFlow(ManualRefundOrder order)
        {
            return new ManualRefundFlow
            {
                Id = order.Id,
                AppId = order.PayTarget,
                Channel = order.RefundChannel,
                MallId = order.MallID,
                OrderAmount = order.OrderAmount,
                OrderNo = order.OrderNo,
                RefundAmount = order.RefundAmount,
                RefundFailDes = order.RefundFailDes,
                RefundReson = order.RefundReson,
                RefundSeller = order.RefundSellerId,
                RefundTime = order.RefundTime,
                RefundTransactionId = order.RefundTransactionId,
                TransactionId = order.TransactionId,
                Buyer = order.ReciveThirdId,

                //Processer=order.ProcesserName,
                //ProcessId=order.ProcessUserId,
            };
        }
    }
}
