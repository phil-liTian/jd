using System.Threading.Tasks;
using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;

namespace Mc.Incentive.Service.Repository.Record
{
    /// <summary>
    /// 用户额外参与机会使用记录表 异步仓储
    /// </summary>
    public class ExtraChanceUseRecordRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<ExtraChanceUseRecord, string>
    {
        /// <summary>
        /// 增加一条用户额外参与机会使用记录
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(ExtraChanceUseRecord entity)
        {
            await InsertAsync(entity);
        }
    }
}