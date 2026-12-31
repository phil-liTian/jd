using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Job
{
    public class UnFreezeHandle : Handle
    {

        #region GetInstance

        private static Lazy<UnFreezeHandle> _instance = new Lazy<UnFreezeHandle>(() => new UnFreezeHandle("【券解冻服务】"));

        public static UnFreezeHandle GetInstance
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
        private UnFreezeHandle(string serverName)
            : base(serverName)
        {

        }

        /// <summary>
        /// 获取执行间隔
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromMilliseconds(ConfigHelper.UnFreezeTime);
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
            UnFreezeService ufs = new UnFreezeService();
            ufs.Start().Wait();
        }
    }
}
