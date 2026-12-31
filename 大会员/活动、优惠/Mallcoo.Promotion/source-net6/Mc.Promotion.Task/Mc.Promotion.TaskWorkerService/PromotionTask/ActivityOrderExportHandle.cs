using Mc.Promotion.TaskCore.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskWorkerService
{
    /// <summary>
    /// 活动订单导出
    /// </summary>
    public class ActivityOrderExportHandle : BackgroundService
    {
        #region 构造
        private readonly ILogger<Worker> _logger;
        private ActivityOrderExportService activityOrderExportService;
        private Timer _timer;
        public ActivityOrderExportHandle(ActivityOrderExportService activityOrderExportService, ILogger<Worker> logger)
        {
            this.activityOrderExportService = activityOrderExportService;
            _logger = logger;
        }
        #endregion

        private async void DoWork(object state)
        {
            //_logger.LogInformation("ActivityOrderExportHandle_DoWork 1");
            //Task.Run(async () => await activityOrderExportService.Execute());
            await activityOrderExportService.Execute();
            //_logger.LogInformation("ActivityOrderExportHandle_DoWork 2");
        }

        protected async  override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            //var _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromSeconds(2));
            //return Task.CompletedTask;
        }
        public override Task StartAsync(CancellationToken cancellationToken)
        {
           _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromSeconds(2));
            //return base.StartAsync(cancellationToken); 
            return Task.CompletedTask;
        }

        public override Task StopAsync(CancellationToken cancellationToken)
        {
            //return base.StopAsync(cancellationToken);
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }
    }
}
