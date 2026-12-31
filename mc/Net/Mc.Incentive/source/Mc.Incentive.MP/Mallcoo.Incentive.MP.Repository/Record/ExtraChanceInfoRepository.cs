using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.Incentive.MP.ContractModel.MP.ExtraChance;

namespace Mc.Incentive.MP.Repository.Record
{
    /// <summary>
    /// 用户额外参与机会表 异步仓储
    /// </summary>
    public class ExtraChanceInfoRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<ExtraChanceInfo, long>
    {
        #region 额外机会列表搜索
        /// <summary>
        /// 额外机会列表搜索
        /// </summary>
        /// <param name="search">搜索DTO</param>
        /// <returns></returns>
        public async Task<List<ExtraChanceInfo>> SearchList(ExtraChanceSearch search)
        {
            var filter = GetSearchWhere(search);

            int skipCount = (search.PageIndex - 1) * search.PageSize;
            var sort = Sort.Descending(x => x.CreateTime);

            return await GetListAsync(filter: filter, sort: sort, limit: search.PageSize, skip: skipCount);
        }

        #region 额外机会列表总数量
        /// <summary>
        /// 额外机会列表总数量
        /// </summary>
        /// <param name="search">搜索DTO</param>
        /// <returns></returns>
        public async Task<long> SearchCount(ExtraChanceSearch search)
        {
            var filter = GetSearchWhere(search);

            return await CountAsync(filter);
        }
        #endregion

        #region 获取额外机会列表的搜索条件
        /// <summary>
        /// 获取额外机会列表的搜索条件
        /// </summary>
        /// <param name="search">搜索DTO</param>
        /// <returns></returns>
        private FilterDefinition<ExtraChanceInfo> GetSearchWhere(ExtraChanceSearch search)
        {
            var filter = search.IsGroup()
                ? Filter.Where(x => x.GroupID == search.GroupID && x.State == Enum.StateType.Normal)
                : Filter.Where(x => x.MallID == search.MallID && x.State == Enum.StateType.Normal);

            if (search.IBRID > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.IBRID == search.IBRID));
            }
            if (search.Channel > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.Channel == search.Channel));
            }
            if (search.UserID > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.UserID == search.UserID));
            }
            if (!string.IsNullOrWhiteSpace(search.Mobile))
            {
                filter = Filter.And(filter, Filter.Where(x => x.Mobile == search.Mobile));
            }

            #region 机会获得时间
            if (search.CreateTimeStart.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.CreateTime >= search.CreateTimeStart));
            }
            if (search.CreateTimeEnd.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.CreateTime <= search.CreateTimeEnd));
            }
            #endregion

            return filter;
        }
        #endregion

        #endregion
    }
}
