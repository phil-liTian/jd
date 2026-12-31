using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class BonusReturnHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<BonusReturnHandle> _instance = new Lazy<BonusReturnHandle>(() => new BonusReturnHandle("BonusReturnTaskService"));

        public static BonusReturnHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private BonusReturnHandle(string serverName)
            : base(serverName, 1000 * 10)
        {
            
        }

        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        public BonusReturnHandle()
            : base("BonusReturnTaskService", 1000 * 10)
        {

        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            int time = WebConfig.BonusReturnTaskTime;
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
            //try
            //{
            //    Loger.GetInstance.LogInfo("BonusReturnTaskService is execute");
            //    BonusReturnService.ReturnBonusJob();
            //}
            //catch (Exception ex)
            //{
            //    Loger.GetInstance.LogInfo("BonusReturnTaskService Error,message：{0}", ex.ToString());
            //}
        }
    }
}
