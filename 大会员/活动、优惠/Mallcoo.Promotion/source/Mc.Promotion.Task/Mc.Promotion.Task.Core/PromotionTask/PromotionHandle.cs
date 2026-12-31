using Mc.Promotion.Task.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Service.PromotionTask
{
    /// <summary>
    /// 活动开始提醒推送任务
    /// </summary>
    public class PromotionHandle:Handle
    {
        #region GetInstance

        private static Lazy<PromotionHandle> _instance = new Lazy<PromotionHandle>(() => new PromotionHandle("PromotionTaskService"));

        public static PromotionHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private PromotionHandle(string serverName)
            : base(serverName)
        { }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            var time = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["PromotionTaskTime"]);
            if(time <= 0)
            {
                time = 60;
            }
            return TimeSpan.FromSeconds(time);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            PromotionTaskService.PromotionJob().Wait();
        }
    }
}
