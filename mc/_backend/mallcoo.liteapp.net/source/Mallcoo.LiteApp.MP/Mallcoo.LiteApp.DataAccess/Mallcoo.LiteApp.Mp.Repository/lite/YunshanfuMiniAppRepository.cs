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
    [DependencyIoc(typeof(YunshanfuMiniAppRepository))]
    public class YunshanfuMiniAppRepository : LiteAppBaseRepository_Mongo<YunshanfuMiniApp, long>
    {
        /// <summary>
        /// 小程序列表查询
        /// </summary>
        /// <returns></returns>
        public async Task<Pager<YunshanfuMiniApp>> GetYunshanfuMiniApps(YunshanfuMiniApp app, int pageSize, int pageIndex)
        {
            Pager<YunshanfuMiniApp> result = new Pager<YunshanfuMiniApp>()
            {
                Data = new List<YunshanfuMiniApp>(),
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            var filter = Filter.Eq(nameof(YunshanfuMiniApp.IsDel), false);
            if (app.ID > 0)
            {
                filter = filter & Filter.Eq(nameof(YunshanfuMiniApp.ID), app.ID);
            }

            if (!string.IsNullOrEmpty(app.Name))
            {
                filter = filter & Filter.Regex(nameof(YunshanfuMiniApp.Name), app.Name);
            }

            if (app.CurrentState != ReleaseState.none)
            {
                filter = filter & Filter.Eq(nameof(YunshanfuMiniApp.CurrentState), app.CurrentState);
            }

            if (app.ReleaseType != ReleaseType.None)
            {
                filter = filter & Filter.Eq(nameof(YunshanfuMiniApp.ReleaseType), app.ReleaseType);
            }

            if (app.VersionType != VersionType.None)
            {
                filter = filter & Filter.Eq(nameof(YunshanfuMiniApp.VersionType), app.VersionType);
            }

            var skip = (pageIndex - 1) * pageSize;
            var take = pageSize;
            var sort = Sort.Descending(nameof(YunshanfuMiniApp.ID));
            result.Data = await this.GetListAsync(filter, null, sort, take, skip);
            result.TotalCount = await this.CountAsync(filter);
            return result;
        }

        public async Task<List<YunshanfuMiniApp>> GetExportYunshanfuMiniApps(YunshanfuMiniApp app)
        {
            var filter = Filter.Eq(nameof(YunshanfuMiniApp.IsDel), false);
            if (app.ID > 0)
            {
                filter = filter & Filter.Eq(nameof(YunshanfuMiniApp.ID), app.ID);
            }
            if (!string.IsNullOrEmpty(app.Name))
            {
                filter = filter & Filter.Regex(nameof(YunshanfuMiniApp.Name), app.Name);
            }

            if (app.CurrentState != ReleaseState.none)
            {
                filter = filter & Filter.Eq(nameof(YunshanfuMiniApp.CurrentState), app.CurrentState);
            }
            var sort = Sort.Descending(nameof(YunshanfuMiniApp.ID));
            var result = await this.GetListAsync(filter, null, sort);
            return result;
        }

        /// <summary>
        /// 获取小程序信息
        /// </summary>
        /// <returns></returns>
        public async Task<YunshanfuMiniApp> GetYunshanfuMiniApp(long miniAppID)
        {
            var filter = Filter.Eq(nameof(YunshanfuMiniApp.ID), miniAppID)
                & Filter.Eq(nameof(YunshanfuMiniApp.IsDel), false);
            var result = await this.GetAsync(filter);
            return result;
        }

        /// <summary>
        /// 新增小程序
        /// </summary>
        /// <param name="app"></param>
        /// <returns></returns>
        public async Task AddOne(YunshanfuMiniApp app)
        {
            await this.InsertAsync(app);
        }

        /// <summary>
        /// 更新当前小程序
        /// </summary>
        /// <returns></returns>
        public async Task UpdateOne(YunshanfuMiniApp app)
        {
            var filter = Filter.Eq(nameof(YunshanfuMiniApp.ID), app.ID);
            var update = Update.Set(nameof(YunshanfuMiniApp.Name), app.Name)
                .Set(nameof(YunshanfuMiniApp.ConfigID), app.ConfigID)
                .Set(nameof(YunshanfuMiniApp.CurrentState), app.CurrentState)
                .Set(nameof(YunshanfuMiniApp.VersionType), app.VersionType)
                .Set(nameof(YunshanfuMiniApp.ReleaseType), app.ReleaseType)
                .Set(nameof(YunshanfuMiniApp.LastUpdateTime), app.LastUpdateTime)
                .Set(nameof(YunshanfuMiniApp.Updator), app.Updator)
                .Set(nameof(YunshanfuMiniApp.Malls), app.Malls);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        public async Task UpdateYunshanfuMiniAppState(long miniAppId, ReleaseState state, string remark = "", string expQrUrl = "")
        {
            var filter = Filter.Eq(nameof(YunshanfuMiniApp.ID), miniAppId);
            var update = Update.Set(nameof(YunshanfuMiniApp.CurrentState), state)
                .Set(nameof(YunshanfuMiniApp.LastUpdateTime), DateTime.Now)
                .Set(nameof(YunshanfuMiniApp.Updator), "");

            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 修改小程序线上版本
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        public async Task UpdateYunshanfuMiniAppVersion(long miniAppId, string version)
        {
            var filter = Filter.Eq(nameof(YunshanfuMiniApp.ID), miniAppId);
            var update = Update.Set(nameof(YunshanfuMiniApp.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 移除小程序
        /// </summary>
        /// <returns></returns>
        public async Task DeleteMiniApp(long miniAppId)
        {
            var filter = Filter.Eq(nameof(YunshanfuMiniApp.ID), miniAppId);
            var update = Update.Set(nameof(YunshanfuMiniApp.IsDel), true)
                 .Set(nameof(YunshanfuMiniApp.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }


        /// <summary>
        /// 获取小程序id和昵称
        /// </summary>
        /// <returns></returns>
        public async Task<List<YunshanfuMiniApp>> GetLiteAppMalls(long? mallId)
        {
            var projection = Projection.Include(nameof(YunshanfuMiniApp.MallID))
                  .Include(nameof(YunshanfuMiniApp.Name)).Include(nameof(YunshanfuMiniApp.ID)).Include(nameof(YunshanfuMiniApp.AppID))
                  .Include(nameof(YunshanfuMiniApp.Malls));
            var filter = Filter.Eq(nameof(YunshanfuMiniApp.IsDel), false);

            if (mallId.HasValue && mallId != 0)
            {
                filter = filter & Filter.Or(Filter.Eq(nameof(YunshanfuMiniApp.MallID), mallId), Filter.ElemMatch<MallData>(x => x.Malls, f => f.MallId == mallId));
            }
            var sort = Sort.Ascending(nameof(YunshanfuMiniApp.MallID));
            var result = await this.GetListAsync(filter, projection, sort);
            return result;
        }

        /// <summary>
        /// 获取小程序id和version
        /// </summary>
        /// <returns></returns>
        public async Task<List<YunshanfuMiniApp>> GetLiteAppAppIds()
        {
            var projection = Projection.Include(nameof(YunshanfuMiniApp.ID)).Include(nameof(YunshanfuMiniApp.AppID));
            var filter = Filter.Eq(nameof(YunshanfuMiniApp.IsDel), false);
            var result = await this.GetListAsync(filter, projection);
            return result;
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        public async Task UpdateWxMiniAppState(long miniAppId, ReleaseState oldState, ReleaseState state, string remark = "")
        {
            var filter = Filter.Eq(nameof(YunshanfuMiniApp.ID), miniAppId)
                & Filter.Eq(nameof(YunshanfuMiniApp.CurrentState), oldState);
            var update = Update.Set(nameof(YunshanfuMiniApp.CurrentState), state)
                .Set(nameof(YunshanfuMiniApp.LastUpdateTime), DateTime.Now)
                .Set(nameof(YunshanfuMiniApp.Updator), "");
            await this.UpdateOneAsync(filter, update);
        }
    }
}
