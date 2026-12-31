using Mc.Promotion.Task.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Service.PromotionTask
{
    /// <summary>
    /// 活动发券任务
    /// </summary>
    public class ActivitySendCouponHandle : Handle
    {
        #region GetInstance

        private static Lazy<ActivitySendCouponHandle> _instance = new Lazy<ActivitySendCouponHandle>(() => new ActivitySendCouponHandle("ActivitySendCouponService"));

        public static ActivitySendCouponHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private ActivitySendCouponHandle(string serverName)
            : base(serverName)
        { }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            var time = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ActivitySendCouponTaskTime"]);
            if (time <= 0)
            {
                time = 1000;
            }
            return TimeSpan.FromMilliseconds(time);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            ActivitySendCouponService.ExcuteSendJob().Wait();
        }

    }
}
