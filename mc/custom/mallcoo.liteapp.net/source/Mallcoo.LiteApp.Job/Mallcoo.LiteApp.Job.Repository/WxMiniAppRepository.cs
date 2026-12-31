using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.Job.Repository
{
    /// <summary>
    /// 小程序
    /// </summary>
    [DependencyIoc(typeof(WxMiniAppRepository))]
    public class WxMiniAppRepository : LiteAppBaseRepository_Mongo<WxMiniApp, long>
    {
        /// <summary>
        /// 小程序列表查询
        /// </summary>
        /// <returns></returns>
        public async Task<List<WxMiniApp>> GetWxMiniApps(int pageIndex, int pageSize)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.IsDel), false);
            var skip = (pageIndex - 1) * pageSize;
            var take = pageSize;
            var sort = Sort.Descending(nameof(WxMiniApp.ID));
            var result = await this.GetListAsync(filter, null, sort, take, skip);
            return result;
        }

        public async Task<List<WxMiniApp>> GetAllWxMiniApps()
        {
            var filter = Filter.Eq(nameof(WxMiniApp.IsDel), false);
            var result = await this.GetListAsync(filter);
            return result;
        }

        public async Task<List<WxMiniApp>> GetSubmitAuditWxMiniApps(int pageIndex, int pageSize)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.IsDel), false) & Filter.Eq(nameof(WxMiniApp.CurrentState), ReleaseState.SubmitAudit);
            var skip = (pageIndex - 1) * pageSize;
            var take = pageSize;
            var sort = Sort.Descending(nameof(WxMiniApp.ID));
            var result = await this.GetListAsync(filter, null, sort, take, skip);
            return result;
        }

        /// <summary>
        /// 获取可以自动发布的数据
        /// </summary>
        /// <param name="wxMinAppIds"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<WxMiniApp>> GetPageAutoUpgradeAuditSuccessWxMiniApps(List<long> wxMinAppIds, int pageIndex, int pageSize, string upgradeVersion)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.IsDel), false) & Filter.Eq(nameof(WxMiniApp.IsJoinAutoUpgrade), true) & Filter.Eq(nameof(WxMiniApp.CurrentState), ReleaseState.AuditSuccess) & Filter.In(nameof(WxMiniApp.ID), wxMinAppIds) & Filter.Eq(nameof(WxMiniApp.CurrentVersion), upgradeVersion);
            var skip = (pageIndex - 1) * pageSize;
            var take = pageSize;
            var sort = Sort.Descending(nameof(WxMiniApp.ID));
            var result = await this.GetListAsync(filter, null, sort, take, skip);
            return result;
        }

        /// <summary>
        /// 获取所有加入自动升级的微信小程序数据，而且状态不是审核中，审核中的，不能中断当前流程进入自动升级流程,
        /// 注意线上版本不能为空（说明发布过版本，当前正在进行第一次发版的数据，第一次发版数据，不进行自动升级），而且要是正式版本
        /// </summary>
        /// <returns></returns>
        public async Task<List<WxMiniApp>> GetJoinAutoUpgradeWxMiniApps()
        {
            //小程序标准版本 2.5.2
            //由于微信合支持在发布的时候添加插件，.Live 和 .BC的也算标准版本了 DZ.2.5.13.Live DZ.2.5.12.BC

            string standardExp = @"^\d+(\.\d+)+$|^DZ\.\d+(\.\d+)+\.Live$|^DZ\.\d+(\.\d+)+\.BC$";

            var filter = Filter.And(Filter.Eq(nameof(WxMiniApp.IsDel), false),
                        Filter.Ne(nameof(WxMiniApp.Version), ""),
                        Filter.Regex(x => x.Version, standardExp),
                        Filter.Ne(nameof(WxMiniApp.CurrentState), ReleaseState.SubmitAudit));
            var result = await this.GetListAsync(filter);
            return result;
        }

        public async Task UpdateWxMiniAppState(long miniAppId, ReleaseState state, string remark = "")
        {
            var filter = Filter.Eq(nameof(WxMiniApp.ID), miniAppId);
            var update = Update.Set(nameof(WxMiniApp.CurrentState), state)
                .Set(nameof(WxMiniApp.LastUpdateTime), DateTime.Now)
                .Set(nameof(WxMiniApp.Updator), "")
                .Set(nameof(WxMiniApp.Remark), remark);

            //如果更新成已经发布的状态的时候，更新当前冗余的version字段
            if (state == ReleaseState.Release)
            {
                var miniApp = await this.GetAsync(miniAppId);
                update = update.Set(nameof(WxMiniApp.Version), miniApp.CurrentVersion);
            }

            await this.UpdateOneAsync(filter, update);
        }

        public async Task<WxMiniApp> GetWxMiniApp(long miniAppID)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.ID), miniAppID)
                         & Filter.Eq(nameof(WxMiniApp.IsDel), false);
            var result = await this.GetAsync(filter);
            return result;
        }

        public async Task<WxMiniApp> GetWxMiniApp(string appId)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.AppID), appId)
                         & Filter.Eq(nameof(WxMiniApp.IsDel), false);
            var result = await this.GetAsync(filter);
            return result;
        }

        /// <summary>
        /// 更新当前小程序
        /// </summary>
        /// <returns></returns>
        public async Task UpdateOne(WxMiniApp app)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.ID), app.ID);
            var update = Update.Set(nameof(WxMiniApp.Name), app.Name)
                .Set(nameof(WxMiniApp.ConfigID), app.ConfigID)
                .Set(nameof(WxMiniApp.ConfigParams), app.ConfigParams)
                .Set(nameof(WxMiniApp.CurrentState), app.CurrentState)
                .Set(nameof(WxMiniApp.CurrentVersion), app.CurrentVersion)
                .Set(nameof(WxMiniApp.LastUpdateTime), app.LastUpdateTime)
                .Set(nameof(WxMiniApp.Op_TemplateID), app.Op_TemplateID)
                .Set(nameof(WxMiniApp.Remark), "")
                .Set(nameof(WxMiniApp.TemplateID), app.TemplateID)
                .Set(nameof(WxMiniApp.Updator), app.Updator)
                .Set(nameof(WxMiniApp.Malls), app.Malls);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 修改为自动升级配置
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <param name="autoUpgradeBatch"></param>
        /// <returns></returns>
        public async Task UpdateIsAuto(long miniAppId, int autoUpgradeBatch)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.ID), miniAppId);
            var update = Update.Set(nameof(WxMiniApp.IsJoinAutoUpgrade), true)
                .Set(nameof(WxMiniApp.AutoUpgradeBatch), autoUpgradeBatch)
                .Set(nameof(WxMiniApp.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 取小于currentAppId的ID最大的数据，currentAppId如果为-1 就获取ID最大那条数据
        /// </summary>
        /// <param name="currentAppId"></param>
        /// <returns></returns>
        public async Task<WxMiniApp> GetNextWxMiniApp(long currentAppId)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.IsDel), false);
            if (currentAppId != -1)
            {
                filter = filter & Filter.Lt(nameof(WxMiniApp.ID), currentAppId);
            }
            var sort = Sort.Descending(nameof(WxMiniApp.ID));
            var appList = await this.GetListAsync(filter, null, sort, limit: 1);
            if (appList == null || appList.Count <= 0) return null;
            return appList.First();
        }

        /// <summary>
        /// 修改小程序隐私协议版本
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <returns></returns>
        public async Task UpdatePrivacyVersion(long miniAppId, int version)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.ID), miniAppId);
            var update = Update.Set(nameof(WxMiniApp.PrivacyVersion), version)
                .Set(nameof(WxMiniApp.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 取小于currentAppId的ID最大的数据，currentAppId如果为-1 就获取ID最大那条数据
        /// </summary>
        /// <param name="currentAppId"></param>
        /// <returns></returns>
        public async Task<WxMiniApp> GetNextLiveWxMiniApp(long currentAppId)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.IsDel), false) & Filter.Eq(nameof(WxMiniApp.IsAppliedLive), true);
            if (currentAppId != -1)
            {
                filter = filter & Filter.Lt(nameof(WxMiniApp.ID), currentAppId);
            }
            var sort = Sort.Descending(nameof(WxMiniApp.ID));
            return await this.GetAsync(filter, null, sort);

        }
    }
}
