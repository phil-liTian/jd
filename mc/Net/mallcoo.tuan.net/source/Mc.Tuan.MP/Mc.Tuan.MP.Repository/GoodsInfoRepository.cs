using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Util;

namespace Mc.Tuan.MP.Repository
{
    /// <summary>
    /// 团购券
    /// </summary>
    [DependencyIoc(typeof(GoodsInfoRepository))]
    public class GoodsInfoRepository : BaseRepository_Mongo<GoodsInfo, long>
    {
        /// <summary>
        /// 获取团购的商品信息
        /// </summary>
        /// <param name="tuanId">团购ID</param>
        /// <returns></returns>
        public async Task<List<GoodsInfo>> GetGoodsInfosAsync(long tuanId)
        {
            var filter = Filter.Eq(i => i.TuanId, tuanId);
            var sort = Sort.Ascending(i => i.ID);
            return await base.GetListAsync(filter, sort: sort);
        }
    }
}
