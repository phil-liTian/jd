using Mc.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.Task.Service.Coupon
{
    public class CouponUseDetailHander : Handle
    {
        #region GetInstance

        private static Lazy<CouponUseDetailHander> _instance = new Lazy<CouponUseDetailHander>(() => new CouponUseDetailHander("CouponUseDetailService"));

        public CouponUseDetailHander(string serverName, int intervalMilliseconds = 60000) : base(serverName, intervalMilliseconds)
        {
        }

        public static CouponUseDetailHander GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private CouponUseDetailHander(string serverName)
            : base(serverName)
        {
            //服务启动的时候就去执行一次
            base.isFirst = true;
        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            var time = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["CouponUseTaskTime"]);
            if (time <= 0)
            {
                time = 1;
            }
            return TimeSpan.FromMinutes(time);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            try
            {
                CouponUseDetailService.ExcuteCouponUse().Wait();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex, ex.ToString());
            }
        }
    }
}