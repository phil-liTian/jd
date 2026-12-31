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
    /// 自动发放赠品任务
    /// </summary>
    public class SendGiftHandle : Handle
    {
        #region GetInstance

        private static Lazy<SendGiftHandle> _instance = new Lazy<SendGiftHandle>(() => new SendGiftHandle("满赠赠品发放人物"));

        public static SendGiftHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private SendGiftHandle(string serverName) : base(serverName) { }

        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(ConfigHelper.SendGiftTime);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            try
            {
                SendGiftTask.GetInstance.GetOrderSend().Wait();
                //Mc.Log.Log4Helper.GetInstance.Info("SendGiftHandle job start");
            }
            catch (Exception ex)
            {
                Mc.Log.Log4Helper.GetInstance.Error("SendGiftHandle error，{0}", ex);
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
