using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.DataAccess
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
            var recordList = await base.GetListAsync(filter: filter, sort: Sort.Descending(nameof(WxMiniAppAutoUpgradeRecord.ID)));
            if (recordList != null && recordList.Count > 0)
            {
                return recordList.FirstOrDefault();
            }
            return null;
        }
    }
}
