using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System.Collections.Concurrent;

namespace Mc.PayCenter.JobService.NewJob
{
    public abstract class JobBase<TTask> where TTask : TaskBase
    {
        readonly ITaskHistoryRepository _historyRepository;
        /// <summary>
        /// 任务最多并发数
        /// </summary>
        private readonly int _taskConcurrent;
        /// <summary>
        /// 没有任务或达到最高数量任务时等待时间
        /// </summary>
        private readonly int _waitMills;
        bool _running = false;
        bool _stoped = false;
        private int _currentTaskCount = 0;
        readonly AutoResetEvent _waitOneEvent;
        readonly BlockingCollection<TTask> _queue = new BlockingCollection<TTask>();
        /// <summary>
        /// 任务执行超时时间
        /// </summary>
        readonly int _timeOfSeconds = 20;

        /// <summary>
        /// 任务执行间隔时间，一般为0
        /// </summary>
        readonly int _interval = 0;


        readonly string _taskType;
        protected readonly Log _log;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="concurrent">最大并发次数，最多取出*条数据待处理</param>
        /// <param name="waitMills">只要有数据就取，此参数代码取不出来数据的时候，多长间隔时间进行重新取，单位毫秒</param>
        /// <param name="timeOfLock">一般用来锁数据，设置最大间隔时间，单位一般为秒</param>
        /// <param name="interval">极少数业务可能涉及防止并发的设计，所以需要任务最低执行间隔，单位毫秒，默认0</param>
        protected JobBase(IServiceCollection services = null,int concurrent = 20, int waitMills = 200, int timeOfLock = 20, int interval = 0)
        {
            _taskConcurrent = concurrent;
            _waitMills = waitMills;
            _timeOfSeconds = timeOfLock;
            _interval = interval;
            _waitOneEvent = new AutoResetEvent(false);
            _log = new Log(GetType().Name);
            _historyRepository = Util.ObjectFactory.GetInstance<ITaskHistoryRepository>(services);
            _taskType = typeof(TTask).Name;
        }


        /// <summary>
        /// 开始任务
        /// </summary>
        public void Start()
        {
            if (_running)
                return;
            _stoped = false;
            _running = true;
            //开启取任务线程
            _log.Info(this.GetType().Name + "启动！");
            //Console.WriteLine(this.GetType().Name + "启动！");

            Task.Factory.StartNew(async () => { await DoJob(); }, TaskCreationOptions.LongRunning);
            Task.Factory.StartNew(Work, TaskCreationOptions.LongRunning);
        }

        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <returns></returns>
        protected abstract Task<TTask> GetJobTask(int secons);
        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected abstract Task<bool> RunTask(TTask task, CancellationTokenSource token);


        protected abstract Task UnLockTask(TTask task);
        protected abstract Task RemoveTask(TTask task);

        /// <summary>
        /// 执行任务线程
        /// </summary>
        /// <returns></returns>
        async Task DoJob()
        {
            try
            {
                while (!_stopSource.IsCancellationRequested)
                {
                    try
                    {
                        var task = await GetJobTask(_timeOfSeconds).ConfigureAwait(false);
                        if (task != null)
                        {
                            if (_queue.TryAdd(task))
                            {
                                Interlocked.Increment(ref _currentTaskCount);
                            }
                        }
                        else
                        {
                            await Task.Delay(_waitMills);
                        }
                    }
                    catch (Exception ex)
                    {
                        _log.Error(ex);
                        await Task.Delay(_waitMills);
                    }
                    if (_currentTaskCount >= _taskConcurrent)
                    {
                        _waitOneEvent.WaitOne();
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }

        readonly CancellationTokenSource _stopSource = new CancellationTokenSource();
        /// <summary>
        /// 消费端执行任务
        /// </summary>
        /// <returns></returns>
        void Work()
        {
            try
            {
                foreach (var task in _queue.GetConsumingEnumerable(_stopSource.Token))
                {
                    Thread.Sleep(_interval);//这边执行间隔时间
                    var cts = new CancellationTokenSource();
                    cts.CancelAfter(TimeSpan.FromSeconds(_timeOfSeconds));
                    Task.Run(async () =>
                    {
                        try
                        {
                            if (await RunTask(task, cts))
                            {
                                await AddHistory(task);
                                await RemoveTask(task);
                            }
                            else
                            {
                                await UnLockTask(task);
                            }
                        }
                        catch (Exception ex)
                        {
                            _log.Error(ex);
                        }
                        finally
                        {
                            _waitOneEvent.Set();
                            Interlocked.Decrement(ref _currentTaskCount);
                        }
                    }, cts.Token);
                }
            }
            catch (OperationCanceledException ex)
            {
                //任务停止
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }
        /// <summary>
        /// 停止任务
        /// </summary>
        public void Stop()
        {
            _log.Info(this.GetType().Name + "关闭！");
            //Console.WriteLine(this.GetType().Name + "关闭！");
            try
            {
                if (_stoped)
                    return;
                _stoped = true;
                _running = false;
                _stopSource.Cancel();
                while (_currentTaskCount > 0)
                {
                    Thread.Sleep(200);
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }

        private async Task AddHistory(TTask task)
        {
            var history = new TaskHistory
            {
                CreateTime = DateTime.Now,
                TaskType = _taskType,
                TaskString = JsonConvert.SerializeObject(task),
                SearchKey = task.GetSerchKey(),
            };
            await _historyRepository.InsertAsync(history);
        }
    }
}
