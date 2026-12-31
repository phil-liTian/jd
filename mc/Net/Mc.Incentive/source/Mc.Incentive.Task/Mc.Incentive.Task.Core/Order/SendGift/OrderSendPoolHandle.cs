using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Core.Order.SendGift
{
    /// <summary>
    /// 扫描订单表，并将需要发放赠品的订单添加到任务表中
    /// </summary>
    public class OrderSendPoolHandle : Handle
    {
        #region GetInstance

        private static Lazy<OrderSendPoolHandle> _instance = new Lazy<OrderSendPoolHandle>(() => new OrderSendPoolHandle("满赠待发放赠品的订单压入任务池任务"));

        public static OrderSendPoolHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion
        private OrderSendPoolHandle(string serverName)
            : base(serverName, 10)
        { }
        protected override Action ProcessWorkAction
        {
            get
            {
                return ProcessWork;
            }
        }

        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(ConfigHelper.OrderSendPoolTime);
        }

        private new void ProcessWork()
        {
            try
            {
                //Mc.Log.Log4Helper.GetInstance.Info("OrderSendPoolHandle job start");
                OrderSendPoolTask.GetInstance.SendToPool().Wait();
            }
            catch (Exception ex)
            {
                Mc.Log.Log4Helper.GetInstance.Info("OrderSendPoolHandle error，{0}", ex);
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
