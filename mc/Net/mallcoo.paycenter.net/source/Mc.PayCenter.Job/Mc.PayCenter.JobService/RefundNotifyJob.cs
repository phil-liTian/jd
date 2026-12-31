using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.IService;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.Util;
using Quartz;

namespace Mc.PayCenter.JobService
{
    [DisallowConcurrentExecution]
    public class RefundNotifyJob:DistributeJob
    {
        readonly IAppRefundNotifyTaskRepository _repository;
        readonly IMcPayProcess _payProcess;
        readonly Log _log;
        static bool _isExecuting = false;
        readonly ICacheService _cacheService;
        static int _currentTaskCount = 0;
        static readonly AutoResetEvent AutoReset = new AutoResetEvent(false);
        static int pageSize = 100;

        public RefundNotifyJob()
        {
            var _services = GlobalAppContext.ServicesCollection;
            _payProcess = ObjectFactory.GetInstance<IMcPayProcess>(_services);
            _log = new Log(nameof(RefundNotifyJob));
            _repository = ObjectFactory.GetInstance<IAppRefundNotifyTaskRepository>(_services);
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
        }

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_isExecuting)
                return;
            _isExecuting = true;
#if DEBUG
            _log.Info($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}  {context.JobDetail.Description} 开始执行");
#endif
            try
            {
                string lastId = "";
             

                    if (_currentTaskCount >= pageSize)
                        AutoReset.WaitOne();
                    var list = await _repository.GetWaitingTask(pageSize-_currentTaskCount,lastId);
                    if (list.Count > 0)
                    {
                        foreach (var item in list)
                        {
                            //增加任务计数器
                            Interlocked.Increment(ref _currentTaskCount);
                            ThreadPool.QueueUserWorkItem(RefundNotify, item);
                        }
                    }
               
                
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
        private async void RefundNotify(object order)
        {
            try
            {
                var task = order as AppRefundNotifyTaskModel;
                if (task == null)
                    return;


                //如果未竞争到锁，跳出本次任务
                string distributedLockKey = $"refundnotify_{task.ID}";
                TimeSpan distributedLockTime = new TimeSpan(0, 0, 1);
                using (var lockResult = _cacheService.DistributedLock(distributedLockKey, distributedLockTime))
                {
                    //如果未竞争到锁，跳出本次任务
                    if (!lockResult.GetLockResult())
                        return;
                    await _payProcess.RefundNotifyApp(task);
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            finally
            {
                //任务执行完成或异常，减计数器，并通知主线程可以继续放入任务到线程池
                Interlocked.Decrement(ref _currentTaskCount);
                AutoReset.Set();
            }
        }
    }
}
