using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
   public  class JDCPTProductSyncHandle:DelHandle
    {
        #region GetInstance

        private static Lazy<JDCPTProductSyncHandle> _instance = new Lazy<JDCPTProductSyncHandle>(() => new JDCPTProductSyncHandle("JDCPTProductSync"));

        public static JDCPTProductSyncHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        private JDCPTProductSyncHandle(string serverName)
            : base(serverName)
        {

        }
        /// <summary>
        /// 重载
        /// </summary>
        /// <param name="serverName"></param>
        public JDCPTProductSyncHandle()
            : base("JDCPTProductSync")
        {

        }
        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromMinutes(5);//五分钟执行一次更新
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            try
            {
                //Loger.GetInstance.LogInfo("JDCPTProductSync is execute");
                //System.Threading.Tasks.Task.Run(async () =>
                //{
                //    await JDCPTProductSyncService.SyncProduct();
                //});
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("JDCPTProductSync Error,message：{0}", ex.ToString());
            }
        }
    }
}
