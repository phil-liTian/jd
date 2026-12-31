using Mallcoo.BzLog.AOP;
using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity;
using Mc.Content.Enum;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.MP.Repository
{
    /// <summary>
    /// 推荐位仓储
    /// </summary>
    public class RecommendRepo : ContentBaseRepository_Mongo<Recommend, long>
    {
        /// <summary>
        /// 获取对象
        /// </summary>
        /// <returns></returns>
        public async Task<Recommend> GetAsync(long id)
        {
            return await base.GetAsync(id);
        }
        /// <summary>
        /// 验证是否存在
        /// </summary>
        /// <returns></returns>
        public async Task<bool> ExistsAsync(long mallID, Enum.RecommendType type,ModuleType? subModuleType = null)
        {
            return await base.ExistsAsync(x => x.MallID == mallID && x.RecommendType == type && x.Status != Status.Deleted && (!subModuleType.HasValue || x.SubModuleID== subModuleType.Value));
        }
        /// <summary>
        /// 获取
        /// </summary>
        /// <returns></returns>
        public async Task<Recommend> GetAsync(long mallID, ModuleType subModuleType, string refID)
        {
            return await base.GetAsync(x => x.MallID == mallID && x.SubModuleID == subModuleType && x.RefID == refID && x.Status != Status.Deleted);
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<Recommend>, long>> GetListAsync(long mallID, Enum.RecommendType? type, ModuleType? moduleID, ModuleType? subModuleID, string keyword, Status? status, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, type, moduleID, subModuleID, keyword, status);
            var sort = Sort.Descending(x => x.ID);
            long count = await base.CountAsync(filter);
            var list = await base.GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);

            return new Tuple<List<Recommend>, long>(list, count);
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        public async Task<bool> InsertAsync(Recommend model)
        {
            await base.InsertAsync(model);

            return model.ID > 0 ? true : false;
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(long recommendID,Recommend model)
        {
            await UpdateOneAsync(x => x.ID == model.ID, model);
            return true;
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tuanCount"></param>
        /// <returns></returns>
        public async Task<bool> ChangeStatusAsync(long id, Mall.Enum.Status status)
        {
            var filter = Filter.Eq(nameof(Recommend.ID), id);
            var update = Update.Set(nameof(Recommend.Status), status);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 条件组合
        /// </summary>
        /// <returns></returns>
        private FilterDefinition<Recommend> GetFilter(long mallID, Enum.RecommendType? type, ModuleType? moduleID, ModuleType? subModuleID, string keyword, Status? status)
        {
            List<FilterDefinition<Recommend>> filter = new List<FilterDefinition<Recommend>> { Filter.Where(x => x.MallID == mallID && x.Status != Status.Deleted) };
            //停车场首页干掉
            filter.Add(Filter.Where(x => x.SubModuleID != ModuleType.ParkHome));
            if (type.HasValue)
            {
                filter.Add(Filter.Where(x => x.RecommendType == type.Value));
            }
            if (moduleID.HasValue)
            {
                filter.Add(Filter.Where(x => x.ModuleID == moduleID.Value));
            }
            if (subModuleID.HasValue)
            {
                filter.Add(Filter.Where(x => x.SubModuleID == subModuleID.Value));
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                filter.Add(Filter.Where(x => x.RefID.Equals(keyword) || x.RefName.Contains(keyword)));
            }
            if (status.HasValue)
            {
                filter.Add(Filter.Where(x => x.Status == status.Value));
            }
            return Filter.And(filter);
        }

        /// <summary>
        /// 更新并记录日志
        /// </summary>
        /// <param name="filterExp"></param>
        /// <param name="updateEntity"></param>
        /// <param name="isUpsert"></param>
        /// <param name="writeConcern"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 19, ConnName = "MongoDB_SP_Mall", DBName = "SP_Content", EntityName = "Mc.Content.Entity.Recommend")]
        public new async  Task<UpdateResult> UpdateOneAsync(Expression<Func<Recommend, bool>> filterExp, Recommend updateEntity, bool isUpsert = false, WriteConcern writeConcern = null)
        {
            return await base.UpdateOneAsync(filterExp, updateEntity, isUpsert, writeConcern);
        }
    }
}
