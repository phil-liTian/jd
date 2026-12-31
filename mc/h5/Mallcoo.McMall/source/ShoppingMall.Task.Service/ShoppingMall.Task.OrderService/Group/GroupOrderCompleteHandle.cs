using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Group
{
    /// <summary>
    /// 处理拼团订单需要自动退款的任务
    /// </summary>
    public class GroupOrderCompleteHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<GroupOrderCompleteHandle> _instance = new Lazy<GroupOrderCompleteHandle>(() => new GroupOrderCompleteHandle("GroupOrderCompleteService"));

        public static GroupOrderCompleteHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每10s执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private GroupOrderCompleteHandle(string serverName)
            : base(serverName, 1000 * 10)
        {
            
        }

        /// <summary>
        /// 每10s执行一次Job 重载
        /// </summary>
        /// <param name="serverName"></param>
        public GroupOrderCompleteHandle()
            : base("GroupOrderCompleteService", 1000 * 10)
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
                //Loger.GetInstance.LogInfo("GroupOrderCompleteService is execute");
                //GroupOrderService.GetInstance.AutoCompleteGroupOrder();
                //swatch.Stop();
                //Loger.GetInstance.LogInfo("【GroupOrderCompleteService】执行时间:" + swatch.ElapsedMilliseconds.ToString());
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("GroupOrderCompleteService Error,message：{0}", ex.ToString());
            }
        }
    }
}
