using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;
using MongoDB.Driver;

namespace Mc.CatCoupon.MP.Repository
{

    [DependencyIoc(typeof(CatMenuGroupRespository))]
    /// <summary>
    /// 猫管家菜单分组
    /// </summary>
    public class CatMenuGroupRespository : CatCouponBaseRepositoryAsync_Mongo<CatMenuGroup, long>
    {

        #region 新增
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task<bool> AddAsync(CatMenuGroup entity)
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
        public async Task UpdateOne(CatMenuGroup entity)
        {
            var filter = Filter.Eq(nameof(CatMenuGroup.ID), entity.ID);
            var update = Update.Set(nameof(CatMenuGroup.GroupName), entity.GroupName)
                .Set(nameof(CatMenuGroup.Weight), entity.Weight)
                .Set(nameof(CatMenuGroup.LastUpdator), entity.LastUpdator)
                .Set(nameof(CatMenuGroup.UpdateTime), entity.UpdateTime);
              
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
            var filter = Filter.Eq(nameof(CatMenuGroup.ID), id);
            var update = Update.Set(nameof(CatMenuGroup.IsDelete), true).Set(nameof(CatMenuGroup.UpdateTime),DateTime.Now).Set(nameof(CatMenuGroup.LastUpdator), lastUpdator);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

      
        #endregion

        #region 通过ID查询
        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<CatMenuGroup> GetByID(long id)
        {
            return await base.GetAsync(x => x.ID == id && x.IsDelete == false);
        }

        #endregion

        #region 查询所有数据

        /// <summary>
        /// 获取所有
        /// </summary>
        /// <returns></returns>
        public async Task<List<CatMenuGroup>> GetList()
        {
            return await base.GetListAsync(x => x.IsDelete == false);
        }

        #endregion 


        #region 查询
        /// <summary>
        /// 通过条件查询
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<CatMenuGroup>, long>> GetList_Async( int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Eq(nameof(CatMenuGroup.IsDelete), false);
            var count = await base.CountAsync(filter: filter);
            var _skip = (pageIndex - 1) * pageSize;
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(nameof(CatMenuGroup.ID)), limit: pageSize, skip: _skip);
            return new Tuple<List<CatMenuGroup>, long>(item1: list, item2: count);
        }
        #endregion

    }
}
