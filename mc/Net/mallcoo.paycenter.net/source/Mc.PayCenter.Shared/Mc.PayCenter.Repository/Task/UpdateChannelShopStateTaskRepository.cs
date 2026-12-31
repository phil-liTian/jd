using Mc.PayCenter.Entity.Task;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.Task
{
    /// <summary>
    /// 更新渠道商户状态任务仓储(后期删除，使用新得任务)
    /// </summary>
    [DependencyIoc(typeof(UpdateChannelShopStateTaskRepository))]
    public class UpdateChannelShopStateTaskRepository : BaseRepositoryAsync<UpdateChannelShopStateTask, long>
    {
        /// <summary>
        /// 插入
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task InsertAsync(UpdateChannelShopStateTask entity)
        {
            await base.InsertAsync(entity);
        }

        /// <summary>
        /// 查询是否已经下载过
        /// </summary>
        /// <param name="mallid">商场ID</param>
        /// <param name="uid">用户ID</param>
        /// <param name="exportType">下载类型</param>
        /// <param name="minute">排除多少分钟内下载过的</param>
        /// <param name="FilterExp">下载条件</param>
        /// <returns></returns>
        public async Task<bool> IsExists( ApplyMentChannel channel, int minute)
        {
            var filter =
                Filter.Eq(nameof(UpdateChannelShopStateTask.ApplyMentChannel), channel)
                & Filter.Gte(nameof(UpdateChannelShopStateTask.CreateTime), DateTime.Now.AddMinutes(-minute)) & Filter.Where(x => x.Status != UpdateChannelShopStateTaskStatus.Failure);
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
