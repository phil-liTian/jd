using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class CouponRollbackTaskHandle:DelHandle
    {
        #region GetInstance

        private static Lazy<CouponRollbackTaskHandle> _instance = new Lazy<CouponRollbackTaskHandle>(() => new CouponRollbackTaskHandle("CouponRollbackTaskService"));

        public static CouponRollbackTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion
        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private CouponRollbackTaskHandle(string serverName)
            : base(serverName)
        {

        }
        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        public CouponRollbackTaskHandle()
            : base("CouponRollbackTaskService")
        {

        }
        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            int time = 10;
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
        private void ProcessJob() {
            try
            {
                //Stopwatch swatch = Stopwatch.StartNew();
                //swatch.Start();
                //Loger.GetInstance.LogInfo("CouponRollbackTaskService is execute");
                //CouponRollbackTaskService.GetInstance.StartRollbackJob();
                //swatch.Stop();
                //Loger.GetInstance.LogInfo("【CouponRollbackTaskService】执行时间:" + swatch.ElapsedMilliseconds.ToString());
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("CouponRollbackTaskService Error,message：{0}", ex.ToString());
            }
        }
    }
}
