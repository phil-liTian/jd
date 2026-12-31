using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Core.Order
{
    /// <summary>
    /// 扫描订单表，并将需要扣除积分的订单添加到任务表中
    /// </summary>
    public class OrderPayPoolHandle : Handle
    {
        #region GetInstance

        private static Lazy<OrderPayPoolHandle> _instance = new Lazy<OrderPayPoolHandle>(() => new OrderPayPoolHandle("满赠订单扣除积分压入任务池"));

        public static OrderPayPoolHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion
        private OrderPayPoolHandle(string serverName) : base(serverName) { }
        protected override Action ProcessWorkAction
        {
            get
            {
                return ProcessWork;
            }
        }

        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(ConfigHelper.OrderPayPoolTime);
        }

        private new void ProcessWork()
        {
            try
            {
                OrderPayPoolTask.GetInstance.PayToPool().Wait();
                //Mc.Log.Log4Helper.GetInstance.Info("OrderPayPoolHandle job start");
            }
            catch (Exception ex)
            {
                Mc.Log.Log4Helper.GetInstance.Info("OrderPayPoolHandle error，{0}", ex);
            }
        }

        protected override Action StopCheckAction
        {
            get
            {
                return null;
            }
        }
    }
}
