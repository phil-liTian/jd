using Mc.Promotion.Task.Core;
using Mc.Promotion.Task.Core.PromotionTask;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Service.PromotionTask
{
    /// <summary>
    /// 活动订单导出
    /// </summary>
    public class ActivityOrderExportHandle : Handle
    {
        #region GetInstance

        private static Lazy<ActivityOrderExportHandle> _instance = new Lazy<ActivityOrderExportHandle>(() => new ActivityOrderExportHandle("ActivityOrderExportService"));

        public static ActivityOrderExportHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private ActivityOrderExportHandle(string serverName)
            : base(serverName)
        { }
        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            var time = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ActivityTaskTime"]);
            if (time <= 0)
            {
                time = 10;
            }
            return TimeSpan.FromSeconds(time);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            ActivityOrderExportService.ExcuteJob().Wait();
        }
    }
}
