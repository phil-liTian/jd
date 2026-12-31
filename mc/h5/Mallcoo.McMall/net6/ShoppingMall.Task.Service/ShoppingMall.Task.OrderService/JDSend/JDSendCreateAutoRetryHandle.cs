using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.JDSend
{
    public class JDSendCreateAutoRetryHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<JDSendCreateAutoRetryHandle> _instance = new Lazy<JDSendCreateAutoRetryHandle>(() => new JDSendCreateAutoRetryHandle("JDSendCreateAutoRetryService"));

        public static JDSendCreateAutoRetryHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private JDSendCreateAutoRetryHandle(string serverName)
            : base(serverName, 1000 * 10)
        {
            
        }
        /// <summary>
        /// 每一分钟执行一次Job 重载
        /// </summary>
        /// <param name="serverName"></param>
        public JDSendCreateAutoRetryHandle()
            : base("JDSendCreateAutoRetryService", 1000 * 10)
        {

        }
        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            int time = WebConfig.JDSendCreateRetryTime;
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
                //Loger.GetInstance.LogInfo("JDSendCreateAutoRetryService is execute");
                //JDSendCreateService.GetInstance.AutoCreateJDSendOrder();
                //swatch.Stop();
                //Loger.GetInstance.LogInfo("【JDSendCreateAutoRetryService】执行时间:" + swatch.ElapsedMilliseconds.ToString());
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("JDSendCreateAutoRetryService Error,message：{0}", ex.ToString());
            }
        }
    }
}
