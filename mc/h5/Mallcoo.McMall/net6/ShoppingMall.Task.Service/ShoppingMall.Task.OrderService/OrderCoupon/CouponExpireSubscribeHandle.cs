using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class CouponExpireSubscribeHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<CouponExpireSubscribeHandle> _instance = new Lazy<CouponExpireSubscribeHandle>(() => new CouponExpireSubscribeHandle("CouponExpireSubscribeHandle"));

        public static CouponExpireSubscribeHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private CouponExpireSubscribeHandle(string serverName)
            : base(serverName, 1000 * 10)
        {
            
        }
        /// <summary>
        /// 每一分钟执行一次Job 重载
        /// </summary>
        /// <param name="serverName"></param>
        public CouponExpireSubscribeHandle( )
            : base("CouponExpireSubscribeHandle", 1000 * 10)
        {

        }
        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(5);//5s订阅一次
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            try
            {
                //Loger.GetInstance.LogInfo("CouponExpireSubscribeHandle is execute");
                //OrderCouponService.CouponExpireSubscribe();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("CouponExpireSubscribeHandle Error,message：{0}", ex.ToString());
            }
        }
    }
}
