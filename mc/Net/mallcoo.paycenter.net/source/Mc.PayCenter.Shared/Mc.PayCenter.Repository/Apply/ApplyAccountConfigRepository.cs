using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using MongoDB.Driver.Builders;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 进件账号配置仓储
    /// </summary>
    [DependencyIoc(typeof(ApplyAccountConfigRepository))]
    public class ApplyAccountConfigRepository : BaseRepositoryAsync<ApplyAccountConfig, long>
    {
        /// <summary>
        /// 获取进件账号配置列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<ApplyAccountConfig>> GetApplyAccountConfigList(IEnumerable<long> ids)
        {
            var filter = Filter.In(nameof(ApplyAccountConfig.ID), ids);
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 更新进件账号配置表
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task<bool> UpdateApplyAccountConfig(ApplyAccountConfig config)
        {
            UpdateDefinitionBuilder<ApplyAccountConfig> Update = new UpdateDefinitionBuilder<ApplyAccountConfig>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                                 .Set(x => x.Updator, config.Updator)
                                 .Set(x => x.ApplyAccountExtend, config.ApplyAccountExtend)
                               .Set(x => x.UpdatorId, config.UpdatorId);
            var result = await (UpdateManyAsync(filterExp: x => x.ID == config.ID, update: update)) != null;
            return result;
        }

        /// <summary>
        /// 更新保证金
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task<bool> EditShopDepositInfo(ApplyAccountConfig config)
        {
            UpdateDefinitionBuilder<ApplyAccountConfig> Update = new UpdateDefinitionBuilder<ApplyAccountConfig>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.ShopDepositType, config.ShopDepositType)
                               .Set(x => x.ShopDepositAmount, config.ShopDepositAmount)
                               .Set(x => x.Updator, config.Updator)
                             .Set(x => x.UpdatorId, config.UpdatorId);

            return await FindOneAndUpdateAsync(filterExp: x => x.ID == config.ID, update: update) != null;
        }

        /// <summary>
        /// 更新进件账号配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task InsertOrUpdateApplyAccountConfig(ApplyAccountConfig config)
        {
            var filter = Filter.Where(x => x.ID == config.ID && x.MallId==config.MallId);
            var origin = await GetAsync(filter);
            if (origin == null)
            {
                await InsertAsync(config);
            }
            else
            {
                await this.FindOneAndUpdateAsync(x => x.ID == config.ID, config);
            }
        }
    }
}
