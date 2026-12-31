using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
   public class DisAdjustTaskHandle:DelHandle
    {
        #region GetInstance

        private static Lazy<DisAdjustTaskHandle> _instance = new Lazy<DisAdjustTaskHandle>(() => new DisAdjustTaskHandle("DisAdjustTask"));

        public static DisAdjustTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        private DisAdjustTaskHandle(string serverName)
            : base(serverName)
        {

        }

        /// <summary>
        /// 重载
        /// </summary>
        /// <param name="serverName"></param>
        public DisAdjustTaskHandle()
            : base("DisAdjustTask")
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
                //Loger.GetInstance.LogInfo("DisAdjustTask is execute");
                //DistributionService.GetInstance.DisAdjust();
                //swatch.Stop();
                //Loger.GetInstance.LogInfo("【DisAdjustTask】执行时间:" + swatch.ElapsedMilliseconds.ToString());

            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("DisAdjustTask Error,message：{0}", ex.ToString());
            }
        }
    }
}
