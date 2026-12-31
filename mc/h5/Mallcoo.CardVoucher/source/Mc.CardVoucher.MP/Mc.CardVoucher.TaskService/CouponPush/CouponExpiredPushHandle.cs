using System;

namespace Mc.CardVoucher.TaskService
{
    /// <summary>
    /// 券过期消息推送服务
    /// </summary>
    public class CouponExpiredPushHandle : Handle
    {
        #region GetInstance

        private static Lazy<CouponExpiredPushHandle> _instance = new Lazy<CouponExpiredPushHandle>(() => new CouponExpiredPushHandle("【券过期消息推送服务】"));

        public static CouponExpiredPushHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 调用时间点
        /// </summary>
        public TimeSpan[] TaskTimes { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="serverName"></param>
        private CouponExpiredPushHandle(string serverName)
            : base(serverName)
        {
            this.isFirst = false;
        }

        /// <summary>
        /// 获取执行间隔
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromMilliseconds(ConfigHelper.GetPushQueueTime);

        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessCouponExpiredPush; }

        }

        /// <summary>
        /// 调用方法
        /// </summary>
        public void ProcessCouponExpiredPush()
        {
            //Log4Helper.GetInstance.Info("券过期消息推送服务开始执行");
            CouponExpiredPushService ces = new CouponExpiredPushService();
            ces.Start().Wait();
        }
    }
}
