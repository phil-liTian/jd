using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.Job.Repository
{

    [DependencyIoc(typeof(WxMiniAppVisitPageReposiotry))]
    public class WxMiniAppVisitPageReposiotry : LiteAppBaseRepository_Mongo<WxMiniAppVisitPage, long>
    {
    }
    [DependencyIoc(typeof(WxMiniAppVisitPageSumRepository))]
    public class WxMiniAppVisitPageSumRepository : LiteAppBaseRepository_Mongo<WxMiniAppVisitPageSum, long>
    {
        public async Task<List<WxMiniAppVisitPageSum>> GetListByDate(DateTime date)
        {
            date = date.Date;
            var filter = Filter.Gte(nameof(WxMiniAppVisitPageSum.AccessDate), date) &
                         Filter.Lt(nameof(WxMiniAppVisitPageSum.AccessDate), date.AddDays(1)) &
                         Filter.Eq(nameof(WxMiniAppVisitPageSum.IsDel), false);
            var result = await this.GetListAsync(filter);
            return result;
        }
    }
}
