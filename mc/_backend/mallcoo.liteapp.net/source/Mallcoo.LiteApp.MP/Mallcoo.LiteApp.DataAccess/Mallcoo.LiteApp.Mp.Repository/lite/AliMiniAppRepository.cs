using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Entity.MiniApp;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.DataAccess.lite
{
    /// <summary>
    /// 支付宝小程序列表
    /// </summary>
    [DependencyIoc(typeof(AliMiniAppRepository))]
    public class AliMiniAppRepository : LiteAppBaseRepository_Mongo<AliMiniApp, long>
    {
        /// <summary>
        /// 小程序列表查询
        /// </summary>
        /// <returns></returns>
        public async Task<Pager<AliMiniApp>> GetAliMiniApps(AliMiniApp app, int pageSize, int pageIndex)
        {
            Pager<AliMiniApp> result = new Pager<AliMiniApp>()
            {
                Data = new List<AliMiniApp>(),
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            var filter = Filter.Eq(nameof(AliMiniApp.IsDel), false);
            if (app.ID > 0)
            {
                filter = filter & Filter.Eq(nameof(AliMiniApp.ID), app.ID);
            }

            if (!string.IsNullOrEmpty(app.Name))
            {
                filter = filter & Filter.Regex(nameof(AliMiniApp.Name), app.Name);
            }
            if (!string.IsNullOrEmpty(app.AppID))
            {
                filter = filter & Filter.Regex(nameof(AliMiniApp.AppID), app.AppID);
            }

            if (!string.IsNullOrEmpty(app.Version))
            {
                filter = filter & Filter.Regex(nameof(AliMiniApp.Version), app.Version);
            }

            if (!string.IsNullOrEmpty(app.CurrentVersion))
            {
                filter = filter & Filter.Regex(nameof(AliMiniApp.CurrentVersion), app.CurrentVersion);
            }

            if (app.CurrentState != ReleaseState.none)
            {
                filter = filter & Filter.Eq(nameof(AliMiniApp.CurrentState), app.CurrentState);
            }

            if (app.ReleaseType != ReleaseType.None)
            {
                filter = filter & Filter.Eq(nameof(AliMiniApp.ReleaseType), app.ReleaseType);
            }

            if (app.VersionType != VersionType.None)
            {
                filter = filter & Filter.Eq(nameof(AliMiniApp.VersionType), app.VersionType);
            }

            var skip = (pageIndex - 1) * pageSize;
            var take = pageSize;
            var sort = Sort.Descending(nameof(AliMiniApp.ID));
            result.Data = await this.GetListAsync(filter, null, sort, take, skip);
            result.TotalCount = await this.CountAsync(filter);
            return result;
        }

        public async Task<List<AliMiniApp>> GetExportAliMiniApps(AliMiniApp app)
        {
            var filter = Filter.Eq(nameof(AliMiniApp.IsDel), false);
            if (app.ID > 0)
            {
                filter = filter & Filter.Eq(nameof(AliMiniApp.ID), app.ID);
            }
            if (!string.IsNullOrEmpty(app.Name))
            {
                filter = filter & Filter.Regex(nameof(AliMiniApp.Name), app.Name);
            }
            if (!string.IsNullOrEmpty(app.AppID))
            {
                filter = filter & Filter.Regex(nameof(AliMiniApp.AppID), app.AppID);
            }
            if (!string.IsNullOrEmpty(app.Version))
            {
                filter = filter & Filter.Regex(nameof(AliMiniApp.Version), app.Version);
            }
            if (!string.IsNullOrEmpty(app.CurrentVersion))
            {
                filter = filter & Filter.Regex(nameof(AliMiniApp.CurrentVersion), app.CurrentVersion);
            }

            if (app.CurrentState != ReleaseState.none)
            {
                filter = filter & Filter.Eq(nameof(AliMiniApp.CurrentState), app.CurrentState);
            }
            var sort = Sort.Descending(nameof(AliMiniApp.ID));
            var result = await this.GetListAsync(filter, null, sort);
            return result;
        }

        /// <summary>
        /// 获取小程序信息
        /// </summary>
        /// <returns></returns>
        public async Task<AliMiniApp> GetAliMiniApp(long miniAppID)
        {
            var filter = Filter.Eq(nameof(AliMiniApp.ID), miniAppID)
                & Filter.Eq(nameof(AliMiniApp.IsDel), false);
            var result = await this.GetAsync(filter);
            return result;
        }
        public async Task<AliMiniApp> GetAliMiniApp(string miniAppId)
        {
            var filter = Filter.Eq(nameof(AliMiniApp.AppID), miniAppId) & Filter.Eq(nameof(AliMiniApp.IsDel), false);
            var appList = await this.GetListAsync(filter);
            return appList.FirstOrDefault();
        }


        /// <summary>
        /// 新增小程序
        /// </summary>
        /// <param name="app"></param>
        /// <returns></returns>
        public async Task AddOne(AliMiniApp app)
        {
            await this.InsertAsync(app);
        }

        /// <summary>
        /// 更新当前小程序
        /// </summary>
        /// <returns></returns>
        public async Task UpdateOne(AliMiniApp app)
        {
            var filter = Filter.Eq(nameof(AliMiniApp.ID), app.ID);
            var update = Update.Set(nameof(AliMiniApp.Name), app.Name)
                .Set(nameof(AliMiniApp.ConfigID), app.ConfigID)
                .Set(nameof(AliMiniApp.ConfigParams), app.ConfigParams)
                .Set(nameof(AliMiniApp.CurrentState), app.CurrentState)
                .Set(nameof(AliMiniApp.CurrentVersion), app.CurrentVersion)
                .Set(nameof(AliMiniApp.VersionType), app.VersionType)
                .Set(nameof(AliMiniApp.ReleaseType), app.ReleaseType)
                .Set(nameof(AliMiniApp.LastUpdateTime), app.LastUpdateTime)
                .Set(nameof(AliMiniApp.Op_TemplateID), app.Op_TemplateID)
                .Set(nameof(AliMiniApp.Remark), "")
                .Set(nameof(AliMiniApp.TemplateID), app.TemplateID)
                .Set(nameof(AliMiniApp.Updator), app.Updator)
                .Set(nameof(AliMiniApp.Malls), app.Malls);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        public async Task UpdateAliMiniAppState(long miniAppId, ReleaseState state, string remark = "", string expQrUrl = "")
        {
            var filter = Filter.Eq(nameof(AliMiniApp.ID), miniAppId);
            var update = Update.Set(nameof(AliMiniApp.CurrentState), state)
                .Set(nameof(AliMiniApp.LastUpdateTime), DateTime.Now)
                .Set(nameof(AliMiniApp.Updator), "")
                .Set(nameof(AliMiniApp.Remark), remark)
                //发布成功，升级小程序的版本号
                .Inc(nameof(AliMiniApp.TempVersion), 1);

            //如果更新成已经发布的状态的时候，更新当前冗余的version字段
            if (state == ReleaseState.Release)
            {
                var miniApp = await this.GetAsync(miniAppId);
                update = update.Set(nameof(AliMiniApp.Version), miniApp.CurrentVersion);
            }
            //更新体验码
            if (!string.IsNullOrEmpty(expQrUrl))
            {
                update = update.Set(nameof(AliMiniApp.ExpQrUrl), expQrUrl);
            }

            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 修改小程序可见性
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <param name="isVisibility"></param>
        /// <returns></returns>
        public async Task UpdateAliMiniAppVisibility(long miniAppId, bool isVisibility)
        {
            var filter = Filter.Eq(nameof(AliMiniApp.ID), miniAppId);
            var update = Update.Set(nameof(AliMiniApp.IsVisibility), isVisibility)
                .Set(nameof(AliMiniApp.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 修改小程序线上版本
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        public async Task UpdateAliMiniAppVersion(long miniAppId, string version)
        {
            var filter = Filter.Eq(nameof(AliMiniApp.ID), miniAppId);
            var update = Update.Set(nameof(AliMiniApp.Version), version)
                .Set(nameof(AliMiniApp.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 移除小程序
        /// </summary>
        /// <returns></returns>
        public async Task DeleteMiniApp(long miniAppId)
        {
            var filter = Filter.Eq(nameof(AliMiniApp.ID), miniAppId);
            var update = Update.Set(nameof(AliMiniApp.IsDel), true)
                 .Set(nameof(AliMiniApp.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }


        /// <summary>
        /// 获取小程序id和昵称
        /// </summary>
        /// <returns></returns>
        public async Task<List<AliMiniApp>> GetLiteAppMalls(long? mallId)
        {
            var projection = Projection.Include(nameof(AliMiniApp.MallID))
                  .Include(nameof(AliMiniApp.Name)).Include(nameof(AliMiniApp.ID)).Include(nameof(AliMiniApp.AppID))
                  .Include(nameof(AliMiniApp.Malls));
            var filter = Filter.Eq(nameof(AliMiniApp.IsDel), false);

            if (mallId.HasValue && mallId != 0)
            {
                filter = filter & Filter.Or(Filter.Eq(nameof(AliMiniApp.MallID), mallId), Filter.ElemMatch<MallData>(x => x.Malls, f => f.MallId == mallId));
            }
            var sort = Sort.Ascending(nameof(AliMiniApp.MallID));
            var result = await this.GetListAsync(filter, projection, sort);
            return result;
        }

        /// <summary>
        /// 获取小程序id和version
        /// </summary>
        /// <returns></returns>
        public async Task<List<AliMiniApp>> GetLiteAppAppIds()
        {
            var projection = Projection.Include(nameof(AliMiniApp.Version)).Include(nameof(AliMiniApp.ID)).Include(nameof(AliMiniApp.AppID));
            var filter = Filter.Eq(nameof(AliMiniApp.IsDel), false);
            var result = await this.GetListAsync(filter, projection);
            return result;
        }

        /// <summary>
        /// 修改小程序的模板是否可跳转小程
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <param name="isCanJump"></param>
        /// <returns></returns>
        public async Task UpdateJumpAttribute(long miniAppId, bool isCanJump)
        {
            var filter = Filter.Eq(nameof(AliMiniApp.ID), miniAppId);
            var update = Update.Set(nameof(AliMiniApp.IsCanJump), isCanJump)
                .Set(nameof(AliMiniApp.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

    }
}
