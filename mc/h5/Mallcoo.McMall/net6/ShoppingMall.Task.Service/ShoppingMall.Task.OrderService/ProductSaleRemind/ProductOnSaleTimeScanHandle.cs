using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    /// <summary>
    /// 自动开启销售时间商品扫描  开始时间小于当前时间 则清除带执行任务数据
    /// </summary>
    public class ProductOnSaleTimeScanHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<ProductOnSaleTimeScanHandle> _instance = new Lazy<ProductOnSaleTimeScanHandle>(() => new ProductOnSaleTimeScanHandle("ProductOnSaleTimeScanService"));

        public static ProductOnSaleTimeScanHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每30秒执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private ProductOnSaleTimeScanHandle(string serverName)
            : base(serverName, 10)
        {

        }
        /// <summary>
        /// 每30秒执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        public ProductOnSaleTimeScanHandle()
            : base("ProductOnSaleTimeScanService", 30)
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
                //Loger.GetInstance.LogInfo("ProductOnSaleTimeScanService is execute");
                //ProductOnSaleTimeScanService.Job();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("ProductOnSaleTimeScanService Error,message：{0}", ex.ToString());
            }
        }
    }
}
