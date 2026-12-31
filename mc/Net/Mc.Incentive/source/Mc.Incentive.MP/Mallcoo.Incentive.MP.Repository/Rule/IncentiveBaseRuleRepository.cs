using Mc.Incentive.Entity;
using Mc.Incentive.Enum;
using Mc.Incentive.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.MP.Repository
{
    /// <summary>
    /// 满赠活动基础规则表
    /// </summary>
    public class IncentiveBaseRuleRepositoryAsync : IncentiveBaseRepositoryAsync_Mongo<IncentiveBaseRule, long>
    {
        #region { 集团查询 }
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="groupId">商场集团ID</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="name">活动名称</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<IncentiveBaseRule>, long>> GetList_Async(long groupId, long mallId, string name, DateTime? startTime, DateTime? endTime, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Eq(nameof(IncentiveBaseRule.GroupID), groupId)
                         & Filter.Ne(nameof(IncentiveAdvancedRule.State), StateType.Deleted);
            if (mallId > 0)
            {
                filter = filter & Filter.Where(x => x.JoinMallList != null && x.JoinMallList.Any(m => m.ID == mallId));
            }

            if (!string.IsNullOrEmpty(name))
            {
                filter = filter & Filter.Where(x => x.Name.Contains(name));
            }
            if (startTime.HasValue)
            {
                filter = filter & Filter.Gte(nameof(IncentiveBaseRule.EnableBeginTime), startTime.Value);
            }
            if (endTime.HasValue)
            {
                filter = filter & Filter.Lte(nameof(IncentiveBaseRule.EnableEndTime), endTime.Value);
            }
            long count = await base.CountAsync(filter: filter);
            var _skip = (pageIndex - 1) * pageSize;
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(x => x.ID), limit: pageSize, skip: _skip);
            return new Tuple<List<IncentiveBaseRule>, long>(item1: list, item2: count);
        }
        #endregion

        #region 查询
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="levelType">活动层级</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="name">活动名称</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<IncentiveBaseRule>, long>> GetList_Async(LevelType levelType, long mallId, string name, DateTime? startTime, DateTime? endTime, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(x => x.JoinMallList != null && x.JoinMallList.Any(m => m.ID == mallId))
                         & Filter.Ne(nameof(IncentiveAdvancedRule.State), StateType.Deleted);
            if (levelType != LevelType.None)
            {
                filter = filter & Filter.Eq(nameof(IncentiveBaseRule.LevelType), levelType);
            }
            if (!string.IsNullOrEmpty(name))
            {
                filter = filter & Filter.Where(x => x.Name.Contains(name));
            }
            if (startTime.HasValue)
            {
                filter = filter & Filter.Gte(nameof(IncentiveBaseRule.EnableBeginTime), startTime.Value);
            }
            if (endTime.HasValue)
            {
                filter = filter & Filter.Lte(nameof(IncentiveBaseRule.EnableEndTime), endTime.Value);
            }
            long count = await base.CountAsync(filter: filter);
            var _skip = (pageIndex - 1) * pageSize;
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(x => x.ID), limit: pageSize, skip: _skip);
            return new Tuple<List<IncentiveBaseRule>, long>(item1: list, item2: count);
        }

        #endregion

        #region 修改
        /// <summary>
        /// 修改除商场ID与ID的其他所有
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<IncentiveBaseRule> ModifyBaseRule(IncentiveBaseRule entity)
        {
            var filter = Filter.Eq(nameof(IncentiveBaseRule.ID), entity.ID);
            var update = Update.Set(nameof(IncentiveBaseRule.DPTList), entity.DPTList)
                .Set(nameof(IncentiveBaseRule.EnableBeginTime), entity.EnableBeginTime)
                .Set(nameof(IncentiveBaseRule.EnableEndTime), entity.EnableEndTime)
                .Set(nameof(IncentiveBaseRule.Explain), entity.Explain)
                .Set(nameof(IncentiveBaseRule.IsActivityHeapConsume), entity.IsActivityHeapConsume)
                .Set(nameof(IncentiveBaseRule.IsConsumeMoney), entity.IsConsumeMoney)
                .Set(nameof(IncentiveBaseRule.IsConsumeNumber), entity.IsConsumeNumber)
                .Set(nameof(IncentiveBaseRule.IsConsumeQuota), entity.IsConsumeQuota)
                .Set(nameof(IncentiveBaseRule.IsConsumeScore), entity.IsConsumeScore)
                .Set(nameof(IncentiveBaseRule.IsEverydayHeapConsume), entity.IsEverydayHeapConsume)
                .Set(nameof(IncentiveBaseRule.IsSetDPTList), entity.IsSetDPTList)
                .Set(nameof(IncentiveBaseRule.IsSingleConsume), entity.IsSingleConsume)
                .Set(nameof(IncentiveBaseRule.JoinMallList), entity.JoinMallList)
                .Set(nameof(IncentiveBaseRule.JoinShopList), entity.JoinShopList)
                .Set(nameof(IncentiveBaseRule.JoinYeTaiList), entity.JoinYeTaiList)
                .Set(nameof(IncentiveBaseRule.JoinStreetList), entity.JoinStreetList)
                .Set(nameof(IncentiveBaseRule.Name), entity.Name)
                .Set(nameof(IncentiveBaseRule.PictureOne), entity.PictureOne)
                .Set(nameof(IncentiveBaseRule.RuleLevel), entity.RuleLevel)
                .Set(nameof(IncentiveBaseRule.ShowBeginTime), entity.ShowBeginTime)
                .Set(nameof(IncentiveBaseRule.ShowEndTime), entity.ShowEndTime)
                .Set(nameof(IncentiveBaseRule.Sort), entity.Sort)
                .Set(nameof(IncentiveBaseRule.IsExtraChance), entity.IsExtraChance)
                .Set(nameof(IncentiveBaseRule.ExtraChanceExplain), entity.ExtraChanceExplain)
                .Set(nameof(IncentiveBaseRule.UpdateID), entity.UpdateID)
                .Set(nameof(IncentiveBaseRule.UpdateName), entity.UpdateName)
                .Set(nameof(IncentiveBaseRule.UpdateTime), entity.UpdateTime)
                .Set(nameof(IncentiveBaseRule.State), entity.State)
                .Set(nameof(IncentiveBaseRule.WeekList), entity.WeekList)
                .Set(nameof(IncentiveBaseRule.UseRank), entity.UseRank);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="ruleId">规则ID</param>
        /// <param name="status">状态</param>
        /// <returns></returns>
        public async Task<bool> ModifyStatus(long ruleId, StateType status, long updateID, string updator)
        {
            var filter = Filter.Eq(nameof(IncentiveBaseRule.ID), ruleId);
            var update = Update.Set(nameof(IncentiveAdvancedRule.State), status).Set(nameof(IncentiveAdvancedRule.UpdateID), updateID).Set(nameof(IncentiveAdvancedRule.UpdateName), updator).Set(nameof(IncentiveAdvancedRule.UpdateTime), DateTime.Now);
            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (updateEn != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #endregion

        #region 修改状态信息
        /// <summary>
        /// 修改状态信息
        /// </summary>
        /// <param name="ibrId">主键</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="status">修改之后状态</param>
        /// <returns></returns>
        public async Task<IncentiveBaseRule> ModifyStatus(long ibrId, long mallID, StateType status)
        {
            var filter = Filter.Eq(nameof(IncentiveBaseRule.ID), ibrId) & Filter.Eq(nameof(IncentiveBaseRule.MallID), mallID);
            var update = Update.Set(nameof(IncentiveBaseRule.State), status);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 删除
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> DelBaseRule(long id)
        {
            var filter = Filter.Eq(nameof(IncentiveBaseRule.ID), id);
            return (await base.FindOneAndDeleteAsync(filter: filter)) != null;
        }

        #endregion

        #region 根据ID集合获取高级规则最基本信息
        /// <summary>
        /// 根据ID集合获取高级规则最基本信息
        /// </summary>
        /// <param name="ids">ID集合</param>
        /// <returns></returns>
        public async Task<List<IncentiveBaseRule>> GetBaseInfoByIDs(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var projection = Projection.Include(x => x.ID)
                .Include(x => x.Name);

            return await GetListAsync(filter: filter, projection: projection);
        }
        #endregion
    }
}
