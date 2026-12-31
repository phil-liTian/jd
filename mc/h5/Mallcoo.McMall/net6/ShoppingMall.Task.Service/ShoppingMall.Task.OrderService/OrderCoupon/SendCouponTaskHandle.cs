using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class SendCouponTaskHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<SendCouponTaskHandle> _instance = new Lazy<SendCouponTaskHandle>(() => new SendCouponTaskHandle("SendCouponTaskService"));

        public static SendCouponTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private SendCouponTaskHandle(string serverName)
            : base(serverName, 1000 * 10)
        {
            
        }

        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        public SendCouponTaskHandle()
            : base("SendCouponTaskService", 1000 * 10)
        {

        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(2);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            try
            {
                //Stopwatch swatch = Stopwatch.StartNew();
                //swatch.Start();
                //Loger.GetInstance.LogInfo("SendCouponTaskService is execute");
                //OrderCouponService.GetInstance.StartSendCoupon();
                //swatch.Stop();
                //Loger.GetInstance.LogInfo("【SendCouponTaskService】执行时间:" + swatch.ElapsedMilliseconds.ToString());
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("SendCouponTaskService Error,message：{0}", ex.ToString());
            }
        }
    }
}
