using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    /// <summary>
    /// 商品开售提醒任务
    /// </summary>
    public  class ProductSaleRemindHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<ProductSaleRemindHandle> _instance = new Lazy<ProductSaleRemindHandle>(() => new ProductSaleRemindHandle("ProductSaleRemindService"));

        public static ProductSaleRemindHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每30秒执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private ProductSaleRemindHandle(string serverName)
            : base(serverName, 10)
        {

        }

        /// <summary>
        /// 每30秒执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        public ProductSaleRemindHandle()
            : base("ProductSaleRemindService", 30)
        {

        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(30);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            try
            {
                //Loger.GetInstance.LogInfo("ProductSaleRemindService is execute");
                //ProductSaleRemindService.Job();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("ProductSaleRemindService Error,message：{0}", ex.ToString());
            }
        }
    }
}
