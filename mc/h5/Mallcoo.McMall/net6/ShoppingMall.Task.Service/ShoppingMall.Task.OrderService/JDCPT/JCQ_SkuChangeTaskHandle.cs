using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
   public  class JCQ_SkuChangeTaskHandle:DelHandle
    {
        #region GetInstance

        private static Lazy<JCQ_SkuChangeTaskHandle> _instance = new Lazy<JCQ_SkuChangeTaskHandle>(() => new JCQ_SkuChangeTaskHandle("JCQ_SkuChangeTask"));

        public static JCQ_SkuChangeTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        private JCQ_SkuChangeTaskHandle(string serverName)
            : base(serverName)
        {

        }
        /// <summary>
        /// 重载
        /// </summary>
        /// <param name="serverName"></param>
        public JCQ_SkuChangeTaskHandle()
            : base("JCQ_SkuChangeTask")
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

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            try
            {
                //开普勒商品暂停销售 2022-12-05
                //Loger.GetInstance.LogInfo("JCQ_SkuChangeTask is execute");
                //System.Threading.Tasks.Task.Run(async () =>
                //{
                //    await JDCPTProductSyncService.JCQ_SkuChange();
                //});
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("JCQ_SkuChangeTask Error,message：{0}", ex.ToString());
            }
        }
    }
}
