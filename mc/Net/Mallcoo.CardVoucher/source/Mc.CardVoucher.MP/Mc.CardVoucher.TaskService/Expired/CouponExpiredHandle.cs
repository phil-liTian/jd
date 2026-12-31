using System;

namespace Mc.CardVoucher.TaskService
{
    /// <summary>
    /// 券过期服务
    /// </summary>
    public class CouponExpiredHandle : Handle
    {
        #region GetInstance

        private static Lazy<CouponExpiredHandle> _instance = new Lazy<CouponExpiredHandle>(() => new CouponExpiredHandle("【券自动过期服务】"));

        public static CouponExpiredHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="serverName"></param>
        private CouponExpiredHandle(string serverName)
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
            return TimeSpan.FromSeconds(ConfigHelper.CouponExpiredTaskTime);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessCouponExpired; }

        }

        /// <summary>
        /// 调用方法
        /// </summary>
        public void ProcessCouponExpired()
        {
            try
            {
                Mallcoo.Extensions.NLogFactory.Instance.Info("CouponExpiredHandle Job Start");
                CouponExpiredTask.GetInstance.Expire().Wait();
            }
            catch (Exception ex)
            {
                Mallcoo.Extensions.NLogFactory.Instance.Info("CouponExpiredHandle Error，Message：{0}", ex.ToString());
            }
        }
    }
}
