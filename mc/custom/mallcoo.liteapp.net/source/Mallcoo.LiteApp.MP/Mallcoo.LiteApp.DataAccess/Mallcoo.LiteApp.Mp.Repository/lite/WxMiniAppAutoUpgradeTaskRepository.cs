using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.DataAccess
{
    /// <summary>
    /// 
    /// </summary>
    [DependencyIoc(typeof(WxMiniAppAutoUpgradeTaskRepository))]
    public class WxMiniAppAutoUpgradeTaskRepository : LiteAppBaseRepository_Mongo<WxMiniAppAutoUpgradeTask, long>
    {
      

        /// <summary>
        /// 获取最新升级版本下，包含某个微信小程序数据Id的任务数据
        /// </summary>
        /// <param name="newestRecordId"></param>
        /// <param name="wxMinAppId"></param>
        /// <returns></returns>
        public async Task<List<WxMiniAppAutoUpgradeTask>> GetTaskIncludeWxMinApp(long newestRecordId, long wxMinAppId)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(WxMiniAppAutoUpgradeTask.UpgradeVersionNo), newestRecordId),
                Filter.ElemMatch<AppIdData>(x => x.AppIdDataList, f => f.Id == wxMinAppId)
            );
            var result = await this.GetListAsync(filter);
            return result;
        }

     

    }
}
