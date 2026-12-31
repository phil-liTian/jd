using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.DataAccess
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
        public async Task<Pager<WxMiniApp>> GetWxMiniApps(WxMiniApp app, int pageSize, int pageIndex)
        {
            Pager<WxMiniApp> result = new Pager<WxMiniApp>()
            {
                Data = new List<WxMiniApp>(),
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            var filter = Filter.Eq(nameof(WxMiniApp.IsDel), false);
            //if (app.MallID > 0)
            //{
            //    filter = filter & Filter.Eq(nameof(WxMiniApp.MallID), app.MallID);
            //}
            if (app.ID > 0)
            {
                filter = filter & Filter.Eq(nameof(WxMiniApp.ID), app.ID);
            }

            if (!string.IsNullOrEmpty(app.Name))
            {
                filter = filter & Filter.Regex(nameof(WxMiniApp.Name), app.Name);
            }

            if (!string.IsNullOrEmpty(app.AppID))
            {
                filter = filter & Filter.Regex(nameof(WxMiniApp.AppID), app.AppID);
            }

            if (!string.IsNullOrEmpty(app.Version))
            {
                filter = filter & Filter.Regex(nameof(WxMiniApp.Version), app.Version);
            }

            if (!string.IsNullOrEmpty(app.CurrentVersion))
            {
                filter = filter & Filter.Regex(nameof(WxMiniApp.CurrentVersion), app.CurrentVersion);
            }

            if (app.CurrentState != ReleaseState.none)
            {
                filter = filter & Filter.Eq(nameof(WxMiniApp.CurrentState), app.CurrentState);
            }

            if (app.ReleaseType != ReleaseType.None)
            {
                filter = filter & Filter.Eq(nameof(WxMiniApp.ReleaseType), app.ReleaseType);
            }

            if (app.VersionType != VersionType.None)
            {
                filter = filter & Filter.Eq(nameof(WxMiniApp.VersionType), app.VersionType);
            }

            var skip = (pageIndex - 1) * pageSize;
            var take = pageSize;
            var sort = Sort.Descending(nameof(WxMiniApp.ID));
            result.Data = await this.GetListAsync(filter, null, sort, take, skip);
            result.TotalCount = await this.CountAsync(filter);
            return result;
        }

        public async Task<List<WxMiniApp>> GetExportWxMiniApps(WxMiniApp app)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.IsDel), false);
            if (app.ID > 0)
            {
                filter = filter & Filter.Eq(nameof(WxMiniApp.ID), app.ID);
            }
            if (!string.IsNullOrEmpty(app.Name))
            {
                filter = filter & Filter.Regex(nameof(WxMiniApp.Name), app.Name);
            }
            if (!string.IsNullOrEmpty(app.AppID))
            {
                filter = filter & Filter.Regex(nameof(WxMiniApp.AppID), app.AppID);
            }
            if (!string.IsNullOrEmpty(app.Version))
            {
                filter = filter & Filter.Regex(nameof(WxMiniApp.Version), app.Version);
            }
            if (!string.IsNullOrEmpty(app.CurrentVersion))
            {
                filter = filter & Filter.Regex(nameof(WxMiniApp.CurrentVersion), app.CurrentVersion);
            }

            if (app.CurrentState != ReleaseState.none)
            {
                filter = filter & Filter.Eq(nameof(WxMiniApp.CurrentState), app.CurrentState);
            }
            var sort = Sort.Descending(nameof(WxMiniApp.ID));
            var result = await this.GetListAsync(filter, null, sort);
            return result;
        }

        /// <summary>
        /// 获取小程序信息
        /// </summary>
        /// <returns></returns>
        public async Task<WxMiniApp> GetWxMiniApp(long miniAppID)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.ID), miniAppID)
                & Filter.Eq(nameof(WxMiniApp.IsDel), false);
            var result = await this.GetAsync(filter);
            return result;
        }
        public async Task<WxMiniApp> GetWxMiniApp(string miniAppId)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.AppID), miniAppId) & Filter.Eq(nameof(WxMiniApp.IsDel), false);
            var appList = await this.GetListAsync(filter);
            return appList.FirstOrDefault();
        }


        /// <summary>
        /// 新增小程序
        /// </summary>
        /// <param name="app"></param>
        /// <returns></returns>
        public async Task AddOne(WxMiniApp app)
        {
            await this.InsertAsync(app);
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
                .Set(nameof(WxMiniApp.VersionType), app.VersionType)
                .Set(nameof(WxMiniApp.ReleaseType), app.ReleaseType)
                .Set(nameof(WxMiniApp.LastUpdateTime), app.LastUpdateTime)
                .Set(nameof(WxMiniApp.Op_TemplateID), app.Op_TemplateID)
                .Set(nameof(WxMiniApp.Remark), "")
                .Set(nameof(WxMiniApp.TemplateID), app.TemplateID)
                .Set(nameof(WxMiniApp.Updator), app.Updator)
                .Set(nameof(WxMiniApp.Malls), app.Malls)
                .Set(nameof(WxMiniApp.IsAppliedLive), app.IsAppliedLive)
                .Set(nameof(WxMiniApp.AutoUpgradeBatch), app.AutoUpgradeBatch)
                .Set(nameof(WxMiniApp.IsJoinAutoUpgrade), app.IsJoinAutoUpgrade)
                .Set(nameof(WxMiniApp.OrderCenterPage), app.OrderCenterPage)
                .Set(nameof(WxMiniApp.ExceptPluginList), app.ExceptPluginList)
                ;
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 更新小程序的名称
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task UpdateName(long id, string name)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.ID), id);
            var update = Update.Set(nameof(WxMiniApp.Name), name);
            await base.FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 更新当前小程序
        /// </summary>
        /// <returns></returns>
        public async Task UpdatePrivacyInterface(WxMiniApp app)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.ID), app.ID);
            var update = Update.Set(nameof(WxMiniApp.PrivacyInterfaceApply), app.PrivacyInterfaceApply)
                .Set(nameof(WxMiniApp.PrivacyInterfaceApplySuccess), app.PrivacyInterfaceApplySuccess);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <param name="state"></param>
        /// <returns></returns>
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
        /// 修改已经申请了小程序插件
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <returns></returns>
        public async Task UpdateAppliedLive(long miniAppId)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.ID), miniAppId);
            var update = Update.Set(nameof(WxMiniApp.IsAppliedLive), true)
                .Set(nameof(WxMiniApp.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }


        /// <summary>
        /// 修改小程序可见性
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <param name="isVisibility"></param>
        /// <returns></returns>
        public async Task UpdateWxMiniAppVisibility(long miniAppId, bool isVisibility)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.ID), miniAppId);
            var update = Update.Set(nameof(WxMiniApp.IsVisibility), isVisibility)
                .Set(nameof(WxMiniApp.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 修改小程序线上版本
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        public async Task UpdateWxMiniAppVersion(long miniAppId, string version)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.ID), miniAppId);
            var update = Update.Set(nameof(WxMiniApp.Version), version)
                .Set(nameof(WxMiniApp.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 移除小程序
        /// </summary>
        /// <returns></returns>
        public async Task DeleteMiniApp(long miniAppId)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.ID), miniAppId);
            var update = Update.Set(nameof(WxMiniApp.IsDel), true)
                 .Set(nameof(WxMiniApp.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }


        /// <summary>
        /// 获取小程序id和昵称
        /// </summary>
        /// <returns></returns>
        public async Task<List<WxMiniApp>> GetLiteAppMalls(long? mallId)
        {
            var projection = Projection.Include(nameof(WxMiniApp.MallID))
                  .Include(nameof(WxMiniApp.Name)).Include(nameof(WxMiniApp.ID)).Include(nameof(WxMiniApp.AppID))
                  .Include(nameof(WxMiniApp.Malls)).Include(nameof(WxMiniApp.ReleaseType)).Include(nameof(WxMiniApp.Version));
            var filter = Filter.Eq(nameof(WxMiniApp.IsDel), false);

            if (mallId.HasValue && mallId != 0)
            {
                filter = filter & Filter.Or(Filter.Eq(nameof(WxMiniApp.MallID), mallId), Filter.ElemMatch<MallData>(x => x.Malls, f => f.MallId == mallId));
            }
            var sort = Sort.Ascending(nameof(WxMiniApp.MallID));
            var result = await this.GetListAsync(filter, projection, sort);
            return result;
        }

        /// <summary>
        /// 获取小程序id和version
        /// </summary>
        /// <returns></returns>
        public async Task<List<WxMiniApp>> GetLiteAppAppIds()
        {
            var projection = Projection.Include(nameof(WxMiniApp.Version)).Include(nameof(WxMiniApp.ID)).Include(nameof(WxMiniApp.AppID));
            var filter = Filter.Eq(nameof(WxMiniApp.IsDel), false);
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
            var filter = Filter.Eq(nameof(WxMiniApp.ID), miniAppId);
            var update = Update.Set(nameof(WxMiniApp.IsCanJump), isCanJump)
                .Set(nameof(WxMiniApp.LastUpdateTime), DateTime.Now);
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


        #region 

        /// <summary>
        /// 添加订单中心页面
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <param name="orderCenterPage"></param>
        /// <returns></returns>
        public async Task AddOrderCenterPage(long miniAppId, string orderCenterPage)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.ID), miniAppId);
            var update = Update.Set(nameof(WxMiniApp.OrderCenterPage), orderCenterPage);
            await this.UpdateOneAsync(filter, update);
        }

        #endregion

    }
}
