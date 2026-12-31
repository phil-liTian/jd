using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class ConsumeTaskHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<ConsumeTaskHandle> _instance = new Lazy<ConsumeTaskHandle>(() => new ConsumeTaskHandle("ConsumeTaskService"));

        public static ConsumeTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private ConsumeTaskHandle(string serverName)
            : base(serverName, 1000 * 10)
        {
            
        }
        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        public ConsumeTaskHandle()
            : base("ConsumeTaskService", 1000 * 10)
        {

        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            int time = WebConfig.ConsumeTaskTime;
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
                //Loger.GetInstance.LogInfo("ConsumeTaskService is execute");
                //ConsumeTaskService.GetInstance.StartConsumeJob();

                //swatch.Stop();
                //Loger.GetInstance.LogInfo("【ConsumeTaskService】执行时间:" + swatch.ElapsedMilliseconds.ToString());
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("ConsumeTaskService Error,message：{0}", ex.ToString());
            }
        }
    }
}
