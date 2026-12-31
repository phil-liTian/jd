using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.DataAccess.lite
{
    [DependencyIoc(typeof(WxMiniAppVisitDistributeRepository))]
    public class WxMiniAppVisitDistributeRepository : LiteAppBaseRepository_Mongo<WxMiniAppVisitDistribute, long>
    {

        public async Task<List<WxMiniAppVisitDistribute>> GetVisitDistributeData(string appId, DateTime? beginDate, DateTime? endDate)
        {
            var filter = Filter.Eq(nameof(WxMiniAppVisitDistribute.AppId), appId) & Filter.Eq(nameof(WxMiniAppVisitDistribute.IsDel), false);
            if (beginDate.HasValue)
                filter = Filter.And(filter, Filter.Gte(nameof(WxMiniAppVisitDistribute.AccessDate), beginDate.Value));
            if (endDate.HasValue)
                filter = Filter.And(filter, Filter.Lt(nameof(WxMiniAppVisitDistribute.AccessDate), endDate.Value));
            var result = await this.GetListAsync(filter);
            return result;
        }


        /// <summary>
        /// 更新业务和小程序的默认关系
        /// </summary>
        /// <param name="businessMiniApp"></param>
        public async Task<WxMiniAppVisitDistribute> UpdateVisitDistributeData(WxMiniAppVisitDistribute wxMiniAppVisitDistribute)
        {
            var filter = Filter.Eq(nameof(WxMiniAppVisitDistribute.ID), wxMiniAppVisitDistribute.ID);
            var update = Update.Set(nameof(WxMiniAppVisitDistribute.LastUpdateTime), DateTime.Now)
                .Set(nameof(WxMiniAppVisitDistribute.AccessSourceSessionCnt), wxMiniAppVisitDistribute.AccessSourceSessionCnt)
                .Set(nameof(WxMiniAppVisitDistribute.AccessStaytimeInfo), wxMiniAppVisitDistribute.AccessStaytimeInfo)
                .Set(nameof(WxMiniAppVisitDistribute.AccessDepthInfo), wxMiniAppVisitDistribute.AccessDepthInfo);
            return await this.FindOneAndUpdateAsync(filter, update);
        }
    }

    [DependencyIoc(typeof(WxMiniAppVisitDistributeSumRepository))]
    public class WxMiniAppVisitDistributeSumRepository : LiteAppBaseRepository_Mongo<WxMiniAppVisitDistributeSum, long>
    {
        public async Task<List<WxMiniAppVisitDistributeSum>> GetVisitDistributeData(string appId, DateTime? beginDate, DateTime? endDate)
        {
            var filter = Filter.Eq(nameof(WxMiniAppVisitDistributeSum.IsDel), false);
            if (beginDate.HasValue)
                filter = Filter.And(filter, Filter.Gte(nameof(WxMiniAppVisitDistributeSum.AccessDate), beginDate.Value));
            if (endDate.HasValue)
                filter = Filter.And(filter, Filter.Lt(nameof(WxMiniAppVisitDistributeSum.AccessDate), endDate.Value));
            var result = await this.GetListAsync(filter);
            return result;
        }
    }

    [DependencyIoc(typeof(WxMiniAppVisitPageRepository))]
    public class WxMiniAppVisitPageRepository : LiteAppBaseRepository_Mongo<WxMiniAppVisitPage, long>
    {
        public async Task<List<WxMiniAppVisitPage>> GetVisitPageData(string appId, DateTime? beginDate, DateTime? endDate)
        {
            var filter = Filter.Eq(nameof(WxMiniAppVisitPage.AppId), appId) & Filter.Eq(nameof(WxMiniAppVisitPage.IsDel), false);
            if (beginDate.HasValue)
                filter = Filter.And(filter, Filter.Gte(nameof(WxMiniAppVisitPage.AccessDate), beginDate.Value));
            if (endDate.HasValue)
                filter = Filter.And(filter, Filter.Lt(nameof(WxMiniAppVisitPage.AccessDate), endDate.Value));
            var result = await this.GetListAsync(filter);
            return result;
        }
    }

    [DependencyIoc(typeof(WxMiniAppVisitPageSumRepository))]
    public class WxMiniAppVisitPageSumRepository : LiteAppBaseRepository_Mongo<WxMiniAppVisitPageSum, long>
    {
        public async Task<List<WxMiniAppVisitPageSum>> GetVisitPageData(string appId, DateTime? beginDate, DateTime? endDate)
        {
            var filter = Filter.Eq(nameof(WxMiniAppVisitPageSum.IsDel), false);
            if (beginDate.HasValue)
                filter = Filter.And(filter, Filter.Gte(nameof(WxMiniAppVisitPageSum.AccessDate), beginDate.Value));
            if (endDate.HasValue)
                filter = Filter.And(filter, Filter.Lt(nameof(WxMiniAppVisitPageSum.AccessDate), endDate.Value));
            var result = await this.GetListAsync(filter);
            return result;
        }
    }

    [DependencyIoc(typeof(WxMiniAppBehaiverAnalysisRepository))]
    public class WxMiniAppBehaiverAnalysisRepository : LiteAppBaseRepository_Mongo<WxMiniAppBehaiverAnalysis, long>
    {
        public async Task<List<WxMiniAppBehaiverAnalysis>> GetBehaiverAnalysisData(string appId, DateTime? beginDate, DateTime? endDate)
        {
            var filter = Filter.Eq(nameof(WxMiniAppBehaiverAnalysis.AppId), appId) & Filter.Eq(nameof(WxMiniAppBehaiverAnalysis.IsDel), false);
            if (beginDate.HasValue)
                filter = Filter.And(filter, Filter.Gte(nameof(WxMiniAppBehaiverAnalysis.AccessDate), beginDate.Value));
            if (endDate.HasValue)
                filter = Filter.And(filter, Filter.Lt(nameof(WxMiniAppBehaiverAnalysis.AccessDate), endDate.Value));
            var result = await this.GetListAsync(filter);
            return result;
        }
    }
}
