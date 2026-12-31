using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Job
{
    /// <summary>
    /// 统一导出服务 Handle
    /// </summary>
    public class ExportUnificationHandle : Handle
    {
        #region GetInstance

        private static Lazy<ExportUnificationHandle> _instance = new Lazy<ExportUnificationHandle>(() => new ExportUnificationHandle("【统一导出服务】"));

        public static ExportUnificationHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="serverName"></param>
        private ExportUnificationHandle(string serverName) : base(serverName) { }

        /// <summary>
        /// 获取执行间隔
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromMilliseconds(ConfigHelper.GetQueueTime);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessResetAwardData; }
        }

        /// <summary>
        /// 调用方法
        /// </summary>
        public void ProcessResetAwardData()
        {
            try
            {
                Util.Log.Info("ExportUnificationHandle Job Start");
                ExportUnificationService.GetInstance.HandleTask().Wait();
            }
            catch (Exception ex)
            {
                Util.Log.Info("ExportUnificationHandle Error，Message：{0}", ex.ToString());
            }
        }
    }
}
