using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    /// <summary>
    ///  已发货订单超时处理（默认15天）
    /// </summary>
    public class SentOrderHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<SentOrderHandle> _instance = new Lazy<SentOrderHandle>(() => new SentOrderHandle("SentOrder"));

        public static SentOrderHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        private SentOrderHandle(string serverName)
            : base(serverName)
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        public SentOrderHandle()
            : base("SentOrder")
        {

        }

        /// <summary>
        /// 8小时轮询一次
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromMinutes(ConfigHelper.TaskTimes);
        }


        protected override Action ProcessWorkAction
        {
            get { return AcceptOrder; }
        }

        public void AcceptOrder()
        {
            try
            {

                //Stopwatch swat = Stopwatch.StartNew();
                //swat.Start();
                //Loger.GetInstance.LogInfo("Start---AcceptOrder");
                //var service = new OrderService();
                //string orderNo = "";
                //var SentOutOrders = service.GetSentTimeOutOrders();
                //var day = ConfigHelper.OrderAutoAcceptDay * -1;
                //foreach (var sentOutOrder in SentOutOrders)
                //{
                //    try
                //    {
                //        orderNo = sentOutOrder.OrderNo;
                //        service.CompleteOrder(sentOutOrder);
                //        Loger.GetInstance.LogInfo("订单OrderNo:" + sentOutOrder.OrderNo + ",OrderId:" + sentOutOrder.ID + "因已发货超时" + day + "天订单成功");
                //    }
                //    catch (Exception ex)
                //    {
                //        Loger.GetInstance.LogError("已发货超时" + day + "天默认订单失败,OrderNO:" + orderNo + "---" + ex.Message, ex);
                //    }
                //}
                //Loger.GetInstance.LogInfo("Stop---AcceptOrder");
                //swat.Stop();
                //Loger.GetInstance.LogInfo("【AcceptOrder】执行时间:" + swat.ElapsedMilliseconds.ToString());
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex.Message, ex);
            }
        }

    }
}
