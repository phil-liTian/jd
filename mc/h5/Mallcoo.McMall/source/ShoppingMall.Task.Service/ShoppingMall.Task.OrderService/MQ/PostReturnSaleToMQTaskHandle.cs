using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
   public  class PostReturnSaleToMQTaskHandle:DelHandle
    {
        #region GetInstance

        private static Lazy<PostReturnSaleToMQTaskHandle> _instance = new Lazy<PostReturnSaleToMQTaskHandle>(() => new PostReturnSaleToMQTaskHandle("PostReturnSaleToMQTask"));

        public static PostReturnSaleToMQTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        private PostReturnSaleToMQTaskHandle(string serverName)
            : base(serverName)
        {

        }
        /// <summary>
        /// 重载
        /// </summary>
        /// <param name="serverName"></param>
        public PostReturnSaleToMQTaskHandle()
            : base("PostReturnSaleToMQTask")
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
            try
            {
                //Loger.GetInstance.LogInfo("PostReturnSaleToMQTask is execute");
                //PostReturnSaleToMQTaskService.PostReturnOrdersToMQ();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("PostReturnSaleToMQTask Error,message：{0}", ex.ToString());
            }
        }
    }
}
