using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 同步省市区数据
    /// </summary>
    public class RegionSynchronizationRepo : MallSPBaseRepository_Mongo<RegionSynchronization, long>
    {
        /// <summary>
        /// 判断数据是否存在
        /// </summary>
        /// <returns></returns>
        public async Task<bool> IsExists()
        {
            var filter = Filter.Empty;
            var count = await base.CountAsync(filter);
            return count > 0;
        }

        /// <summary>
        /// 查询
        /// </summary>
        /// <returns></returns>
        public async Task<RegionSynchronization> GetEntity()
        {
            var filter = Filter.Empty;
            return await base.GetAsync(filter: filter);
        }

        /// <summary>
        /// 修改数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<RegionSynchronization> Modify_RegionSync(RegionSynchronization entity)
        {
            var filter = Filter.Eq(nameof(RegionSynchronization.ID), entity.ID);
            var update = Update.Set(nameof(RegionSynchronization.RegionUrl), entity.RegionUrl)
                               .Set(nameof(RegionSynchronization.UpdateTime), DateTime.Now)
                               .Set(nameof(RegionSynchronization.Updator), entity.Updator)
                               .Set(nameof(RegionSynchronization.UpdatorID), entity.UpdatorID);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

    }
}
