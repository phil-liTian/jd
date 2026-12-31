using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    /// <summary>
    /// 商品自动开售任务数据补全
    /// </summary>
    public class ProductSaleRemindForDataHandle:DelHandle
    {
        #region GetInstance

        private static Lazy<ProductSaleRemindForDataHandle> _instance = new Lazy<ProductSaleRemindForDataHandle>(() => new ProductSaleRemindForDataHandle("ProductSaleRemindForDataService"));

        public static ProductSaleRemindForDataHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每30秒执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private ProductSaleRemindForDataHandle(string serverName)
            : base(serverName, 10)
        {

        }
        public ProductSaleRemindForDataHandle()
           : base("ProductSaleRemindForDataService", 30)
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
                //Loger.GetInstance.LogInfo("ProductSaleRemindForDataService is execute");
                //ProductSaleRemindForDataService.Job();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("ProductSaleRemindForDataService Error,message：{0}", ex.ToString());
            }
        }
    }
}
