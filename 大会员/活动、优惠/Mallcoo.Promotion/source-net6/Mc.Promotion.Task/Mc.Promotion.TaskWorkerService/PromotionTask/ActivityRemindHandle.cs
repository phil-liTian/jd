using Mc.Promotion.TaskCore.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskWorkerService
{
    /// <summary>
    /// 活动消息提醒
    /// </summary>
    public class ActivityRemindHandle : BackgroundService
    {

        #region 构造
        private ActivityRemindService activityRemindService;
        private Timer _timer;
        public ActivityRemindHandle(ActivityRemindService activityRemindService)
        {
            this.activityRemindService = activityRemindService;
        }
        #endregion

        private async void DoWork(object state)
        {
            await activityRemindService.Execute();
        }
        protected async override Task ExecuteAsync(CancellationToken stoppingToken)
        {
        }
        public override Task StartAsync(CancellationToken cancellationToken)
        {
            _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromSeconds(2));
            return Task.CompletedTask;
        }

        public override Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }
    }
}
