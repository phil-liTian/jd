using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.TaskService.PromotionTask
{
    public class ActivityConsumedHandle : Handle
    {
        #region GetInstance

        private static Lazy<ActivityConsumedHandle> _instance = new Lazy<ActivityConsumedHandle>(() => new ActivityConsumedHandle("ActivityConsumedTaskService"));

        public static ActivityConsumedHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每两分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private ActivityConsumedHandle(string serverName)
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
            var time = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ActivityConsumedTaskTime"]);
            if(time <= 0)
            {
                time = 120;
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
                Mc.Log.Log4Helper.GetInstance.Info("ActivityConsumedTaskService is execute");
                ActivityConsumedTaskService.ActivityConsumedJob().Wait();
            }
            catch (Exception ex)
            {
                Mc.Log.Log4Helper.GetInstance.Info("ActivityConsumedTaskService Error,message：{0}", ex.ToString());
            }
        }
    }
}
