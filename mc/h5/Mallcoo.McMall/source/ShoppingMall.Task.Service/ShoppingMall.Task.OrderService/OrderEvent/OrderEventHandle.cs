using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.OrderEvent
{
    public class OrderEventHandle:DelHandle
    {
        #region GetInstance

        private static Lazy<OrderEventHandle> _instance = new Lazy<OrderEventHandle>(() => new OrderEventHandle("订单相关节点MQ推送任务"));

        public static OrderEventHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion
        /// <summary>
        /// 每3秒执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private OrderEventHandle(string serverName)
            : base(serverName, 1000 * 10)
        {

        }
        /// <summary>
        /// 重载
        /// </summary>
        public OrderEventHandle()
         : base("订单相关节点MQ推送任务", 1000 * 10)
        {

        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(3);
        }

        protected override Action ProcessWorkAction => ProcessJob;
        private void ProcessJob()
        {
            try
            {
                //Loger.GetInstance.LogInfo("订单相关节点MQ推送任务 is execute");
                //OrderEventService.GetInstance.Job();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("订单相关节点MQ推送任务 Error,message：{0}", ex.ToString());
            }
        }
    }
}
