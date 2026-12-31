using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class MPMessgaeTaskHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<MPMessgaeTaskHandle> _instance = new Lazy<MPMessgaeTaskHandle>(() => new MPMessgaeTaskHandle("MPMessgaeTaskService"));

        public static MPMessgaeTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion
        /// <summary>
        /// 每5秒执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private MPMessgaeTaskHandle(string serverName)
            : base(serverName, 5*1000)
        {

        }


        /// <summary>
        /// 每5秒执行一次Job 重载
        /// </summary>
        /// <param name="serverName"></param>
        public MPMessgaeTaskHandle()
            : base("MPMessgaeTaskService", 5 * 1000)
        {

        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(5);
        }
        protected override Action ProcessWorkAction => ProcessJob;
        private void ProcessJob()
        {
            try
            {
                //Stopwatch swatch = Stopwatch.StartNew();
                //swatch.Start();
                //Loger.GetInstance.LogInfo("MPMessgaeTaskService is execute");
                //MPMessgaeTaskService.GetInstance.SendMPMessage();

                //swatch.Stop();
                //Loger.GetInstance.LogInfo("【MPMessgaeTaskService】执行时间:" + swatch.ElapsedMilliseconds.ToString());
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("MPMessgaeTaskService Error,message：{0}", ex.ToString());
            }
        }
    }
}
