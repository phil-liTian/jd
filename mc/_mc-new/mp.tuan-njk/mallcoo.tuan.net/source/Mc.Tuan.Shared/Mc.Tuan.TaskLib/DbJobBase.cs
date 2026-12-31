using Mc.Tuan.Util;

namespace Mc.Tuan.TaskLib
{
    public abstract class DbJobBase<T> where T : class
    {
        /// <summary>
        /// 获取一条任务，并给这条任务DB里加行锁
        /// </summary>
        /// <returns></returns>
        protected abstract Task<T> GetJobTask();

        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected abstract Task<bool> RunTask(T task, CancellationTokenSource token);

        bool _running = false;
        bool _stoped = false;
        readonly AutoResetEvent _completedEvent;
        #region 任务配置
        /// <summary>
        /// 未取到数据时等待时间ms
        /// </summary>
        const int WaitMills = 1000;
        /// <summary>
        /// 任务执行超时时间
        /// </summary>
        const int TimeOutMinutes = 1;
        /// <summary>
        /// 开启线程数
        /// </summary>
        readonly int _concurrentThread;
        /// <summary>
        /// 空闲线程数
        /// </summary>
        int _idleThread = 0;
        #endregion

        protected DbJobBase(int concurrentThread = 20)
        {
            _concurrentThread = concurrentThread;
            _completedEvent = new AutoResetEvent(false);
            _log = new Log(GetType().Name);
        }

        /// <summary>
        /// 日志
        /// </summary>
        Log _log;
        /// <summary>
        /// 开始任务
        /// </summary>
        public void Start()
        {
            if (_running)
                return;
            _stoped = false;
            _running = true;
            _idleThread = 0;
            for (int i = 0; i < _concurrentThread; i++)
            {
                //开启取任务线程
                Task.Factory.StartNew(async () => { await DoJob(); }, TaskCreationOptions.LongRunning);
            }
        }
        /// <summary>
        /// 停止任务
        /// </summary>
        public void Stop()
        {
            try
            {
                if (_stoped)
                    return;
                _stoped = true;
                while (_idleThread < _concurrentThread)
                {
                    _completedEvent.WaitOne();
                }
                _running = false;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }

        /// <summary>
        /// 执行任务线程
        /// </summary>
        /// <returns></returns>
        async Task DoJob()
        {
            try
            {
                while (true)
                {
                    try
                    {
                        var task = await GetJobTask().ConfigureAwait(false);
                        if (task != null)
                        {
                            var cts = new CancellationTokenSource();
                            cts.CancelAfter(TimeSpan.FromMinutes(TimeOutMinutes));

                            TaskRunInfo taskRunInfo = task as TaskRunInfo;
                            if (taskRunInfo != null && taskRunInfo.DelayMills > 0)
                            {
                                await Task.Delay(70);
                            }
                            await RunTask(task, cts);
                        }
                        else
                        {
                            await Task.Delay(WaitMills);
                        }
                    }
                    catch (Exception ex)
                    {
                        _log.Error(ex);
                        await Task.Delay(WaitMills);
                    }
                    if (_stoped)
                    {
                        Interlocked.Increment(ref _idleThread);
                        _completedEvent.Set();
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }

        }

    }
}
