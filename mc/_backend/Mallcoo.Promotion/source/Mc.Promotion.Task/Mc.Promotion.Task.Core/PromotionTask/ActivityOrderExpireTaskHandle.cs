using Mc.Promotion.Task.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Service.PromotionTask
{
    /// <summary>
    /// 过期时间
    /// </summary>
    public class ActivityOrderExpireTaskHandle : Handle
    {
        #region GetInstance

        private static Lazy<ActivityOrderExpireTaskHandle> _instance = new Lazy<ActivityOrderExpireTaskHandle>(() => new ActivityOrderExpireTaskHandle("ActivityOrderExpireTaskService"));

        public static ActivityOrderExpireTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private ActivityOrderExpireTaskHandle(string serverName)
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
            ActivityOrderExpireTaskService.ExcuteExpireJob().Wait();
        }
    }
}
