using Mc.Promotion.TaskCore.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskWorkerService
{
    /// <summary>
    /// 自动不通过
    /// </summary>
    public class ActivityNotPassHandle : BackgroundService
    {
        #region 构造
        private ActivityNotPassService activityNotPassService;
        private Timer _timer;
        public ActivityNotPassHandle(ActivityNotPassService activityNotPassService)
        {
            this.activityNotPassService = activityNotPassService;
        }
        #endregion


        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="state"></param>
        private async void DoWork(object state)
        {
            await activityNotPassService.ExcuteAuditNotPassJob();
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
