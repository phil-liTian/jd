using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.Job.Repository
{
    /// <summary>
    /// 
    /// </summary>
    [DependencyIoc(typeof(WxMiniAppBatchRepository))]
    public class WxMiniAppBatchRepository : LiteAppBaseRepository_Mongo<WxMiniAppBatch, long>
    {
        /// <summary>
        /// 获取最新批次
        /// </summary>
        /// <returns></returns>
        public async Task<WxMiniAppBatch> GetNewestBatch()
        {
            var filter = Filter.Eq(nameof(WxMiniAppBatch.IsDel), false);
            return await base.GetAsync(filter: filter, sort: Sort.Descending(nameof(WxMiniAppBatch.ID)));
        }
    }
}
