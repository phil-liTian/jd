using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.TaskService.HistoryDataKeep.KeepProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.HistoryDataKeep
{
    /// <summary>
    /// 历史数据留存切割Task
    /// </summary>
    public class DataKeepService
    {
        #region GetInstance
        private static readonly Lazy<DataKeepService> _lazy = new Lazy<DataKeepService>(() => { return new DataKeepService(); });
        public static DataKeepService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private DataKeepService() { }
        #endregion

        /// <summary>
        /// 需要做数据切割的表的执行实例
        /// </summary>
        private static readonly List<IKeep> callList = ObjectFactory.GetInsByInterface<IKeep>();

        /// <summary>
        /// 执行任务
        /// </summary>
        public void Work()
        {
            var nowTime = DateTime.Now;
            //凌晨3点至凌晨8点执行
            if (!(nowTime.Hour >= 3 && nowTime.Hour < 8)) { return; }

            #region 调用处理
            Parallel.ForEach(callList, call => { call.Doit().Wait(); });
            #endregion
        }
    }
}
