using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.OrderCoupon
{
   public  class OrderCouponUseHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<OrderCouponUseHandle> _instance = new Lazy<OrderCouponUseHandle>(() => new OrderCouponUseHandle("OrderCouponUseService"));

        public static OrderCouponUseHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private OrderCouponUseHandle(string serverName)
            : base(serverName, 1000 * 10)
        {

        }

        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        public OrderCouponUseHandle()
            : base("OrderCouponUseService", 1000 * 10)
        {

        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(10);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            try
            {
                //Loger.GetInstance.LogInfo("OrderCouponUseService is execute");
                //OrderCouponUseService.GetInstance.CouponUseSubscribe();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("OrderCouponUseService Error,message：{0}", ex.ToString());
            }
        }
    }
}
