using MallCoo.Framework.MongoDB;
using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(ITuanLogRepository))]
    public class TuanLogRepository : BaseRepository_Mongo<TuanOfferLog, long>, ITuanLogRepository
    {
        public async Task<List<TuanOfferLog>> GetByIdAndVersionAsync(long tuanId, int tuanVersion)
        {
            return await base.GetListAsync(filterExp: l => l.TuanID == tuanId && l.Version <= tuanVersion, sortExp: l => l.Version, sortType:SortType.Ascending);
        }
    }
}
