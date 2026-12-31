using Mc.Promotion.TaskCore.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskWorkerService
{
    /// <summary>
    /// 活动开始提醒推送任务
    /// </summary>
    public class PromotionHandle : BackgroundService
    {
        #region 构造
        private ActivityStartRemindService activityStartRemindService;
        private Timer _timer;
        public PromotionHandle(ActivityStartRemindService activityStartRemindService = null)
        {
            this.activityStartRemindService = activityStartRemindService;
        }
        #endregion


        private async void DoWork(object state)
        {
            await activityStartRemindService.ActivityStart();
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
