using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Task;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Repository.Task;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 执行商户状态更新任务Service
    /// </summary>
    public class ExecuteShopStateTaskService
    {
        /// <summary>
        /// 任务
        /// </summary>
        private UpdateChannelShopStateTaskRepository shopStateTaskRep = new UpdateChannelShopStateTaskRepository();


        private ChannelMerchantStateRenewTaskRepository _merchantStateRep = GlobalAppContext.ServiceProvider.GetRequiredService<ChannelMerchantStateRenewTaskRepository>();

        /// <summary>
        /// 插入
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task InsertAsync(UpdateChannelShopStateTask entity)
        {
            await shopStateTaskRep.InsertAsync(entity: entity);
        }

       /// <summary>
       /// 查询是否执行过
       /// </summary>
       /// <param name="channel"></param>
       /// <param name="minute"></param>
       /// <returns></returns>
        public async Task<bool> IsExists(ApplyMentChannel channel, int minute)
        {
            return await shopStateTaskRep.IsExists(channel, minute);
        }

        /// <summary>
        /// 插入商户状态更新任务
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task InsertMerchantStateRenewTaskAsync(ChannelMerchantStateRenewTask entity)
        {
            await _merchantStateRep.InsertAsync(entity: entity);
        }

        /// <summary>
        /// 查询是否存在更新任务
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="minute"></param>
        /// <returns></returns>
        public async Task<bool> IsExistMerchantStateRenewTask(int channel, int minute)
        {
            return await _merchantStateRep.IsExists(channel, minute);
        }
    }
}
