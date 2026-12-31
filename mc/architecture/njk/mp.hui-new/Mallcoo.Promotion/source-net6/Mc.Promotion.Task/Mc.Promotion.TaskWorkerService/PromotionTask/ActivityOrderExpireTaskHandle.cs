using Mc.Promotion.TaskCore.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskWorkerService
{
    /// <summary>
    /// //过期退
    /// </summary>
    public class ActivityOrderExpireTaskHandle : BackgroundService
    {
        #region 构造
        private ActivityOrderExpireTaskService activityOrderExpireTaskService;
        private Timer _timer;
        public ActivityOrderExpireTaskHandle(ActivityOrderExpireTaskService activityOrderExpireTaskService)
        {
            this.activityOrderExpireTaskService = activityOrderExpireTaskService;
        }
        #endregion
        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="state"></param>
        private async void DoWork(object state)
        {
            await activityOrderExpireTaskService.ExcuteExpireJob();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stoppingToken"></param>
        /// <returns></returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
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
