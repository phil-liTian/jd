using Mc.Promotion.TaskCore.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskWorkerService.PromotionTask
{
    /// <summary>
    /// 任务自动退款
    /// </summary>
    public class ActivityAutoExpiredRefundServiceHandle : BackgroundService
    {
        #region 构造
        private ActivityAutoExpiredRefundService activityAutoExpiredRefundService;
        private Timer _timer;
        public ActivityAutoExpiredRefundServiceHandle(ActivityAutoExpiredRefundService activityAutoExpiredRefundService)
        {
            this.activityAutoExpiredRefundService = activityAutoExpiredRefundService;
        }
        #endregion

        private async void DoWork(object state)
        {
            await activityAutoExpiredRefundService.Execute();
        }

        protected async override Task ExecuteAsync(CancellationToken stoppingToken)
        {
        }
        public override Task StartAsync(CancellationToken cancellationToken)
        {
            _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromSeconds(5));
            return Task.CompletedTask;
        }

        public override Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

    }
}
