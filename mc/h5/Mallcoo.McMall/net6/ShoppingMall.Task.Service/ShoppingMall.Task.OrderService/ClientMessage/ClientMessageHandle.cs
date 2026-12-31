using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage
{
    public class ClientMessageHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<ClientMessageHandle> _instance = new Lazy<ClientMessageHandle>(() => new ClientMessageHandle("ClientMessageService"));

        public static ClientMessageHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion
        /// <summary>
        /// 每3秒执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private ClientMessageHandle(string serverName)
            : base(serverName, 1000 * 3)
        {

        }

        public ClientMessageHandle()
        : base("ClientMessageService", 1000 * 3)
        {

        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(3);
        }
        protected override Action ProcessWorkAction => ProcessJob;
        private void ProcessJob()
        {
            try
            {
                //Loger.GetInstance.LogInfo("ClientMessageService is execute");
                //ClientMessageService.Job();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("ClientMessageService Error,message：{0}", ex.ToString());
            }
        }
    }
}
