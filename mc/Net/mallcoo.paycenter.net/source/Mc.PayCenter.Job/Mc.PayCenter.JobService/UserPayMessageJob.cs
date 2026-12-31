using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.IService;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.Util;
using Quartz;

namespace Mc.PayCenter.JobService
{
    [DisallowConcurrentExecution]
    public class UserPayMessageJob : DistributeJob
    {
        readonly Log _log;
        readonly IMcPayProcess _payProcess;
        readonly IUserPayMessageTaskRepository _repository;
        readonly ICacheService _cacheService;
        static bool _isExecuting = false;
        static int _currentTaskCount = 0;
        static readonly AutoResetEvent AutoReset = new AutoResetEvent(false);
        static int pageSize = 100;

        public UserPayMessageJob()
        {
            var _services = GlobalAppContext.ServicesCollection;
            _payProcess = ObjectFactory.GetInstance<IMcPayProcess>(_services);
            _log = new Log(nameof(UserPayMessageJob));
            _repository = ObjectFactory.GetInstance<IUserPayMessageTaskRepository>(_services);
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
        }
        

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_isExecuting)
                return;
            _isExecuting = true;
            //_log.Info("消息发送开始");
#if DEBUG
            _log.Info($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}  {context.JobDetail.Description} 开始执行");
#endif
            try
            {
                string lastId = "";
                List<UserPayMessageTaskModel> list;
                
                    list = await _repository.GetWaitingTask(pageSize, lastId);
                    if (list.Count > 0)
                    {
                        //_log.Info($"取出消息条数：{list.Count}");
                        //int i = 1;
                        foreach (var taskModel in list)
                        {
                           // _log.Info($"当前任务id:{taskModel.ID},剩余:{list.Count-i}");
                            //i++;
                            UserPayMessageRemind(taskModel);
                            //if (_currentTaskCount >= 1000)
                            //    AutoReset.WaitOne();
                            ////增加任务计数器
                            //Interlocked.Increment(ref _currentTaskCount);
                            //ThreadPool.QueueUserWorkItem(UserPayMessageRemind, taskModel);
                        }
                        lastId = list.Last().ID;
                    }
                
                //int x = 0;
                //while (_currentTaskCount != 0)
                //{
                //    x++;
                //    if (x > 100)
                //    {
                //        _log.Info($"当前任务数:{_currentTaskCount}");
                //        x = 0;
                //    }
                //    Thread.Sleep(200);
                //}
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            finally
            {
               // _log.Info("消息发送完毕");
                _isExecuting = false;
            }
        }

        private async void UserPayMessageRemind(object order)
        {
            try
            {
                var task = order as UserPayMessageTaskModel;
                if (task == null)
                    return;


                //如果未竞争到锁，跳出本次任务
                string distributedLockKey = $"paynotify_{task.ID}";
                TimeSpan distributedLockTime = new TimeSpan(0, 0, 1);
                using (var lockResult = _cacheService.DistributedLock(distributedLockKey, distributedLockTime))
                {
                        //如果未竞争到锁，跳出本次任务
                        if (!lockResult.GetLockResult())
                            return;
                    await _payProcess.UserPayMessage(task);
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
