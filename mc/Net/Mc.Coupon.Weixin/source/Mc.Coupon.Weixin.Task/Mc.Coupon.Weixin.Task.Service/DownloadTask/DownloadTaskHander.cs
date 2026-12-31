using Mc.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.Task.Service.DownloadTask
{
    public class DownloadTaskHander : Handle
    {
        #region GetInstance

        private static Lazy<DownloadTaskHander> _instance = new Lazy<DownloadTaskHander>(() => new DownloadTaskHander("DownloadTaskService"));

        public DownloadTaskHander(string serverName, int intervalMilliseconds = 60000) : base(serverName, intervalMilliseconds)
        {
        }

        public static DownloadTaskHander GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private DownloadTaskHander(string serverName)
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
            var time = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["DownloadTaskTime"]);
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
                DownloadTaskService.ExcuteDownload().Wait();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex, ex.ToString());
            }
        }
    }
}