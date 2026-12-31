using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    public class MallCategoryRepo : MallSPBaseRepository_Mongo<MallCategory, long>
    {
        /// <summary>
        /// 根据条件查询单条信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="code"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<MallCategory> Get(long mallID, int code, Status status = Status.Normal,int level=1 )
        {
            return await GetAsync(t=>t.MallID==mallID && t.Code==code && t.Status==status && t.Level == level);
        }

        /// <summary>
        /// 获取业态列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parentID"></param>
        /// <param name="level"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<MallCategory>> GetMallCategoryList(long mallID, long? parentID = null, int? level = null, int pageIndex = 1, int pageSize = 20)
        {
            List<FilterDefinition<MallCategory>> filterList = new List<FilterDefinition<MallCategory>>();
            if (parentID.HasValue)
            {
                filterList.Add(Filter.Eq(nameof(MallCategory.ParentID), parentID));
            }
 
            if (level.HasValue)
            {
                filterList.Add(Filter.Eq(nameof(MallCategory.Level), level));
            }
            filterList.Add(Filter.Gt(nameof(MallCategory.Code), 0));
            filterList.Add(Filter.Eq(nameof(MallCategory.MallID), mallID));
            filterList.Add(Filter.Eq(nameof(MallCategory.Status), Status.Normal));

            var filter = Filter.And(filterList);
            var list = await GetListAsync(filter, null, Sort.Ascending(t => t.ParentID).Descending(t => t.Order), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<MallCategory> InsertMallCategory(MallCategory entity)
        {
            await InsertAsync(entity);
            return entity;

        }

        public async Task<MallCategory> UpdateMallCategory(MallCategory entity)
        {
            var filter = Filter.Eq(nameof(MallCategory.ID), entity.ID);

            var update = Update.Set(nameof(MallCategory.Name), entity.Name)
                               .Set(nameof(MallCategory.UpdateTime), entity.UpdateTime)
                               .Set(nameof(MallCategory.UpdatorID), entity.UpdatorID)
                               .Set(nameof(MallCategory.Updator), entity.Updator)
                               .Set(nameof(MallCategory.Icon), entity.Icon)
                               .Set(nameof(MallCategory.Order), entity.Order)
                               .Set(nameof(MallCategory.CategoryType), entity.CategoryType);

            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return updateEn;

        }

    }
}
