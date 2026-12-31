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
    /// 手动退款
    /// </summary>
    public class ActivityRefundHandle : Handle
    {
        #region GetInstance

        private static Lazy<ActivityRefundHandle> _instance = new Lazy<ActivityRefundHandle>(() => new ActivityRefundHandle("ActivityRefundService"));

        public static ActivityRefundHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private ActivityRefundHandle(string serverName)
            : base(serverName)
        { }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            var time = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ActivityTaskTime"]);
            if (time <= 0 || time>5)
            {
                time = 2;
            }
            return TimeSpan.FromSeconds(time);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            ActivityRefundService.ExcuteJob().Wait();
        }
    }
}
