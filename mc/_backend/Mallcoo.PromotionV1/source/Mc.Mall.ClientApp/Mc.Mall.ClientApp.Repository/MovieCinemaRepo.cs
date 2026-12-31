using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 商场电影院(MallBaseRepository_Mongo)
    /// </summary>
    public class MovieCinemaRepo : MallBaseRepository_Mongo<MovieCinema, long>
    {
        /// <summary>
        /// 获取电影院配置信息
        /// </summary>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public async Task<MovieCinema> GetByShopIDAsync(long shopID)
        {
            var filter = Filter.And(Filter.Where(x => x.ShopID == shopID));
            return await base.GetAsync(filter);
        }

        /// <summary>
        /// 获取电影院配置信息列表
        /// </summary>
        /// <param name="shopIDList">商户ID集合</param>
        /// <returns></returns>
        public async Task<List<MovieCinema>> GetListByShopIDList(IEnumerable<long> shopIDList)
        {
            var filter = Filter.And(Filter.Where(x => shopIDList.Contains(x.ShopID)));
            return await base.GetListAsync(filter);
        }
    }
}
