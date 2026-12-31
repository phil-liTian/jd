using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.ControlSystem.Repository
{
    /// <summary>
    /// 投放渠道仓储
    /// </summary>
    public class PutInChannelRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<PutInChannel, long>
    {
        /// <summary>
        /// 获取全量的渠道集合
        /// </summary>
        /// <returns></returns>
        public async Task<List<PutInChannel>> GetAllList()
        {
            var filter = Filter.Where(x => true);
            var projection = Projection.Include(x => x.ID).Include(x => x.ChannelEnumValue).Include(x => x.Name);

            return await GetListAsync(filter, projection, limit: 1000);
        }
    }
}
