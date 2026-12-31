using Mc.Promotion.TaskCore.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskWorkerService
{
    /// <summary>
    /// 手动退款
    /// </summary>
    public class ActivityRefundHandle : BackgroundService
    {
        #region 构造
        private ActivityRefundService activityRefundService;
        private Timer _timer;
        public ActivityRefundHandle(ActivityRefundService activityRefundService)
        {
            this.activityRefundService = activityRefundService;
        }
        #endregion

        private async void DoWork(object state)
        {
            await activityRefundService.Execute();
        }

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
