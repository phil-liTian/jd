using Mc.Log;
using Mc.Promotion.Task.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Service.PromotionTask
{
    /// <summary>
    /// 活动报名自动审核不通过
    /// </summary>
    public class PAAutoCheckHandle : Handle
    {
        #region GetInstance

        private static Lazy<PAAutoCheckHandle> _instance = new Lazy<PAAutoCheckHandle>(() => new PAAutoCheckHandle("PAAutoCheckTaskService"));

        public static PAAutoCheckHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每三分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private PAAutoCheckHandle(string serverName)
            : base(serverName)
        {
            //服务启动的时候就去执行一次
            base.isFirst = false;
        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            var time = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["PAAutoCheckTaskTime"]);
            if(time <= 0)
            {
                time = 180;
            }
            return TimeSpan.FromSeconds(time);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            try
            {
                Log4Helper.GetInstance.Info("PAAutoCheckTaskService is execute");
                PAAutoCheckTaskService.PAAutoCheckJob().Wait();
            }
            catch (Exception ex)
            {
                Log4Helper.GetInstance.Info("PAAutoCheckTaskService Error,message：{0}", ex.ToString());
            }
        }
    }
}
