using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage
{
    public class ClientPickUpStartRemindMsgHandle: DelHandle
    {
        #region GetInstance

        private static Lazy<ClientPickUpStartRemindMsgHandle> _instance = new Lazy<ClientPickUpStartRemindMsgHandle>(() => new ClientPickUpStartRemindMsgHandle("ClientPickUpStartRemindMsgService"));

        public static ClientPickUpStartRemindMsgHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion
        /// <summary>
        /// 每3秒执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private ClientPickUpStartRemindMsgHandle(string serverName)
            : base(serverName, 1000 * 1)
        {

        }
        /// <summary>
        /// 重载
        /// </summary>
        public ClientPickUpStartRemindMsgHandle()
         : base("ClientPickUpStartRemindMsgService", 1000 * 1)
        {

        }
        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(1*3);
        }
        protected override Action ProcessWorkAction => ProcessJob;
        private void ProcessJob()
        {
            try
            {
                //Loger.GetInstance.LogInfo("ClientPickUpStartRemindMsgService is execute");
                //ClientPickUpStartRemindMsgService.Job();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("ClientPickUpStartRemindMsgService Error,message：{0}", ex.ToString());
            }
        }
    }
}
