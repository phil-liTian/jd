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
    /// 遮罩广告仓储
    /// </summary>
    public class AdsFloatRepo : ContentBaseRepository_Mongo<AdsFloat, long>
    {
        /// <summary>
        /// 获取对象
        /// </summary>
        /// <returns></returns>
        public async Task<AdsFloat> GetAsync(long id)
        {
            var result = await base.GetAsync(id);

            return result;
        }

        public async Task<AdsFloat> GetByIdMallId(long id,long mallId)
        {
            List<FilterDefinition<AdsFloat>> filter = new List<FilterDefinition<AdsFloat>>();
            filter.Add(Filter.Where(x => x.IsDel == false));
            filter.Add(Filter.Where(x => x.ID == id));
            filter.Add(Filter.Where(x => x.MallID == mallId));
            var where= Filter.And(filter);
            return (await GetListAsync(where)).FirstOrDefault();
        }


        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<AdsFloat>, long>> GetListAsync(long mallID, string title, long? refPageId, UserGroupType? userGroup, DateTime? startTime, DateTime? endTime, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, title, refPageId, userGroup, startTime, endTime);
            var sort = Sort.Descending(x => x.ID);
            long count = await base.CountAsync(filter);
            var list = await base.GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);

            return new Tuple<List<AdsFloat>, long>(list, count);
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        public async Task<bool> InsertAsync(AdsFloat model)
        {
            await base.InsertAsync(model);

            return model.ID > 0 ? true : false;
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="AdsFloatID">仅用于接入Bzlog系统</param>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(long AdsFloatID,AdsFloat model)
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
            var filter = Filter.Eq(nameof(AdsFloat.ID), id);
            var update = Update.Set(nameof(AdsFloat.Status), status);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        public async Task<bool> Del(long id)
        {
            var filter = Filter.Eq(nameof(AdsFloat.ID), id);
            var update = Update.Set(nameof(AdsFloat.IsDel), true);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 条件组合
        /// </summary>
        /// <returns></returns>
        private FilterDefinition<AdsFloat> GetFilter(long mallID, string title, long? refPageId, UserGroupType? userGroup, DateTime? startTime, DateTime? endTime)
        {
            List<FilterDefinition<AdsFloat>> filter = new List<FilterDefinition<AdsFloat>> { Filter.Where(x => x.MallID == mallID && x.Status != Status.Deleted) };
            filter.Add(Filter.Where(x => x.IsDel == false));

            if (!string.IsNullOrEmpty(title))
            {
                filter.Add(Filter.Where(x => x.Title.Contains(title)));
            }
            if (refPageId.HasValue)
            {
                filter.Add(Filter.Where(x => x.RefPageID == refPageId.Value));
            }
            if (userGroup.HasValue)
            {
                filter.Add(Filter.Where(x => x.UserGroup == userGroup.Value));
            }
            if (startTime.HasValue)
            {
                filter.Add(Filter.Where(x => x.StartTime >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filter.Add(Filter.Where(x => x.EndTime < endTime.Value.AddDays(1)));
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
        [BzLogAdviceAsync(BzType = 19, ConnName = "MongoDB_SP_Mall", DBName = "SP_Content", EntityName = "Mc.Content.Entity.AdsFloat")]
        public new async Task<UpdateResult> UpdateOneAsync(Expression<Func<AdsFloat, bool>> filterExp, AdsFloat updateEntity, bool isUpsert = false, WriteConcern writeConcern = null)
        {
            return await base.UpdateOneAsync(filterExp, updateEntity, isUpsert, writeConcern);
        }

        #region 修改资格核心ID
        public async Task SetCommpageID(long promotionID, string commpageID)
        {
            var filter = Filter.Eq(x => x.ID, promotionID);
            var update = Update.Set(x => x.CommpageID, commpageID);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        public async Task<List<AdsFloat>> GetAdsFloatListByMallId(long mallID)
        {
            var filter = Filter.Eq(x => x.MallID, mallID);
            return await base.GetListAsync(filter);
        }

        public async Task ModifyAdsFloat(AdsFloat adsMask)
        {
            var filter = Filter.Eq(x => x.ID, adsMask.ID);
            var update = Update.Set(x => x.ResDesc, adsMask.ResDesc);
            await base.UpdateOneAsync(filter, update);
        }

    }
}
