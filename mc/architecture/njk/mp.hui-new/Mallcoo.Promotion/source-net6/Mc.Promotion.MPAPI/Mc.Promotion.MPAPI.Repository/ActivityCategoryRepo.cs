using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.Repository
{
    /// <summary>
    /// 活动优惠分类
    /// </summary>
    public class ActivityCategoryRepo : MallSPBaseRepository_Mongo<PromotionCategory, long>
    {
        #region 获取主分类
        /// <summary>
        /// 获取主分类
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionUsedForType">类型</param>
        /// <returns></returns>
        public async Task<PromotionCategory> GetByMallID(long mallID, PromotionUsedForType promotionUsedForType)
        {
            var parentFilter = Filter.And(
                                      Filter.Eq(x => x.MallID, mallID),
                                      Filter.Eq(x => x.UsedForType, promotionUsedForType),
                                      Filter.Eq(x => x.Status, Status.Normal),
                                      Filter.Eq(x => x.ParentID, -1));
            return await base.GetAsync(parentFilter);
        }
        #endregion

        #region 获取所有一级分类与二级分类
        /// <summary>
        /// 获取所有有效的一级分类与二级分类
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="promotionUsedForType"></param>
        /// <returns></returns>
        public async Task<List<PromotionCategory>> GetAll(long mallID, PromotionUsedForType promotionUsedForType)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.UsedForType, promotionUsedForType),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.NotShowInList, false),
                                Filter.Or(
                                       Filter.Eq(x => x.Level,1),
                                       Filter.Eq(x => x.Level,2)
                                    ));
            return await base.GetListAsync(filter, sort: Sort.Ascending(x => x.ParentID).Ascending(x => x.ID));
        }
        #endregion

        #region 查询一级分类
        /// <summary>
        /// 获取一级分裂
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="promotionUsedForType"></param>
        /// <returns></returns>
        public async Task<List<PromotionCategory>> GetTopCategoryList(long mallID, PromotionUsedForType promotionUsedForType)
        {
            var parentFilter = Filter.And(
                                      Filter.Eq(x => x.MallID, mallID),
                                      Filter.Eq(x => x.UsedForType, promotionUsedForType),
                                      Filter.Eq(x => x.Status, Status.Normal),
                                      Filter.Eq(x => x.ParentID, -1));
            var parentCategory = await base.GetAsync(parentFilter);
            if(parentCategory == null || parentCategory.ID < 1)
            {
                return new List<PromotionCategory>();
            }

            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.UsedForType,promotionUsedForType),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.ParentID,parentCategory.ID),
                                Filter.Eq(x => x.NotShowInList,false)
                );
            return await base.GetListAsync(filter);
        }
        #endregion
    }
}
