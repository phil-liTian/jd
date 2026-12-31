using MallCoo.Framework.MongoDB;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class PromotionCategoryRepo : MallBase_OPLog_Repository_Mongo<Mc.Mall.Entity.PromotionCategory, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="title"></param>
        /// <param name="categoryID"></param>
        /// <param name="status"></param>
        /// <param name="sf"></param>
        /// <returns></returns>
        public async Task<List<PromotionCategory>> GetList(long mallID, PromotionUsedForType usedForType, bool hasRoot=true)
        {
            List<FilterDefinition<PromotionCategory>> filterList = new List<FilterDefinition<PromotionCategory>>();
            filterList.Add(Filter.Eq(x => x.UsedForType, usedForType));
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.Status, Enum.Status.Normal));
            if (!hasRoot)
            {
                filterList.Add(Filter.Ne(x => x.ParentID, -1));
            }
            var filter = Filter.And(filterList);

            var list = await GetListAsync(filter, sort: PromotionCategoryRepo.Sort.Ascending(t => t.ParentID).Ascending(t => t.ID));
            return list;
        }

        /// <summary>
        /// 是否为父分类
        /// </summary>
        /// <returns></returns>
        public async Task<bool> IsParent(long mallID, long id)
        {
            List<FilterDefinition<PromotionCategory>> filterList = new List<FilterDefinition<PromotionCategory>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.ParentID, id));
            filterList.Add(Filter.Eq(x => x.Status, Enum.Status.Normal));
            var filter = Filter.And(filterList);

            var isExists = await ExistsAsync(filter);
            return isExists;
        }

        /// <summary>
        /// 获取子分类数量
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetChildrenCount(long mallID, PromotionUsedForType usedForType,long parentID)
        {
            List<FilterDefinition<PromotionCategory>> filterList = new List<FilterDefinition<PromotionCategory>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.UsedForType, usedForType));
            filterList.Add(Filter.Eq(x => x.ParentID, parentID));
            filterList.Add(Filter.Eq(x => x.Status, Enum.Status.Normal));
            var filter = Filter.And(filterList);

            var count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 名称在商场内判重
        /// </summary>
        /// <param name="rid"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> IsExistsName(PromotionCategory model)
        {
            List<FilterDefinition<PromotionCategory>> filterList = new List<FilterDefinition<PromotionCategory>>();
            filterList.Add(Filter.Eq(x => x.UsedForType, model.UsedForType));
            filterList.Add(Filter.Eq(x => x.MallID, model.MallID));
            filterList.Add(Filter.Eq(x => x.Name, model.Name));
            filterList.Add(Filter.Eq(x => x.Status, Enum.Status.Normal));
            if (model.ID > 0)//编辑
            {
                filterList.Add(Filter.Ne(x => x.ID, model.ID));
            }
            //else//新增
            //{
            //}
            var filter = Filter.And(filterList);

            var isExists = await ExistsAsync(filter);
            return isExists;
        }

        /// <summary>
        /// 同级排序大于等于指定值的往后递增
        /// </summary>
        /// <param name="parentID"></param>
        /// <param name="rank"></param>
        /// <returns></returns>
        public Task ForwardRank(long mallID, PromotionUsedForType usedForType, long parentID,int rank)
        {
            return UpdateManyAsync(t => t.MallID==mallID && t.UsedForType==usedForType && t.ParentID == parentID && t.Rank >= rank, PromotionCategoryRepo.Update.Inc(t => t.Rank, 1));
        }

        /// <summary>
        /// 获取同级
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetNewMaxRank(long mallID, PromotionUsedForType usedForType, long parentID)
        {
            var model = await GetAsync(filterExp: t => t.MallID == mallID && t.UsedForType == usedForType && t.ParentID == parentID, sortExp: o => o.Rank, sortType: SortType.Descending);
            if (model == null)
            {
                return 0;
            }
            else
            {
                return model.Rank + 1;
            }
        }

        #region 获取父级分类
        public async Task<PromotionCategory> GetParentCategory(long mallid)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallid),
                                Filter.Eq(x => x.UsedForType, PromotionUsedForType.Activity),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.ParentID,-1)
                ) ;
            return await base.GetAsync(filter: filter);
        }
        #endregion


        #region 获取父级分类
        public async Task<PromotionCategory> GetPromotionParentCategory(long mallid)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallid),
                                Filter.Eq(x => x.UsedForType, PromotionUsedForType.Promotion),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.ParentID, -1)
                );
            return await base.GetAsync(filter: filter);
        }
        #endregion


    }
}
