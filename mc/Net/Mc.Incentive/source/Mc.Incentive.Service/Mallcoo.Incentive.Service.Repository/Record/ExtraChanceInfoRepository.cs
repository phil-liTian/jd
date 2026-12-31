using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Incentive.Service.Repository.Record
{
    /// <summary>
    /// 用户额外参与机会表 异步仓储
    /// </summary>
    public class ExtraChanceInfoRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<ExtraChanceInfo, long>
    {
        #region 新增一条用户额外参与机会数据
        /// <summary>
        /// 新增一条用户额外参与机会数据
        /// </summary>
        /// <param name="entity">用户额外参与机会实体</param>
        /// <returns>true：新增成功，false：失败</returns>
        public async Task<bool> SendChance(ExtraChanceInfo entity)
        {
            try
            {
                //注：新增可能触发“TraceID”唯一索引导致报错
                await InsertAsync(entity, WriteConcern.Acknowledged);
                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region 检查是否已经发放过
        /// <summary>
        /// 检查是否已经发放过
        /// </summary>
        /// <param name="traceID">追踪ID</param>
        /// <returns></returns>
        public async Task<ExtraChanceInfo> CheckSend(string traceID)
        {
            var filter = Filter.Where(x => x.TraceID == traceID);
            var projection = Projection.Include(x => x.ID)
                .Include(x => x.MallID)
                .Include(x => x.ChannelTraceID)
                .Include(x => x.Channel);

            return await GetAsync(filter, projection, readPreference: ReadPreference.PrimaryPreferred);
        }
        #endregion

        #region { 获取指定满赠子规则的可用额外参与机会列表 }
        /// <summary>
        /// 获取指定满赠子规则的可用额外参与机会列表
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="ibrID">满赠基础规则ID</param>
        /// <param name="iarID">满赠高级规则ID</param>
        /// <returns></returns>
        public async Task<List<ExtraChanceInfo>> GetListByIARCanUse(long groupID, long mallID, long userID, long ibrID, long iarID)
        {
            var filter = GetByIARCanUseFilter(groupID, mallID, userID, ibrID, iarID);
            var projection = Projection
                .Include(x => x.ID)
                .Include(x => x.JoinLimitCount)
                .Include(x => x.StoreOverJoinLimitCount);
            return await GetListAsync(filter, projection);
        }
        #endregion

        #region { 组装指定满赠高级规则下所有可用额外参与机会的查询条件 }
        /// <summary>
        /// 组装指定满赠高级规则下所有可用额外参与机会的查询条件
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="ibrID">满赠基础规则ID</param>
        /// <param name="iarID">满赠高级规则ID</param>
        /// <returns></returns>
        private FilterDefinition<ExtraChanceInfo> GetByIARCanUseFilter(long groupID, long mallID, long userID, long ibrID, long iarID)
        {
            DateTime nowTime = DateTime.Now;

            //1. 属于当前用户可用的机会
            var filter = groupID > 0
                ? Filter.Where(x => x.GroupID == groupID && x.UserID == userID && x.IBRID == ibrID && x.State == Enum.StateType.Normal)
                : Filter.Where(x => x.MallID == mallID && x.UserID == userID && x.IBRID == ibrID && x.State == Enum.StateType.Normal);
            //2. 属于指定高级规则或者，或者整个满赠基础规则可用的机会
            filter = Filter.And(filter, Filter.Where(x => x.IARID == iarID || x.IARID == 0));
            //3. 要在可用时段内且还有剩余机会的
            filter = Filter.And(filter, Filter.Where(x => x.StoreOverJoinLimitCount > 0 && x.EnableBeginTime <= nowTime && x.EnableEndTime > nowTime));

            return filter;
        }
        #endregion

        #region { 使用用户额外参与机会 }
        /// <summary>
        /// 使用用户额外参与机会
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="ibrID">满赠基础规则ID</param>
        /// <param name="iarID">满赠高级规则ID</param>
        /// <returns></returns>
        public async Task<ExtraChanceInfo> Use(long groupID, long mallID, long userID, long ibrID, long iarID)
        {
            var filter = GetByIARCanUseFilter(groupID, mallID, userID, ibrID, iarID);
            var sort = Sort.Ascending(x => x.EnableEndTime);
            var update = Update.Inc(x => x.StoreOverJoinLimitCount, -1).Set(x => x.UpdateTime, DateTime.Now);

            return await FindOneAndUpdateAsync(filter: filter, update: update, sort: sort, writeConcern: WriteConcern.Acknowledged);
        }
        #endregion

    }
}
