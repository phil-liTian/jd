using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
   public class DisCreateTaskHandle:DelHandle
    {
        #region GetInstance

        private static Lazy<DisCreateTaskHandle> _instance = new Lazy<DisCreateTaskHandle>(() => new DisCreateTaskHandle("DisCreateTask"));

        public static DisCreateTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        private DisCreateTaskHandle(string serverName)
            : base(serverName)
        {

        }

        /// <summary>
        /// 重载
        /// </summary>
        /// <param name="serverName"></param>
        public DisCreateTaskHandle()
            : base("DisCreateTask")
        {

        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(2);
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
                //Loger.GetInstance.LogInfo("DisCreateTask is execute");
                //DistributionService.GetInstance.DisCreate();
                //swatch.Stop();
                //Loger.GetInstance.LogInfo("【DisCreateTask】执行时间:" + swatch.ElapsedMilliseconds.ToString());
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("DisCreateTask Error,message：{0}", ex.ToString());
            }
        }
    }
}
