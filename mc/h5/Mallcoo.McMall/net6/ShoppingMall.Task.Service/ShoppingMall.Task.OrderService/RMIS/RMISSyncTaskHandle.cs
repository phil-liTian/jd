using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class RMISSyncTaskHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<RMISSyncTaskHandle> _instance = new Lazy<RMISSyncTaskHandle>(() => new RMISSyncTaskHandle("RMISSyncTaskService"));

        public static RMISSyncTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每10s执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private RMISSyncTaskHandle(string serverName)
            : base(serverName, 1000 * 10)
        {
            
        }

        /// <summary>
        /// 每10s执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        public RMISSyncTaskHandle()
            : base("RMISSyncTaskService", 1000 * 10)
        {

        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            int time = WebConfig.TradeRebateThawTime;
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

        private void ProcessJob()
        {
            try
            {
                //Stopwatch swatch = Stopwatch.StartNew();
                //swatch.Start();
                //Loger.GetInstance.LogInfo("RMISSyncTaskService is execute");
                //RMISSyncTaskService.GetInstance.StartJob();
                //swatch.Stop();
                //Loger.GetInstance.LogInfo("【RMISSyncTaskService】执行时间:" + swatch.ElapsedMilliseconds.ToString());
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("RMISSyncTaskService Error,message：{0}", ex.ToString());
            }
        }
    }
}
