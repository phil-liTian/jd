using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Incentive.Service.Repository.Rule
{
    /// <summary>
    /// 满赠高级规则表 异步仓储
    /// </summary>
    public class IncentiveAdvancedRuleRepositoryAsync : IncentiveBaseRepositoryAsync_Mongo<IncentiveAdvancedRule, long>
    {
        #region 根据主键ID集合获取其对应的高级规则基本信息集合

        /// <summary>
        /// 根据主键ID集合获取其对应的高级规则基本信息集合
        /// </summary>
        /// <param name="ibrIDs">基础规则ID集合</param>
        /// <returns></returns>
        public async Task<List<IncentiveAdvancedRule>> GetListByIBRIDs(IEnumerable<long> ibrIDs)
        {
            var filter = Filter.Where(x => ibrIDs.Contains(x.IBRID));
            var projection = Projection.Include(x => x.ID).Include(x => x.IBRID).Include(x => x.Name);

            return await GetListAsync(filter, projection);
        }
        #endregion

        #region { 根据满赠基础ID获取其对应的全部活动规则列表 }

        /// <summary>
        /// 根据满赠基础ID获取其对应的全部活动规则列表
        /// </summary>
        /// <param name="ibrID">满赠基础规则主键ID</param>
        /// <returns></returns>
        public async Task<List<IncentiveAdvancedRule>> GetListByIBRID(long ibrID)
        {
            var filter = Filter.Where(x => x.IBRID == ibrID && x.State == Enum.StateType.Normal);
            var projection = Projection
                .Exclude(x => x.CreateID)
                .Exclude(x => x.CreateName)
                .Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdateID)
                .Exclude(x => x.UpdateName)
                .Exclude(x => x.UpdateTime);
            var sort = Sort.Descending(x => x.Rank).Descending(x => x.CreateTime);
            return await GetListAsync(filter: filter, projection: projection, sort: sort);
        }

        #endregion

        #region { 根据ID获取对应的满赠详细规则实体 }

        /// <summary>
        /// 根据ID获取对应的满赠详细规则实体
        /// </summary>
        /// <param name="ibrID">满赠基础规则ID</param>
        /// <param name="id">满赠详细规则主键ID</param>
        /// <param name="state">状态（不需要此条件时传None）</param>
        /// <returns></returns>
        public async Task<IncentiveAdvancedRule> GetByID(long ibrID, long id, Enum.StateType state = Enum.StateType.Normal)
        {
            var filter = Filter.Where(x => x.ID == id && x.IBRID == ibrID);
            if (state != Enum.StateType.None)
            {
                filter = Filter.And(filter, Filter.Where(x => x.State == state));
            }
            var projection = Projection
                .Exclude(x => x.CreateID)
                .Exclude(x => x.CreateName)
                .Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdateID)
                .Exclude(x => x.UpdateName)
                .Exclude(x => x.UpdateTime);
            return await GetAsync(filter: filter, projection: projection);
        }

        #endregion

        #region { 扣除库存 }

        /// <summary>
        /// 扣除库存
        /// </summary>
        /// <param name="id"></param>
        /// <param name="store"></param>
        /// <returns>是否扣除成功（true：扣除成功）</returns>
        public async Task<bool> DeductStoreCount(long id, int store)
        {
            if (id < 0 || store <= 0)
            {
                return false;
            }
            var filter = Filter.Where(x => x.ID == id && x.StoreOverJoinCount >= store);
            var update = Update.Inc(x => x.StoreOverJoinCount, -store);
            var entity = await FindOneAndUpdateAsync(filter: filter, update: update);
            return entity != null ? true : false;
        }

        #endregion
    }
}
