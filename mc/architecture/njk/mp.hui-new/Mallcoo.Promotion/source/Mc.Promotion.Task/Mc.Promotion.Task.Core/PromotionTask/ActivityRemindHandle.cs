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
    /// 提醒信息
    /// </summary>
    public class ActivityRemindHandle : Handle
    {
        #region GetInstance

        private static Lazy<ActivityRemindHandle> _instance = new Lazy<ActivityRemindHandle>(() => new ActivityRemindHandle("ActivityRemindService"));

        public static ActivityRemindHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private ActivityRemindHandle(string serverName)
            : base(serverName)
        { }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            var time = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ActivityRemindTaskTime"]);
            if (time <= 0 || time > 5)
            {
                time = 1;
            }
            return TimeSpan.FromSeconds(time);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            ActivityRemindService.ExcuteJob().Wait();
        }
    }
}
