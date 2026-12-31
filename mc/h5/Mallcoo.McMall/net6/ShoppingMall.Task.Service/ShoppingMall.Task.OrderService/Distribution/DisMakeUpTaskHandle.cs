using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class DisMakeUpTaskHandle:DelHandle
    {

        #region GetInstance

        private static Lazy<DisMakeUpTaskHandle> _instance = new Lazy<DisMakeUpTaskHandle>(() => new DisMakeUpTaskHandle("DisMakeUpTask"));

        public static DisMakeUpTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        private static int excuteCount = 5;
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        private DisMakeUpTaskHandle(string serverName)
            : base(serverName)
        {

        }

        /// <summary>
        /// 重载
        /// </summary>
        /// <param name="serverName"></param>
        public DisMakeUpTaskHandle()
            : base("DisMakeUpTask")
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

                //Loger.GetInstance.LogInfo("DisMakeUpTask is execute");
                //DistributionService.GetInstance.DisMakeUp(excuteCount);
                //swatch.Stop();
                //Loger.GetInstance.LogInfo("【DisMakeUpTask】执行时间:" + swatch.ElapsedMilliseconds.ToString());
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("DisMakeUpTask Error,message：{0}", ex.ToString());
            }
        }

    }
}
