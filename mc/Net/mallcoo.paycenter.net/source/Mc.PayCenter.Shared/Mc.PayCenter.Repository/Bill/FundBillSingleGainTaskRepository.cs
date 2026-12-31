using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 资金账单单词获取任务仓储
    /// </summary>
    [DependencyIoc(typeof(FundBillSingleGainTaskRepository))]
    public class FundBillSingleGainTaskRepository : BaseRepositoryAsync<FundBillSingleGainTask, long>
    {
        /// <summary>
        /// 判重
        /// </summary>
        /// <param name="spMchId"></param>
        /// <param name="channel"></param>
        /// <param name="billDate"></param>
        /// <param name="mchNo"></param>
        /// <returns></returns>
        public async Task<bool> IsExists(long spMchId, int channel, string billDate, string mchNo)
        {
            var filter = Filter.Where(x => x.SPMchId == spMchId && x.Channel == channel && x.BillDate == billDate && x.MchNo == mchNo);

            var list = await base.GetListAsync(filter: filter);
            if (list != null && list.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
