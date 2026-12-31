using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.Job.Repository
{
    /// <summary>
    /// 
    /// </summary>
    [DependencyIoc(typeof(WxMiniAppAutoUpgradeRecordRepository))]
    public class WxMiniAppAutoUpgradeRecordRepository : LiteAppBaseRepository_Mongo<WxMiniAppAutoUpgradeRecord, long>
    {
        /// <summary>
        /// 获取最新记录
        /// </summary>
        /// <returns></returns>
        public async Task<WxMiniAppAutoUpgradeRecord> GetNewestRecord()
        {
            var filter = Filter.Eq(nameof(WxMiniAppAutoUpgradeRecord.IsDel), false);
            return await base.GetAsync(filter: filter, sort: Sort.Descending(nameof(WxMiniAppAutoUpgradeRecord.ID)));
        }
    }
}
