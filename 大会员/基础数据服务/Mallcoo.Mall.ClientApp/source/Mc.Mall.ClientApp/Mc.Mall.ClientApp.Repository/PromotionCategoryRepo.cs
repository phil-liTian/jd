using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 活动分类
    /// </summary>
    public class PromotionCategoryRepo : MallSPBaseRepository_Mongo<PromotionCategory, long>
    {

        #region 获取活动优惠分类数据
        /// <summary>
        /// 获取活动优惠分类数据
        /// </summary>
        /// <param name="mallid">商场</param>
        /// <param name="categoryID">分类ID</param>
        /// <param name="type">（优惠、活动）</param>
        /// <returns></returns>
        public async Task<List<PromotionCategory>> GetListByMallAID(long mallid,long? categoryID, PromotionUsedForType type)
        {
            var filter = Filter.Eq(nameof(PromotionCategory.MallID), mallid) & Filter.Eq(nameof(PromotionCategory.UsedForType), type) & Filter.Eq(nameof(PromotionCategory.Status), Status.Normal);
            if(categoryID.HasValue && categoryID.Value>0)
            {
                filter = filter & Filter.Eq(nameof(PromotionCategory.ParentID), categoryID.Value);
            }
            else
            {
                filter = filter & Filter.Eq(nameof(PromotionCategory.ParentID), -1);
            }

            return await base.GetListAsync(filter: filter);
        }

        /// <summary>
        /// 根据商场ID与类型查询总分类ID
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<long> GetCategoryID(long mallid, PromotionUsedForType type)
        {
            var filter = Filter.Eq(nameof(PromotionCategory.MallID), mallid) & Filter.Eq(nameof(PromotionCategory.UsedForType), type) & Filter.Eq(nameof(PromotionCategory.Status), Status.Normal) & Filter.Eq(nameof(PromotionCategory.ParentID), -1);
            var model = await base.GetAsync(filter: filter);
            if (model != null)
                return model.ID;
            else
                return 0;
        }

        #endregion

        /// <summary>
        /// 活动分类
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="type">类型(优惠、团购)</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<PromotionCategory>> GetList(long mallID, PromotionUsedForType type)
        {
            List<FilterDefinition<PromotionCategory>> filterList = new List<FilterDefinition<PromotionCategory>>();
            filterList.Add(Filter.Eq(nameof(PromotionCategory.MallID), mallID));
            filterList.Add(Filter.Eq(nameof(PromotionCategory.UsedForType), type));
            filterList.Add(Filter.Eq(nameof(PromotionCategory.Status), Status.Normal));
            filterList.Add(Filter.Eq(nameof(PromotionCategory.NotShowInList), false));

            var filter = Filter.And(filterList);

            var list = await GetListAsync(filter,sort:Sort.Ascending(x=>x.Rank));

            return list;
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="type"></param>
        /// <param name="pid"></param>
        /// <returns></returns>
        public async Task<PromotionCategory> GetEntityByID(long mallid, PromotionUsedForType type,long pid)
        {
            List<FilterDefinition<PromotionCategory>> filterList = new List<FilterDefinition<PromotionCategory>>();
            filterList.Add(Filter.Eq(nameof(PromotionCategory.MallID), mallid));
            filterList.Add(Filter.Eq(nameof(PromotionCategory.UsedForType), type));
            filterList.Add(Filter.Eq(nameof(PromotionCategory.Status), Status.Normal));
            filterList.Add(Filter.Eq(nameof(PromotionCategory.NotShowInList), false));
            filterList.Add(Filter.Eq(nameof(PromotionCategory.ParentID), pid));

            var filter = Filter.And(filterList);
            return await GetAsync(filter);
        }
    }
}
