using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.BaseRepository.Mongo;
using MongoDB.Driver;

namespace Mc.Content.MP.Repository.Shop
{
    public class ShopRepo: MallSPBaseRepository_Mongo<Mc.Mall.Entity.Shop, long>
    {
        /// <summary>
        /// 通过ShopID集合获取商户信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ShopIDLists"></param>
        /// <returns></returns>
        public async Task<List<Mc.Mall.Entity.Shop>> GetListAsync(long mallID, List<long> ShopIDLists)
        {
            var filter = Filter.Where(x => x.MallID == mallID);

            filter = Filter.And(filter, Filter.Where(x => ShopIDLists.Contains(x.ID)));
            var projection = ShopRepo.Projection.Include(x => x.ID).Include(x => x.Name);
            var list = await GetListAsync(filter, projection: projection);

            return list;
        }

        /// <summary>
        /// 获取商户集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<Mc.Mall.Entity.Shop>,long>> GetShopListAsync(long mallID,long? shopID, List<long> shopIDList = null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status == Mall.Enum.Status.Normal );
            if (shopID.HasValue) {
                filter = Filter.And(filter, Filter.Where(x => x.ID == shopID));
            }
            if (shopIDList != null)
            {
                filter = Filter.And(filter, Filter.Where(x => shopIDList.Contains(x.ID)));
            }

            var sort = Sort.Descending(t => t.ID);
            var count = await CountAsync(filter);
            var list = await GetListAsync(filter, limit: pageSize, skip: (pageIndex - 1) * pageSize, sort: sort);

            return  new Tuple<List<Mall.Entity.Shop>, long>(list,count);
        }

    }
}
