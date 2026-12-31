using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class UnPayRemindHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<UnPayRemindHandle> _instance = new Lazy<UnPayRemindHandle>(() => new UnPayRemindHandle("UnPayRemind"));

        public static UnPayRemindHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        private UnPayRemindHandle(string serverName)
            : base(serverName)
        {

        }
        public UnPayRemindHandle()
           : base("UnPayRemind")
        {

        }

        /// <summary>
        /// 按照配置的频率来轮询
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromMinutes(ConfigHelper.TaskTimes);
        }


        protected override Action ProcessWorkAction
        {
            get { return CancelOrder; }
        }

        public void CancelOrder()
        {
            try
            {
                //Loger.GetInstance.LogInfo("Start---UnpayReminder");
                //var service = new OrderService();
                //string orderNo = "";
                //var timeOutOrders = service.GetUnpayReminderOrders();
                //foreach (var timeOutOrder in timeOutOrders)
                //{
                //    try
                //    {
                //        orderNo = timeOutOrder.OrderNo;
                //        service.UnPayOrderRemind(timeOutOrder);
                //        Loger.GetInstance.LogInfo("订单OrderNo:" + timeOutOrder.OrderNo + ",OrderId:" + timeOutOrder.ID + "因支付超时系统提醒成功");
                //    }
                //    catch (Exception ex)
                //    {
                //        Loger.GetInstance.LogError("支付超时系统提醒失败,OrderNo:" + orderNo + "---" + ex.Message, ex);
                //    }
                //}
                //Loger.GetInstance.LogInfo("Stop---UnpayReminder");
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex.Message, ex);
            }
        }
    }
}
