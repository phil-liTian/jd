using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 渠道商户状态更新任务仓储(新)
    /// </summary>
    [DependencyIoc(typeof(ChannelMerchantStateRenewTaskRepository))]
    public class ChannelMerchantStateRenewTaskRepository : BaseRepositoryAsync<ChannelMerchantStateRenewTask, long>
    {
        /// <summary>
        /// 插入
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task InsertAsync(ChannelMerchantStateRenewTask entity)
        {
            await base.InsertAsync(entity);
        }

        /// <summary>
        /// 查询是否已经下载过
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="minute"></param>
        /// <returns></returns>
        public async Task<bool> IsExists(int channel, int minute)
        {
            var filter =
                Filter.Eq(nameof(ChannelMerchantStateRenewTask.Channel), channel)
                & Filter.Gte(nameof(ChannelMerchantStateRenewTask.CreateTime), DateTime.Now.AddMinutes(-minute)) & Filter.Where(x => x.Status != ChannelMerchantRenewStatus.Failure);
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
