using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class InventoryReturnHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<InventoryReturnHandle> _instance = new Lazy<InventoryReturnHandle>(() => new InventoryReturnHandle("InventoryReturn"));

        public static InventoryReturnHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        private InventoryReturnHandle(string serverName)
            : base(serverName)
        {

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        public InventoryReturnHandle()
            : base("InventoryReturn")
        {

        }

        /// <summary>
        /// 8小时轮询一次
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            //return TimeSpan.FromMinutes(1);
            return TimeSpan.FromMinutes(3);
            //return TimeSpan.FromMinutes(ConfigHelper.TaskTimes);
        }


        protected override Action ProcessWorkAction
        {
            get { return ReturnInventory; }
        }


        public void ReturnInventory()
        {
            try
            {
                //Stopwatch swatch = Stopwatch.StartNew();
                //swatch.Start();
                //Loger.GetInstance.LogInfo("Start---ReturnInventory");
                //var service = new InventoryReturnService();
                //var returnInventorys = service.GetInventory();
                //string orderNo = "";
                //foreach (var returnInventory in returnInventorys)
                //{
                //    try
                //    {
                //        orderNo = returnInventory.OrderNo;
                //        service.Return(returnInventory);
                //        Loger.GetInstance.LogInfo("订单OrderNo:" + returnInventory.OrderNo + "进行库存退回成功");
                //    }
                //    catch (Exception ex)
                //    {
                //        Loger.GetInstance.LogError("进行库存退回失败,OrderNo:" + orderNo + "---" + ex.Message, ex);
                //    }
                //}
                //Loger.GetInstance.LogInfo("Stop---ReturnInventory");

                //swatch.Stop();
                //Loger.GetInstance.LogInfo("【ReturnInventory】执行时间:" + swatch.ElapsedMilliseconds.ToString());
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex.Message, ex);
            }
        }
    }
}
