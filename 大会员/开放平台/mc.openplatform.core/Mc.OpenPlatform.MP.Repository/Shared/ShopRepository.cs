using Mc.OpenPlatform.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.OpenPlatform.MP.Repository.Shared
{
    /// <summary>
    /// 商户信息-异步仓储
    /// </summary>
    public class ShopRepositoryAsync : SPMallBaseRepositoryAsync_Mongo<Mc.Mall.Entity.Shop, long>
    {
        /// <summary>
        /// 获取所有商户 
        /// </summary>
        /// <returns></returns>
        public Task<List<Mc.Mall.Entity.Shop>> GetAll(long mallID, bool isNormal=false)
        {
            var filter = Filter.Empty;
            filter = Filter.And(filter, Filter.Eq(nameof(Mc.Mall.Entity.Shop.MallID), mallID));
            if (isNormal) {
                filter = Filter.And(filter, Filter.Eq(nameof(Mc.Mall.Entity.Shop.Status), Status.Normal));
            }
            
            var projection = Projection.Include(x => x.ID).Include(x => x.Name).Include(x=>x.Status);
            var sort = Sort.Descending(x => x.ID);
            return this.GetListAsync(filter, projection, sort);
        }
    }
}
