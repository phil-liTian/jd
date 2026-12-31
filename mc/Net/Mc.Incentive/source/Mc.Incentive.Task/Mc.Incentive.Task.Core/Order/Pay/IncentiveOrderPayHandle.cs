using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;


namespace Mc.Incentive.Task.Core.Order
{
    /// <summary>
    /// 订单积分扣除任务
    /// </summary>
    public class IncentiveOrderPayHandle : Handle
    {
        #region GetInstance

        private static Lazy<IncentiveOrderPayHandle> _instance = new Lazy<IncentiveOrderPayHandle>(() => new IncentiveOrderPayHandle("满赠订单扣除积分服务"));

        public static IncentiveOrderPayHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private IncentiveOrderPayHandle(string serverName) : base(serverName) { }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(ConfigHelper.IncentiveOrderPayTime);
        }

        private void ProcessJob()
        {
            try
            {
                IncentiveOrderPayTask.GetInstance.GetOrderPay().Wait();
                //Mc.Log.Log4Helper.GetInstance.Info("IncentiveOrderPayHandle job start");
            }
            catch (Exception ex)
            {
                Mc.Log.Log4Helper.GetInstance.Info("IncentiveOrderPayHandle Error，{0}", ex);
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
