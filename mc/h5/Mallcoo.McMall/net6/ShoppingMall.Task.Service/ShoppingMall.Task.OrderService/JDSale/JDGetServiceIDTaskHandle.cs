using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class JDGetServiceIDTaskHandle:DelHandle
    {
        #region GetInstance

        private static Lazy<JDGetServiceIDTaskHandle> _instance = new Lazy<JDGetServiceIDTaskHandle>(() => new JDGetServiceIDTaskHandle("JDGetServiceIDTaskService"));

        public static JDGetServiceIDTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion
        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private JDGetServiceIDTaskHandle(string serverName)
            : base(serverName)
        {

        }

        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        public JDGetServiceIDTaskHandle()
            : base("JDGetServiceIDTaskService")
        {

        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            int time = 10;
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
        private void ProcessJob() {
            try
            {
                //Stopwatch swatch = Stopwatch.StartNew();
                //swatch.Start();

                //Loger.GetInstance.LogInfo("JDGetServiceIDTaskService is execute");
                //JDGetServiceIDTaskService.GetInstance.JDGetServiceIDTask();

                //swatch.Stop();
                //Loger.GetInstance.LogInfo("【JDGetServiceIDTaskService】执行时间:" + swatch.ElapsedMilliseconds.ToString());
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("JDGetServiceIDTaskService Error,message：{0}", ex.ToString());
            }
        }
    }
}
