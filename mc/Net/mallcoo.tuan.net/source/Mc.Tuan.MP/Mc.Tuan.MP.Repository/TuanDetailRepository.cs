using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Util;

namespace Mc.Tuan.MP.Repository
{
    /// <summary>
    /// 团购详情
    /// </summary>
    [DependencyIoc(typeof(TuanDetailRepository))]
    public class TuanDetailRepository : BaseRepository_Mongo<TuanDetail, long>
    {
        public async Task<TuanDetail> GetTuanDetail(long id)
        {
            return await base.GetAsync(id);
        }

        /// <summary>
        /// 变更购买须知
        /// </summary>
        /// <param name="detail"></param>
        /// <returns></returns>
        public async Task<bool> ChangeReadMe(TuanDetail detail)
        {
            var filter = Filter.Eq(nameof(TuanDetail.ID), detail.ID);
            var update = Update.Set(nameof(TuanDetail.Readme), detail.Readme);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

    }
}
