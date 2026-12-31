using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage
{
    public class ClientMsgHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<ClientMsgHandle> _instance = new Lazy<ClientMsgHandle>(() => new ClientMsgHandle("ClientMsgService"));

        public static ClientMsgHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion
        /// <summary>
        /// 每3秒执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private ClientMsgHandle(string serverName)
            : base(serverName, 1000 * 1)
        {

        } 

        /// <summary>
        /// 重载
        /// </summary>
        /// <param name="serverName"></param>
        public ClientMsgHandle()
            : base("ClientMsgService", 1000 * 1)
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
                //Loger.GetInstance.LogInfo("ClientMsgService is execute");
                //ClientMsgService.Job();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("ClientMsgService Error,message：{0}", ex.ToString());
            }
        }
    }
}
