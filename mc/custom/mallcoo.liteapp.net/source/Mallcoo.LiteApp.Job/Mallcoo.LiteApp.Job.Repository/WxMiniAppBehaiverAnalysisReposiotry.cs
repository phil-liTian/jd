using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.Job.Repository
{
    [DependencyIoc(typeof(WxMiniAppBehaiverAnalysisRepository))]
    public class WxMiniAppBehaiverAnalysisRepository : LiteAppBaseRepository_Mongo<WxMiniAppBehaiverAnalysis, long>
    {
        public async Task<List<WxMiniAppBehaiverAnalysis>> GetListByDate(DateTime date)
        {
            date = date.Date;
            var filter = Filter.Gte(nameof(WxMiniAppBehaiverAnalysis.AccessDate), date) &
                         Filter.Lt(nameof(WxMiniAppBehaiverAnalysis.AccessDate), date.AddDays(1)) &
                         Filter.Eq(nameof(WxMiniAppBehaiverAnalysis.IsDel), false);
            var result = await this.GetListAsync(filter);
            return result;
        }
    }
}
