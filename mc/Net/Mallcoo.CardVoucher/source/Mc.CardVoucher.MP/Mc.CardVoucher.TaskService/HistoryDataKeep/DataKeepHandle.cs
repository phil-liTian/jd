using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.HistoryDataKeep
{
    /// <summary>
    /// 历史数据留存切割Task
    /// </summary>
    public class DataKeepHandle : Handle
    {
        #region GetInstance
        private static readonly Lazy<DataKeepHandle> _lazy = new Lazy<DataKeepHandle>(() => { return new DataKeepHandle("历史数据留存切割Task"); });
        public static DataKeepHandle GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private DataKeepHandle(string serviceName) :base(serviceName)
        {
            base.isFirst = false;
        }
        #endregion

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(ConfigHelper.HistoryDataKeepTime);
        }

        /// <summary>
        /// 执行方法
        /// </summary>
        protected override Action ProcessWorkAction
        {
            get
            {
                return KeepWork;
            }
        }

        /// <summary>
        /// 切割数据并留存任务
        /// </summary>
        private void KeepWork()
        {
            try
            {
                Mallcoo.Extensions.NLogFactory.Instance.Info("DataKeepHandle Job Start");
                DataKeepService.GetInstance.Work();
            }
            catch (Exception ex)
            {
                Mallcoo.Extensions.NLogFactory.Instance.Info("DataKeepHandle Error，Message：{0}", ex.ToString());
            }
        }
    }
}
