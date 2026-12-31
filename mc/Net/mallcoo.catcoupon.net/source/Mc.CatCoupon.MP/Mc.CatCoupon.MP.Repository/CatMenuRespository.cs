using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Enum;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;
using MongoDB.Driver;

namespace Mc.CatCoupon.MP.Repository
{

    [DependencyIoc(typeof(CatMenuRespository))]
    /// <summary>
    /// 猫管家菜单
    /// </summary>
    public class CatMenuRespository : CatCouponBaseRepositoryAsync_Mongo<CatMenu, long>
    {

        #region 新增
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task<bool> AddAsync(CatMenu entity)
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
        public async Task UpdateOne(CatMenu entity)
        {
            var filter = Filter.Eq(nameof(CatMenu.ID), entity.ID);
            var update = Update.Set(nameof(CatMenu.MenuShowName), entity.MenuShowName)
                .Set(nameof(CatMenu.SystemType), entity.SystemType)
                .Set(nameof(CatMenu.CmsUserType), entity.CmsUserType)
                .Set(nameof(CatMenu.MenuType), entity.MenuType)
                .Set(nameof(CatMenu.Icon), entity.Icon)
                .Set(nameof(CatMenu.MenuUrl), entity.MenuUrl)
                .Set(nameof(CatMenu.PermissionSite), entity.PermissionSite)
                .Set(nameof(CatMenu.PermissionName), entity.PermissionName)
                .Set(nameof(CatMenu.PmsProductId), entity.PmsProductId)
                .Set(nameof(CatMenu.IsH5Channel), entity.IsH5Channel)
                .Set(nameof(CatMenu.IsMiniAppChannel), entity.IsMiniAppChannel)
                .Set(nameof(CatMenu.MenuGroupId), entity.MenuGroupId)
                .Set(nameof(CatMenu.LastUpdator), entity.LastUpdator)
                .Set(nameof(CatMenu.Desc), entity.Desc)
                .Set(nameof(CatMenu.UpdateTime), entity.UpdateTime)
                .Set(nameof(CatMenu.Weight), entity.Weight)
                .Set(nameof(CatMenu.MiniParams), entity.MiniParams);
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
            var filter = Filter.Eq(nameof(CatMenu.ID), id);
            var update = Update.Set(nameof(CatMenu.IsDelete), true).Set(nameof(CatMenu.UpdateTime),DateTime.Now).Set(nameof(CatMenu.LastUpdator), lastUpdator);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

      
        #endregion

        #region 通过ID查询
        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<CatMenu> GetByID(long id)
        {
            return await base.GetAsync(x => x.ID == id && x.IsDelete == false);
        }

        #endregion 

        #region 查询
        /// <summary>
        /// 通过条件查询
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<CatMenu>, long>> GetList_Async(long groupId, MenuType menuType, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Eq(nameof(CatMenu.IsDelete), false);
            if(groupId != 0)
            {
                filter = filter & Filter.Eq(nameof(CatMenu.MenuGroupId), groupId);
            }

            if (menuType != MenuType.None)
            {
                filter = filter & Filter.Eq(nameof(CatMenu.MenuType), menuType);
            }

            var count = await base.CountAsync(filter: filter);
            var _skip = (pageIndex - 1) * pageSize;
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(nameof(CatMenu.ID)), limit: pageSize, skip: _skip);
            return new Tuple<List<CatMenu>, long>(item1: list, item2: count);
        }
        #endregion

    }
}
