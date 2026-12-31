using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
   public class DisReleaseTaskHandle:DelHandle
    {
        #region GetInstance

        private static Lazy<DisReleaseTaskHandle> _instance = new Lazy<DisReleaseTaskHandle>(() => new DisReleaseTaskHandle("DisReleaseTask"));

        public static DisReleaseTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        private DisReleaseTaskHandle(string serverName= "DisReleaseTask")
            : base(serverName)
        {

        }
        /// <summary>
        /// 重载
        /// </summary>
        /// <param name="serverName"></param>
        public DisReleaseTaskHandle()
            : base("DisReleaseTask")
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

                //Loger.GetInstance.LogInfo("DisReleaseTask is execute");
                //DistributionService.GetInstance.DisRelase();

                //swatch.Stop();
                //Loger.GetInstance.LogInfo("【DisReleaseTask】执行时间:" + swatch.ElapsedMilliseconds.ToString());
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("DisReleaseTask Error,message：{0}", ex.ToString());
            }
        }
    }
}
