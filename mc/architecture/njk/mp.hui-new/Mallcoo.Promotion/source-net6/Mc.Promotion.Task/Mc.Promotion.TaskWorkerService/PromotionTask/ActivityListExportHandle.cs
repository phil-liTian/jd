using Mc.Promotion.TaskCore.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskWorkerService.PromotionTask
{
    public class ActivityListExportHandle : BackgroundService
    {
        #region 构造
        private readonly ILogger<Worker> _logger;
        private ActivityListExportService activityListExportService;
        private Timer _timer;
        public ActivityListExportHandle(ActivityListExportService activityListExportService, ILogger<Worker> logger)
        {
            this.activityListExportService = activityListExportService;
            _logger = logger;
        }
        #endregion

        private async void DoWork(object state)
        {
            await activityListExportService.Execute();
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
