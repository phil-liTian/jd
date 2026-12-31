using Mc.Log;
using System;

namespace Mc.Promotion.Task.Core.BonusTask
{
    /// <summary>
    /// 退还积分任务处理
    /// </summary>
    public class BonusReturnHandle : Handle
    {
        #region GetInstance

        private static Lazy<BonusReturnHandle> _instance = new Lazy<BonusReturnHandle>(() => new BonusReturnHandle("BonusReturnTaskService"));

        public static BonusReturnHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每两分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private BonusReturnHandle(string serverName)
            : base(serverName, 1000 * 60 * 2)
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
            int time = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["BonusReturnTaskTime"]);
            if(time <= 0)
            {
                time = 10;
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
                Log4Helper.GetInstance.Info("BonusReturnTaskService is execute");
                BonusReturnTaskService.ReturnBonusJob().Wait();
            }
            catch (Exception ex)
            {
                Log4Helper.GetInstance.Info("BonusReturnTaskService Error,message：{0}", ex.ToString());
            }
        }
    }
}
