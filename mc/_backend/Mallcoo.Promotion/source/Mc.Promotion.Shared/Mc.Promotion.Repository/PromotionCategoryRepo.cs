using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MMEntity = Mc.Mall.Entity;

namespace Mc.Promotion.Repository
{
    /// <summary>
    /// 活动优惠分类仓储
    /// </summary>
    public class PromotionCategoryRepo : MallSPBaseRepository_Mongo<MMEntity.PromotionCategory, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<MMEntity.PromotionCategory>> GetList(long mallID,long parentID = 0, PromotionUsedForType? usedForType = null)
        {
            var filter = Filter.And(Filter.Eq(nameof(MMEntity.PromotionCategory.MallID), mallID)
                , Filter.Eq(nameof(MMEntity.PromotionCategory.Status), Status.Normal)
                , Filter.Eq(nameof(MMEntity.PromotionCategory.NotShowInList), false));
            if (parentID == 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(MMEntity.PromotionCategory.Level), 1));
            }
            else if (parentID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(MMEntity.PromotionCategory.ParentID), parentID));
            }
            if (usedForType.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(MMEntity.PromotionCategory.UsedForType), usedForType));
            }
            //权重相同时按照活动id降序排列
            var sortBy = Sort.Descending(x => x.Rank).Descending(x => x.ID);
            var list = await GetListAsync(filter, null, sortBy);
            return list;
        }

        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<MMEntity.PromotionCategory> Get(long id, long mallID)
        {
            var filter = Filter.And(Filter.Eq(nameof(MMEntity.PromotionCategory.ID), id), Filter.Eq(nameof(MMEntity.PromotionCategory.MallID), mallID), Filter.Eq(nameof(MMEntity.PromotionCategory.Status), Status.Normal));
            return await GetAsync(filter: filter);
        }
        #region 获取父级分类
        public async Task<MMEntity.PromotionCategory> GetParentCategory(long mallid)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallid),
                                Filter.Eq(x => x.UsedForType, PromotionUsedForType.Activity),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.ParentID, -1)
                );
            return await base.GetAsync(filter: filter);
        }
        #endregion
    }
}
