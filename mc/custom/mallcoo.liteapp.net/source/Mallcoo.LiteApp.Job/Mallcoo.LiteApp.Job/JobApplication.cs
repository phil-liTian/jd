using Mallcoo.LiteApp.Business;
using Quartz;
using Quartz.Impl;

namespace Mallcoo.LiteApp.Job
{
    public class JobApplication
    {
        IScheduler _sched;
        bool _isRunning = false;
        static Log _log = new Log("JobApplication");

        public bool IsRunning => _isRunning;


        public async Task Start()
        {
            if (!_isRunning)
            {
                _isRunning = true;
                try
                {
                    _log.Info("JobApplication:开始");
                    ISchedulerFactory sf = new StdSchedulerFactory();
                    _sched = await sf.GetScheduler();
                    await _sched.Start();
                }
                catch (Exception ex)
                {
                }
            }

        }


        public void Stop()
        {
            if (_isRunning)
            {
                _isRunning = false;
                try
                {
                    _sched.Shutdown();
                }
                catch
                { }
            }
        }
    }
}
