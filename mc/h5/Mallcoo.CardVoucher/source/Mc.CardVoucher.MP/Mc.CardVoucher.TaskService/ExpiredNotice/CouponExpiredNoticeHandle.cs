using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.ExpiredNotice
{
    /// <summary>
    /// 券过期通知相关业务系统 任务
    /// </summary>
    public class CouponExpiredNoticeHandle : Handle
    {
        #region GetInstance
        private static readonly Lazy<CouponExpiredNoticeHandle> _lazy = new Lazy<CouponExpiredNoticeHandle>(() => { return new CouponExpiredNoticeHandle("CouponExpiredNoticeTask"); });
        public static CouponExpiredNoticeHandle GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private CouponExpiredNoticeHandle(string serverName) : base(serverName)
        {
            base.isFirst = false;
        }
        #endregion

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromMilliseconds(ConfigHelper.CouponExpiredNoticeTime);
        }

        /// <summary>
        /// 执行方法
        /// </summary>
        protected override Action ProcessWorkAction
        {
            get
            {
                return ExpiredNoticeWork;
            }
        }

        private string StartTimeStr => "00:01";
        private string EndTimeStr => "02:00";
        private TimeSpan StartTime => DateTime.Parse(StartTimeStr).TimeOfDay;
        private TimeSpan EndTime => DateTime.Parse(EndTimeStr).TimeOfDay;

        /// <summary>
        /// 券成功领取 消息推送
        /// </summary>
        private void ExpiredNoticeWork()
        {
            try
            {
                #region TODO 应运维要求，临时限制不执行任务的时间段（团购退款单压力太大）
                TimeSpan nowTime = DateTime.Now.TimeOfDay;
                if (nowTime > StartTime && nowTime < EndTime)
                {
                    Mallcoo.Extensions.NLogFactory.Instance.Info("非推送时段不做推送{0} - {1}", StartTimeStr, EndTimeStr);
                    return;
                }
                #endregion

                Mallcoo.Extensions.NLogFactory.Instance.Info("CouponExpiredNoticeHandle Job Start");
                CouponExpiredNoticeService.GetInstance.Work().Wait();
            }
            catch (Exception ex)
            {
                Mallcoo.Extensions.NLogFactory.Instance.Info("CouponExpiredNoticeHandle Error，Message：{0}", ex.ToString());
            }
        }
    }
}
