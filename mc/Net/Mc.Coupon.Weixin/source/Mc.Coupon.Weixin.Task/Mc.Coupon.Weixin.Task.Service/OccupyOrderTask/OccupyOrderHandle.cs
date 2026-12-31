using Mc.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.Task.Service.OccupyOrderTask
{
    public class OccupyOrderHandle : Handle
    {
        #region GetInstance

        private static Lazy<OccupyOrderHandle> _instance = new Lazy<OccupyOrderHandle>(() => new OccupyOrderHandle("OccupyOrderService"));

        public OccupyOrderHandle(string serverName, int intervalMilliseconds = 60000) : base(serverName, intervalMilliseconds)
        {
        }

        public static OccupyOrderHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private OccupyOrderHandle(string serverName)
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
            var time = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["OccupyTaskTime"]);
            if (time <= 0)
            {
                time = 300;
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
                OccupyOrderService.ExcuteJob().Wait();
                OccupyOrderService.ExcuteFaildJob().Wait();
                Console.WriteLine("OccupyOrderService is execute");
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex, ex.ToString());
            }
        }
    }
}