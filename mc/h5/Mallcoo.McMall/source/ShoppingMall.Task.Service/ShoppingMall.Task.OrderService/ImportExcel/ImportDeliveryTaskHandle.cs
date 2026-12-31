using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class ImportDeliveryTaskHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<ImportDeliveryTaskHandle> _instance = new Lazy<ImportDeliveryTaskHandle>(() => new ImportDeliveryTaskHandle("MPMessgaeTaskService"));

        public static ImportDeliveryTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion
        /// <summary>
        /// 每5秒执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private ImportDeliveryTaskHandle(string serverName)
            : base(serverName, 5)
        {

        }

        /// <summary>
        /// 每5秒执行一次Job 重载
        /// </summary>
        /// <param name="serverName"></param>
        public ImportDeliveryTaskHandle()
            : base("MPMessgaeTaskService", 5)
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
                //Loger.GetInstance.LogInfo("ImportDeliveryTaskService is execute");
                //ImportDeliveryTaskService.Job();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("ImportDeliveryTaskService Error,message：{0}", ex.ToString());
            }
        }
    }
}
