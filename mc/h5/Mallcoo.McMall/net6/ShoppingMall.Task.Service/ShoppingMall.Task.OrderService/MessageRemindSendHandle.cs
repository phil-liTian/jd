using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
   public  class MessageRemindSendHandle:DelHandle
    {
        #region GetInstance

        private static Lazy<MessageRemindSendHandle> _instance = new Lazy<MessageRemindSendHandle>(() => new MessageRemindSendHandle("MessageRemindSendService"));

        public static MessageRemindSendHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        private MessageRemindSendHandle(string serverName)
            : base(serverName)
        {

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        public MessageRemindSendHandle()
            : base("MessageRemindSendService")
        {

        }
        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(5);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            //try
            //{
            //    Loger.GetInstance.LogInfo("MessageRemindSendService is execute");
            //    MessageRemindSendService.SendMessageJob();
            //}
            //catch (Exception ex)
            //{
            //    Loger.GetInstance.LogInfo("MessageRemindSendService Error,message：{0}", ex.ToString());
            //}
        }
    }
}
