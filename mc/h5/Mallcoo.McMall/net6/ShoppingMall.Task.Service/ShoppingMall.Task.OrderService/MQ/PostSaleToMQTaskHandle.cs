using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
   public  class PostSaleToMQTaskHandle:DelHandle
    {
        #region GetInstance

        private static Lazy<PostSaleToMQTaskHandle> _instance = new Lazy<PostSaleToMQTaskHandle>(() => new PostSaleToMQTaskHandle("PostSaleToMQTask"));

        public static PostSaleToMQTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        private PostSaleToMQTaskHandle(string serverName)
            : base(serverName)
        {

        }
        /// <summary>
        /// 重载
        /// </summary>
        /// <param name="serverName"></param>
        public PostSaleToMQTaskHandle()
            : base("PostSaleToMQTask")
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
                //Loger.GetInstance.LogInfo("PostSaleToMQTask is execute");
                //PostSaleToMQTaskService.PostOrdersToMQ();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("PostSaleToMQTask Error,message：{0}", ex.ToString());
            }
        }
    }
}
