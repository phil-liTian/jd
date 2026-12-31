using Mc.Promotion.Task.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Service.PromotionTask
{
    /// <summary>
    /// 活动退券退积分退库存任务
    /// </summary>
    public class ActivityHandle : Handle
    {
        #region GetInstance

        private static Lazy<ActivityHandle> _instance = new Lazy<ActivityHandle>(() => new ActivityHandle("ActivityTaskService"));

        public static ActivityHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private ActivityHandle(string serverName)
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
            ActivityTaskService.ExcuteJob().Wait();
        }

    }
}
