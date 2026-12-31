using MallCoo.Framework.MongoDB;
using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Util;

namespace Mc.Tuan.MP.Repository
{
    /// <summary>
    /// 团购变更记录
    /// </summary>
    [DependencyIoc(typeof(TuanOfferLogRepository))]
    public class TuanOfferLogRepository : BaseRepository_Mongo<TuanOfferLog, long>
    {
        /// <summary>
        /// 查询团购分类
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<TuanOfferLog>> GetList(long tuanID)
        {
            var list = await base.GetListAsync(x => x.TuanID == tuanID, null, x => x.ID, SortType.Descending);

            return list;
        }
    }
}
