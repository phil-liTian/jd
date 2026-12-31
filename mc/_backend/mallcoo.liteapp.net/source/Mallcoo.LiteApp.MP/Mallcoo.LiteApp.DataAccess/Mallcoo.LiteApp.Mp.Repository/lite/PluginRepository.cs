using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.DataAccess
{
    /// <summary>
    /// 支持插件
    /// </summary>
    [DependencyIoc(typeof(PluginRepository))]
    public class PluginRepository : LiteAppBaseRepository_Mongo<Plugin, long>
    {
        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task<bool> AddAsync(Plugin entity)
        {
            await base.InsertAsync(entity: entity);
            if (entity.ID > 0) return true;
            else return false;
        }
        #endregion

        /// <summary>
        /// 更新
        /// </summary>
        /// <returns></returns>
        public async Task UpdateOne(Plugin entity)
        {
            var filter = Filter.Eq(nameof(Plugin.ID), entity.ID);
            var update = Update.Set(nameof(Plugin.PluginName), entity.PluginName)
                 .Set(nameof(Plugin.Tag), entity.Tag)
                .Set(nameof(Plugin.PluginAppId), entity.PluginAppId)
                .Set(nameof(Plugin.PluginState), entity.PluginState)
                .Set(nameof(Plugin.Version), entity.Version)
                .Set(nameof(Plugin.Export), entity.Export)
                .Set(nameof(Plugin.IsInternal), entity.IsInternal)
                .Set(nameof(Plugin.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        #region 通过ID删除
        /// <summary>
        /// 通过ID删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task DelAsync(long id, string lastUpdator)
        {
            var filter = Filter.Eq(nameof(Plugin.ID), id);
            var update = Update.Set(nameof(Plugin.IsDel), true).Set(nameof(Plugin.LastUpdateTime), DateTime.Now).Set(nameof(Plugin.Updator), lastUpdator);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }


        #endregion

        #region 通过ID查询
        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<Plugin> GetByID(long id)
        {
            return await base.GetAsync(x => x.ID == id && x.IsDel == false);
        }

        #endregion 

        public async Task<List<Plugin>> GetAllPlugines()
        {
            return await base.GetListAsync(x => x.IsDel == false && x.PluginState == Enum.PluginState.Enabled);
        }

        #region 查询
        /// <summary>
        /// 通过条件查询
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<Plugin>, long>> GetList_Async(int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Eq(nameof(Plugin.IsDel), false);
            var count = await base.CountAsync(filter: filter);
            var _skip = (pageIndex - 1) * pageSize;
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(nameof(Plugin.ID)), limit: pageSize, skip: _skip);
            return new Tuple<List<Plugin>, long>(item1: list, item2: count);
        }

        #endregion
    }
}
