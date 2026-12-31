using Mc.OpenPlatform.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository.Shared
{
    /// <summary>
    /// 集团仓储
    /// </summary>
    public class MallGroupRepositoryAsync : SPMallBaseRepositoryAsync_Mongo<Mc.Mall.Entity.MallGroup, long>
    {
        /// <summary>
        /// 获取所有商集团
        /// </summary>
        /// <returns></returns>
        public async Task<List<Mc.Mall.Entity.MallGroup>> GetAll()
        {
            var filter = Filter.Empty;
            var projection = Projection.Include(x => x.ID).Include(x => x.Name);
            var sort = Sort.Descending(x => x.ID);
            return await this.GetListAsync(filter, projection, sort);
        }
    }
}