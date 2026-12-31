using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Group
{
    /// <summary>
    /// 拼团时间到期时，处理未拼团成功的拼团订单：自动成团、自动退款
    /// </summary>
    public class AutoScanGroupOrderHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<AutoScanGroupOrderHandle> _instance = new Lazy<AutoScanGroupOrderHandle>(() => new AutoScanGroupOrderHandle("AutoScanGroupOrderService"));

        public static AutoScanGroupOrderHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每10s执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private AutoScanGroupOrderHandle(string serverName)
            : base(serverName, 1000 * 10)
        {
            
        }

        /// <summary>
        /// 每10s执行一次Job  重载
        /// </summary>
        /// <param name="serverName"></param>
        public AutoScanGroupOrderHandle()
            : base("AutoScanGroupOrderService", 1000 * 10)
        {

        }

        /// <summary>
        /// 设置时间,每10s执行一次Job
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

                //Stopwatch swatch = Stopwatch.StartNew();
                //swatch.Start();
                //Loger.GetInstance.LogInfo("AutoScanGroupOrderService is execute");
                //GroupOrderService.GetInstance.AutoScanGroupOrder();
                //swatch.Stop();
                //Loger.GetInstance.LogInfo("【AutoScanGroupOrderService】执行时间:" + swatch.ElapsedMilliseconds.ToString());
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("AutoScanGroupOrderService Error,message：{0}", ex.ToString());
            }
        }
    }
}
