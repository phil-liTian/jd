using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage
{
    public class ClientPickUpRemindMsgHandle: DelHandle
    {
        #region GetInstance

        private static Lazy<ClientPickUpRemindMsgHandle> _instance = new Lazy<ClientPickUpRemindMsgHandle>(() => new ClientPickUpRemindMsgHandle("ClientPickUpRemindMsgService"));

        public static ClientPickUpRemindMsgHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion
        /// <summary>
        /// 每3秒执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private ClientPickUpRemindMsgHandle(string serverName)
            : base(serverName, 1000 * 1)
        {

        }
        /// <summary>
        /// 重载
        /// </summary>
        public ClientPickUpRemindMsgHandle( )
         : base("ClientPickUpRemindMsgService", 1000 * 1)
        {

        }
        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(1);
        }
        protected override Action ProcessWorkAction => ProcessJob;
        private void ProcessJob()
        {
            try
            {
                //Loger.GetInstance.LogInfo("ClientPickUpRemindMsgService is execute");
                //ClientPickUpRemindMsgService.Job();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("ClientPickUpRemindMsgService Error,message：{0}", ex.ToString());
            }
        }
    }
}
