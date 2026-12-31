using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.JDCPT
{
    /// <summary>
    /// 京东开普勒中间商品库信息
    /// </summary>
    public class JDCPTSKuSyncHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<JDCPTSKuSyncHandle> _instance = new Lazy<JDCPTSKuSyncHandle>(() => new JDCPTSKuSyncHandle("JDCPTSKuSync"));

        public static JDCPTSKuSyncHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        private JDCPTSKuSyncHandle(string serverName)
            : base(serverName)
        {

        }
        /// <summary>
        /// 重载
        /// </summary>
        /// <param name="serverName"></param>
        public JDCPTSKuSyncHandle()
            : base("JDCPTSKuSync")
        {

        }
        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromMinutes(1);//1分钟执行一次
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
                //Loger.GetInstance.LogInfo("JDCPSkuSync is execute");
                //TimeSpan nowDt = DateTime.Now.TimeOfDay;
                //TimeSpan workStartDT = DateTime.Parse("04:30:00").TimeOfDay;
                //TimeSpan workEndDT = DateTime.Parse("04:31:00").TimeOfDay;
                //if (nowDt > workStartDT && nowDt < workEndDT)
                //{
                //    System.Threading.Tasks.Task.Run(async () =>
                //    {
                //        await JDCPTProductSyncService.JDCPSkuSync();
                //    });

                //}
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("JDCPSkuSync Error,message：{0}", ex.ToString());
            }
        }
    }
}
