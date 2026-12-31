using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Core.Order
{
    /// <summary>
    /// 自动更新订单总发送状态任务
    /// </summary>
    public class SendStateHandle : Handle
    {
        #region GetInstance

        private static Lazy<SendStateHandle> _instance = new Lazy<SendStateHandle>(() => new SendStateHandle("订单赠品发送状态自动更新任务"));

        public static SendStateHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private SendStateHandle(string serverName) : base(serverName) { }

        protected override Action ProcessWorkAction
        {
            get
            {
                return ProcessWork;
            }
        }

        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(ConfigHelper.SendStateTime);
        }

        private new void ProcessWork()
        {
            try
            {
                SendStateTask.GetInstance.SendStateUpdate().Wait();
                //Mc.Log.Log4Helper.GetInstance.Info("SendStateHandle job start");
            }
            catch (Exception ex)
            {
                Mc.Log.Log4Helper.GetInstance.Info("SendStateHandle error，{0}", ex);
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
