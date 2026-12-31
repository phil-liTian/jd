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
    /// 自动审核通过退款
    /// </summary>
    public class ActivityAutoRefundHandle: Handle
    {
        #region GetInstance

        private static Lazy<ActivityAutoRefundHandle> _instance = new Lazy<ActivityAutoRefundHandle>(() => new ActivityAutoRefundHandle("ActivityAutoRefundService"));

        public static ActivityAutoRefundHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private ActivityAutoRefundHandle(string serverName)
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
            ActivityAutoRefundService.ExcuteJob().Wait();
        }
    }
}
