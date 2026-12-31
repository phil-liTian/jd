using Mc.Promotion.Task.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Service.PromotionTask
{
    /// <summary>
    /// 自动不通过V2
    /// </summary>
    public class ActivityNotPassHandle : Handle
    {
        #region GetInstance

        private static Lazy<ActivityNotPassHandle> _instance = new Lazy<ActivityNotPassHandle>(() => new ActivityNotPassHandle("ActivityNotPassService"));

        public static ActivityNotPassHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private ActivityNotPassHandle(string serverName)
            : base(serverName)
        { }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            var time = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["PAAutoCheckTaskTime"]);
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
            ActivityNotPassService.ExcuteAuditNotPassJob().Wait();
        }

    }
}
