using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.OrderEvent
{
    /// <summary>
    /// 电商sku维度购买事件
    /// </summary>
    public class SkuBoughtEventHandle:DelHandle
    {
        #region GetInstance

        private static Lazy<SkuBoughtEventHandle> _instance = new Lazy<SkuBoughtEventHandle>(() => new SkuBoughtEventHandle("sku维度购买事件"));

        public static SkuBoughtEventHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion
        /// <summary>
        /// 每10秒执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private SkuBoughtEventHandle(string serverName)
            : base(serverName, 1000 * 10)
        {

        }
        /// <summary>
        /// 重载
        /// </summary>
        public SkuBoughtEventHandle()
         : base("sku维度购买事件", 1000 * 10)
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
                //Loger.GetInstance.LogInfo("sku维度购买事件 is execute");
                //SkuBoughtEventService.GetInstance.SkuBoughtSubscribe();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("sku维度购买事件 Error,message：{0}", ex.ToString());
            }
        }
    }
}
