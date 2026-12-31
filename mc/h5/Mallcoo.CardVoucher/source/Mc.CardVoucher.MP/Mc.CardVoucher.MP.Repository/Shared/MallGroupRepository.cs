using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.MP.Repository.Shared
{
    /// <summary>
    /// 集团仓储
    /// </summary>
    public class MallGroupRepositoryAsync : MallBaseRepositoryAsync_Mongo<Mc.Mall.Entity.MallGroup, long>
    {
        /// <summary>
        /// 获取对应集团基础信息
        /// </summary>
        /// <param name="id">集团ID</param>
        /// <returns></returns>
        public async Task<Mc.Mall.Entity.MallGroup> GetByID(long id)
        {
            var filter = Filter.Where(x => x.ID == id);
            var projection = Projection.Include(x => x.ID).Include(x => x.Name);

            return await GetAsync(filter, projection: projection);
        }
    }
}
