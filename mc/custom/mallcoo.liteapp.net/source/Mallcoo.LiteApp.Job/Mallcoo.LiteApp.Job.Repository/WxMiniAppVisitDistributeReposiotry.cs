using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.Job.Repository
{

    [DependencyIoc(typeof(WxMiniAppVisitDistributeRepository))]
    public class WxMiniAppVisitDistributeRepository : LiteAppBaseRepository_Mongo<WxMiniAppVisitDistribute, long>
    {

    }
    [DependencyIoc(typeof(WxMiniAppVisitDistributeSumRepository))]
    public class WxMiniAppVisitDistributeSumRepository : LiteAppBaseRepository_Mongo<WxMiniAppVisitDistributeSum, long>
    {
        public async Task<List<WxMiniAppVisitDistributeSum>> GetListByDate(DateTime date)
        {
            date = date.Date;
            var filter = Filter.Gte(nameof(WxMiniAppVisitDistributeSum.AccessDate), date) &
                         Filter.Lt(nameof(WxMiniAppVisitDistributeSum.AccessDate), date.AddDays(1)) &
                         Filter.Eq(nameof(WxMiniAppVisitDistributeSum.IsDel), false);
            var result = await this.GetListAsync(filter);
            return result;
        }
    }
}
