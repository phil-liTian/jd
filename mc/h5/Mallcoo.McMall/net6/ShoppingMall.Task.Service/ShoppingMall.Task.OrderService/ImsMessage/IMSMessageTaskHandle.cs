using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ImsMessage
{
    public class IMSMessageTaskHandle: DelHandle
    {

        #region GetInstance

        private static Lazy<IMSMessageTaskHandle> _instance = new Lazy<IMSMessageTaskHandle>(() => new IMSMessageTaskHandle("IMSMessageTaskService"));

        public static IMSMessageTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion
        /// <summary>
        /// 每5秒执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private IMSMessageTaskHandle(string serverName)
            : base(serverName, 5)
        {

        }

        /// <summary>
        /// 每5秒执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        public IMSMessageTaskHandle()
            : base("IMSMessageTaskService", 5)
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
        protected override Action ProcessWorkAction => ProcessJob;
        private void ProcessJob()
        {
            try
            {
                //Loger.GetInstance.LogInfo("IMSMessageTaskService is execute");
                //IMSMessageTaskService.PublishMessage();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("IMSMessageTaskService Error,message：{0}", ex.ToString());
            }
        }
    }
}
