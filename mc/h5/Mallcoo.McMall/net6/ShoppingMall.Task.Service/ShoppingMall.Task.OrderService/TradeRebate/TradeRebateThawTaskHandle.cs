using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class TradeRebateThawTaskHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<TradeRebateThawTaskHandle> _instance = new Lazy<TradeRebateThawTaskHandle>(() => new TradeRebateThawTaskHandle("TradeRebateThawTaskService"));

        public static TradeRebateThawTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private TradeRebateThawTaskHandle(string serverName)
            : base(serverName, 1000 * 10)
        {
            
        }

        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        public TradeRebateThawTaskHandle()
            : base("TradeRebateThawTaskService", 1000 * 10)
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
                //Loger.GetInstance.LogInfo("TradeRebateThawTaskService is execute");
                //TradeRebateThawTaskService.GetInstance.StartThawJob();
                //swatch.Stop();
                //Loger.GetInstance.LogInfo("【TradeRebateThawTaskService】执行时间:" + swatch.ElapsedMilliseconds.ToString());
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("TradeRebateThawTaskService Error,message：{0}", ex.ToString());
            }
        }
    }
}
