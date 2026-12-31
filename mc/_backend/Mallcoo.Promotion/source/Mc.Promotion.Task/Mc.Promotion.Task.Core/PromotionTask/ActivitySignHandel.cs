using Mc.Promotion.Task.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Service.PromotionTask
{
    /// <summary>
    /// 报名记录导出
    /// </summary>
    public class ActivitySignHandel : Handle
    {
        #region GetInstance

        private static Lazy<ActivitySignHandel> _instance = new Lazy<ActivitySignHandel>(() => new ActivitySignHandel("ActivitySignService"));

        public static ActivitySignHandel GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private ActivitySignHandel(string serverName)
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
            ActivitySignService.ExportSignRecordList().Wait();
        }
    }
}
