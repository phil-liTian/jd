using Mc.Promotion.TaskCore.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskWorkerService
{
    /// <summary>
    /// 导出报名记录
    /// </summary>
    public class ActivitySignHandel : BackgroundService
    {
        #region 构造
        private ActivitySignService activitySignService;
        private Timer _timer;
        public ActivitySignHandel(ActivitySignService activitySignService)
        {
            this.activitySignService = activitySignService;
        }
        #endregion

        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="state"></param>
        private async void DoWork(object state)
        {
            await activitySignService.ExportSignRecordList();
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
