using Mc.CardVoucher.MP.Business;
using Mc.HF.ContractModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.HistoryDataKeep
{
    /// <summary>
    /// 历史数据留存切割任务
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
        public async Task<JobResponse<string>> Work()
        {
            foreach (IKeep keep in callList)
            {
                await keep.Doit();
            }

            return JobResponse.Ok(null, $"共处理 {callList.Count} 张表的数据");
        }
    }
}
