using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.Job.Repository
{
    /// <summary>
    /// 
    /// </summary>
    [DependencyIoc(typeof(WxMiniAppAutoUpgradeTaskRepository))]
    public class WxMiniAppAutoUpgradeTaskRepository : LiteAppBaseRepository_Mongo<WxMiniAppAutoUpgradeTask, long>
    {
        public async Task<List<WxMiniAppAutoUpgradeTask>> GetPageAutoUpgradeBatchTask(int pageIndex, int pageSize,
            AutoUpgradeTaskState state)
        {
            var filter = Filter.And(Filter.Eq(nameof(WxMiniAppAutoUpgradeTask.IsDel), false),
                Filter.Lt(nameof(WxMiniAppAutoUpgradeTask.PlanExecuteTime), DateTime.Now),
                Filter.Eq(nameof(WxMiniAppAutoUpgradeTask.State), state));
            var skip = (pageIndex - 1) * pageSize;
            var take = pageSize;
            var result = await this.GetListAsync(filter, null, null, take, skip);
            return result;
        }

        public async Task UpdateState(long taskId, AutoUpgradeTaskState state)
        {
            var filter = Filter.Eq(nameof(WxMiniAppAutoUpgradeTask.ID), taskId);
            var update = Update.Set(nameof(WxMiniAppAutoUpgradeTask.State), state)
                .Set(nameof(WxMiniAppAutoUpgradeTask.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        public async Task UpdateAppIdDataState(long taskId, List<AppIdData> appIdDataList , AutoUpgradeTaskState state = AutoUpgradeTaskState.None)
        {
            var filter = Filter.Eq(nameof(WxMiniAppAutoUpgradeTask.ID), taskId);
            var update = Update.Set(nameof(WxMiniAppAutoUpgradeTask.AppIdDataList), appIdDataList)
                .Set(nameof(WxMiniAppAutoUpgradeTask.LastUpdateTime), DateTime.Now);
            if (state != AutoUpgradeTaskState.None)
            {
                update = update.Set(nameof(WxMiniAppAutoUpgradeTask.State), state);
            }
            await this.UpdateOneAsync(filter, update);
        }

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

        /// <summary>
        /// 获取最新升级版本下，包含某个微信小程序数据状态为审核通过的Task数据
        /// </summary>
        /// <param name="newestRecordId"></param>
        /// <returns></returns>
        public async Task<List<WxMiniAppAutoUpgradeTask>> GetTaskIncludeAuditSuccess(long newestRecordId)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(WxMiniAppAutoUpgradeTask.UpgradeVersionNo), newestRecordId),
                Filter.ElemMatch<AppIdData>(x => x.AppIdDataList, f => f.State == AutoUpgradeTaskState.AuditSuccess)
            );
            var result = await this.GetListAsync(filter);
            return result;
        }

    }
}
