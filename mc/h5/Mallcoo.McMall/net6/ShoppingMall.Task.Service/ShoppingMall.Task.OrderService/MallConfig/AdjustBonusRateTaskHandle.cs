using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class AdjustBonusRateTaskHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<AdjustBonusRateTaskHandle> _instance = new Lazy<AdjustBonusRateTaskHandle>(() => new AdjustBonusRateTaskHandle("AdjustBonusRateTaskTaskService"));

        public static AdjustBonusRateTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private AdjustBonusRateTaskHandle(string serverName)
            : base(serverName, 1000 * 10)
        {
            
        }
        /// <summary>
        /// 每一分钟执行一次Job 重载
        /// </summary>
        /// <param name="serverName"></param>
        public AdjustBonusRateTaskHandle()
            : base("AdjustBonusRateTaskTaskService", 1000 * 10)
        {

        }
        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(10);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            try
            {
                //Loger.GetInstance.LogInfo("AdjustBonusRateTaskService is execute");
                //AdjustBonusRateTaskService.AdjustBonus();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("AdjustBonusRateTaskService Error,message：{0}", ex.ToString());
            }
        }
    }
}
