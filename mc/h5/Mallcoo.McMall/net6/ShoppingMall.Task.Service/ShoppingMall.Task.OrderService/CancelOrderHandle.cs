using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class CancelOrderHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<CancelOrderHandle> _instance = new Lazy<CancelOrderHandle>(() => new CancelOrderHandle("CancelOrder"));

        public static CancelOrderHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        private CancelOrderHandle(string serverName)
            : base(serverName)
        {

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        public CancelOrderHandle()
            : base("订单取消任务")
        {

        }
        /// <summary>
        /// 1分钟执行一次
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            //return TimeSpan.FromMinutes(1);
            return TimeSpan.FromSeconds(5);
        }


        protected override Action ProcessWorkAction
        {
            get { return CancelOrder; }
        }

        public void CancelOrder()
        {
            try
            {
                //Stopwatch swat = Stopwatch.StartNew();
                //swat.Start();
                //Loger.GetInstance.LogInfo($"Start---订单取消任务---{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");
                //var service = new OrderService();
                //string orderNo = "";
                //var timeOutOrders = service.GetNormalUnpayTimeOutOrders();
                //Loger.GetInstance.LogInfo($"【订单取消任务】当前需要执行取消{timeOutOrders.Count}条超时未支付订单");
                //foreach (var timeOutOrder in timeOutOrders)
                //{
                //    try
                //    {
                //        orderNo = timeOutOrder.OrderNo;
                //        service.CancelOrder(timeOutOrder);
                //        Loger.GetInstance.LogInfo("【订单取消任务】订单OrderNo:" + timeOutOrder.OrderNo + ",OrderId:" + timeOutOrder.ID + "因支付超时系统关闭成功");

                //        service.DelUnPayOrderCancelTask(new List<long> { timeOutOrder.ID });
                //    }
                //    catch (Exception ex)
                //    {
                //        Loger.GetInstance.LogError("【订单取消任务】支付超时系统关闭失败,OrderNo:" + orderNo + "---" + ex.Message, ex);
                //    }
                //}
                //Loger.GetInstance.LogInfo($"Stop---订单取消任务---{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");
                //swat.Stop();
                //Loger.GetInstance.LogInfo("【订单取消任务】执行时间:" + swat.ElapsedMilliseconds.ToString());
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex.Message, ex);
            }
        }
    }
}
