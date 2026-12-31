using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(ITuanDetailRepository))]
    public class TuanDetailRepository : BaseRepository_Mongo<TuanDetail, long>, ITuanDetailRepository
    {
        public async Task<TuanDetail> GetTuanDetail(long id)
        {
            return await base.GetAsync(id);
        }

        public Task<List<TuanDetail>> GetTuanDetailByIds(IEnumerable<long> ids)
        {
            return GetListAsync(t => ids.Contains(t.ID));
        }
    }
}
