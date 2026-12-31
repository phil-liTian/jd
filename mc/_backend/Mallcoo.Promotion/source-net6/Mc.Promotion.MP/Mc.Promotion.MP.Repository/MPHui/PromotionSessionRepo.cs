using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MongoDB.Driver.WriteConcern;

namespace Mc.Promotion.MP.Repositor
{
    /// <summary>
    /// 活动场次
    /// </summary>
    public class PromotionSessionRepo : MallSPBaseRepository_Mongo<PromotionSession, long>
    {


        /// <summary>
        /// 获取场次（PromotionID）
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public async Task<PromotionSession> GetByPromotionID(long pid)
        {
            return await GetAsync(o => o.PromotionID == pid && (o.SessionType == PromotionSessionType.Cycle || o.SessionType == PromotionSessionType.Single));
        }

        /// <summary>
        /// 是否已存在相同场次
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="promId"></param>
        /// <param name="flagId"></param>
        /// <param name="sessionDate"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<bool> IsExistsSession(long mallId, long pid, string flagId, DateTime sessionDate, DateTime startTime, DateTime endTime)
        {
            var query = Filter.Where(o => o.MallID == mallId && ((o.PromotionID > 0 && o.PromotionID == pid) || o.FlagID == flagId) && o.IsDel == false && o.IsPreDel == false &&
            o.SessionStartDate == sessionDate && o.SessionStartTime == startTime && o.SessionEndTime == endTime);

            return await ExistsAsync(query);
        }

        /// <summary>
        /// 新增场次
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task InsertSession(Mc.Mall.Entity.Promotion promotion, PromotionSession model, long userID, string userName)
        {
            model.PromotionID = promotion.ID;
            model.PromotionName = promotion.Name;
            model.RemainCount = model.TotalCount;
            model.CreateTime = DateTime.Now;
            model.CreatorID = userID;
            model.Creator = userName;

            await InsertAsync(model);
        }

        /// <summary>
        /// 更新场次
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateInsertSession(Mc.Mall.Entity.Promotion promotion, PromotionSession model, long userID, string userName)
        {
            if (model.ID > 0)
            {
                var actSession = await GetAsync(model.ID);

                int changeCount = model.TotalCount - actSession.TotalCount;

                actSession.SessionStartDate = model.SessionStartDate;
                actSession.SessionEndDate = model.SessionEndDate;
                actSession.SessionStartTime = model.SessionStartTime;
                actSession.SessionEndTime = model.SessionEndTime;
                actSession.EnterStartTime = model.EnterStartTime;
                actSession.EnterEndTime = model.EnterEndTime;
                actSession.TotalCount = actSession.TotalCount + changeCount;
                actSession.RemainCount = actSession.RemainCount + changeCount;
                actSession.UpdateTime = DateTime.Now;
                actSession.UpdatorID = userID;
                actSession.Updator = userName;

                await FindOneAndUpdateAsync(o => o.ID == actSession.ID, actSession);
            }
            else
            {
                await InsertSession(promotion, model, userID, userName);
            }
        }



        public async Task<long> GetCount(long mallId, long pid, string flagID, PromotionSessionType? sessionType = null)
        {
            var filter = GetFilter(mallId, pid, flagID, sessionType);
            long count = await CountAsync(filter);
            return count;
        }

        public async Task<List<PromotionSession>> GetList(long mallId, long pid, string flagID, int PageIndex, int PageSize, PromotionSessionType? sessionType = null)
        {
            var filter = GetFilter(mallId, pid, flagID, sessionType);
            var list = await GetListAsync(filter, null, Sort.Descending(t => t.CreateTime), PageSize, (PageIndex - 1) * PageSize);
            return list;
        }

        public async Task<List<PromotionSession>> GetCycleSessionList(long mallId, long pid, string flagID)
        {
            var filter = GetFilter(mallId, pid, flagID, PromotionSessionType.Multi);
            var list = await GetListAsync(filter, null, Sort.Descending(t => t.CreateTime));
            return list;
        }


        public async Task UpdateByFlagID(Mc.Mall.Entity.Promotion model, string flagId)
        {
            var query = Filter.Where(x => (x.FlagID == flagId || x.PromotionID == model.ID) && x.IsDel == false && x.MallID == model.MallID);

            var update = Update.Set(nameof(PromotionSession.PromotionID), model.ID)
                .Set(nameof(PromotionSession.PromotionName), model.Name);

            await UpdateManyAsync(query, update);
        }

        /// <summary>
        /// 根据FlagId查询
        /// </summary>
        /// <param name="flagId"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetPromotionSessionByFlag(string flagId, long mallID)
        {
            var filter = Filter.Eq(nameof(PromotionSession.MallID), mallID)
                       & Filter.Eq(nameof(PromotionSession.FlagID), flagId)
                       & Filter.Eq(nameof(PromotionSession.PromotionID), 0)
                       & Filter.Eq(nameof(PromotionSession.IsDel), false);
            return await base.GetListAsync(filter: filter);
        }


        /// <summary>
        /// 重置预删除状态（Many）
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public async Task<bool> ResetPreDelForEdit(long pid)
        {
            await UpdateManyAsync(x => x.PromotionID == pid && x.IsPreDel == true, u => u.Set(x => x.IsPreDel, false));

            return true;
        }

        /// <summary>
        /// 预删除（One）
        /// </summary>
        /// <param name="sid"></param>
        /// <returns></returns>
        public async Task<PromotionSession> PreDeleteSession(long sid)
        {
            var model = await GetAsync(sid);
            if (model.PromotionID > 0)
            {
                await UpdateOneAsync(x => x.ID == model.ID, u => u.Set(x => x.IsPreDel, true));
            }
            else
            {
                await DeleteOneAsync(x => x.ID == model.ID);
            }

            return model;
        }
        /// <summary>
        /// 预删除（Many）
        /// </summary>
        /// <param name="sid"></param>
        /// <returns></returns>
        public async Task PreDeleteSessionMany(List<long> sids, long mallID)
        {
            var filter = Filter.And(
                                Filter.In(x => x.ID, sids),
                                Filter.Eq(x => x.MallID, mallID)
                );
            var models = await base.GetListAsync(filter);
            if (models != null && models.Count > 0)
            {
                var oldSessions = models.FindAll(x => x.PromotionID > 0);
                var newSessions = models.FindAll(x => x.PromotionID == 0);
                if (oldSessions != null && oldSessions.Count > 0)
                {
                    var oldSidList = oldSessions.Select(o => o.ID).ToList();
                    var oldFilter = Filter.In(x => x.ID, oldSidList);
                    var update = Update.Set(x => x.IsPreDel, true);
                    await base.UpdateManyAsync(filter: oldFilter, update: update);
                }
                if (newSessions != null && newSessions.Count > 0)
                {
                    var newSidList = newSessions.Select(o => o.ID).ToList();
                    var newFilter = Filter.In(x => x.ID, newSidList);
                    await base.DeleteManyAsync(filter: newFilter);
                }
            }
        }


        /// <summary>
        /// 删除（Many）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> DeleteSessionForEdit(long mallid, long pid)
        {
            var query = Filter.Where(x => x.MallID == mallid && x.PromotionID == pid && x.IsPreDel == true);
            var update = Update.Set(x => x.IsDel, true);

            await UpdateManyAsync(query, update);

            return true;
        }

        /// <summary>
        /// 清除Session
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="pid"></param>
        /// <param name="flagId"></param>
        /// <returns></returns>
        public async Task ClearSession(long mallid, long pid, string flagId)
        {
            var filterList = new List<FilterDefinition<PromotionSession>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallid));
            filterList.Add(Filter.Eq(x => x.IsDel, false));

            if (pid > 0)
            {
                filterList.Add(Filter.Eq(x => x.PromotionID, pid));

                var update = Update.Set(nameof(PromotionSession.IsPreDel), true);

                await UpdateManyAsync(Filter.And(filterList), update);
            }

            //删除
            if (!string.IsNullOrEmpty(flagId))
            {
                //filterList.Add(Filter.Eq(x => x.FlagID, flaId));
                //filterList.Add(Filter.Eq(x => x.PromotionID, 0));
                //await DeleteManyAsync(Filter.And(filterList));

                await DeleteManyAsync(x => x.MallID == mallid && x.IsDel == false && x.FlagID == flagId && x.PromotionID == 0);

            }
        }


        /// <summary>
        /// 预编辑（One）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> PreEditSession(long sid, int num)
        {
            var query = Filter.Where(x => x.ID == sid && x.RemainCount >= -num);
            var update = Update.Set(x => x.IsPreEdit, true)
                .Inc(x => x.ChangeCount, num)
                .Inc(x => x.TotalCount, num)
                .Inc(x => x.RemainCount, num);

            var result = await FindOneAndUpdateAsync(query, update);
            if (result == null)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 编辑（Many）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> EditSessionForEdit(long pid, string flagId)
        {
            var query = Filter.Where(x => (x.FlagID == flagId || x.PromotionID == pid) && x.IsPreEdit == true);
            var update = Update.Set(x => x.IsPreEdit, false)
                .Set(x => x.ChangeCount, 0);

            await UpdateManyAsync(query, update);

            return true;
        }


        /// <summary>
        /// 重置编辑（Many）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> ResetPreEdit(long pid)
        {
            var query = Filter.Where(x => x.PromotionID == pid && x.IsPreEdit == true);

            var list = await GetListAsync(query);
            foreach (var item in list)
            {
                await ResetPreEditOne(item.ID, item.ChangeCount);
            }

            return true;
        }

        /// <summary>
        /// 重置编辑（One）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> ResetPreEditOne(long sid, int num)
        {
            var query = Filter.Where(x => x.ID == sid && x.IsPreEdit == true);
            var update = Update.Set(x => x.IsPreEdit, false)
                .Set(x => x.ChangeCount, 0)
                .Inc(x => x.TotalCount, -num)
                .Inc(x => x.RemainCount, -num);

            await FindOneAndUpdateAsync(query, update);

            return true;
        }


        /// <summary>
        /// 重置编辑（One）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> ClearDirtyData(long mallid)
        {
            var hours = DateTime.Now.AddHours(-24);
            var query = Filter.Where(x => x.MallID == mallid && x.PromotionID == 0 && x.CreateTime <= hours);

            await DeleteManyAsync(query);

            return true;
        }

        /// <summary>
        /// 计算投放总量
        /// </summary>
        /// <param name="pid"></param>
        /// <param name="flagId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<long> GetSessionTotalCount(long pid, string flagId, long mallId)
        {
            var pipeline = new List<BsonDocument>();
            pipeline.Add(new BsonDocument("$match", new BsonDocument("MallID", mallId)));
            pipeline.Add(new BsonDocument("$match", new BsonDocument("IsDel", false)));
            pipeline.Add(new BsonDocument("$match", new BsonDocument("IsPreDel", false)));

            if (pid > 0)
            {
                //pipeline.Add(new BsonDocument("$match", new BsonDocument("PromotionID", pid)));

                pipeline.Add(new BsonDocument("$match",
                    new BsonDocument("$or", new BsonArray(new List<BsonDocument>() { new BsonDocument("PromotionID", pid), new BsonDocument("FlagID", flagId) }))
                ));
            }
            else
            {
                if (!string.IsNullOrEmpty(flagId))
                {
                    pipeline.Add(new BsonDocument("$match", new BsonDocument("FlagID", flagId)));
                }
                else
                {
                    return 0;
                }
            }

            pipeline.Add(new BsonDocument("$group", new BsonDocument {
                    { "_id", new BsonDocument { { "PromotionID", "$PromotionID" } } },
                    { "TotalCount", new BsonDocument("$sum", "$TotalCount") },
            }));
            //pipeline.Add(new BsonDocument("$sort", new BsonDocument { { "CreateTime", 1 } }));
            pipeline.Add(new BsonDocument("$project", new BsonDocument {
                      { "_id", "$PromotionID" }, { "TotalCount", "$TotalCount" }
            }));

            try
            {
                var d = await base.GetCollection().Aggregate<PromotionSession>(pipeline.ToArray()).ToListAsync();
                if (d != null && d.Count > 0)
                {
                    if (d.Count == 1)
                    {
                        return d[0].TotalCount;
                    }
                    else if (d.Count == 2)
                    {
                        return d[0].TotalCount + d[1].TotalCount;
                    }
                }
                return 0;
            }
            catch (Exception ex)
            {
                return 0;
                throw;
            }
        }

        #region 计算多场次变更量
        /// <summary>
        /// 计算新增的
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="flagId"></param>
        /// <returns></returns>
        private async Task<int> GetNewAddList(long mallID, string flagId)
        {
            var filter = Filter.Eq(nameof(PromotionSession.MallID), mallID) & Filter.Eq(nameof(PromotionSession.PromotionID), 0)
                & Filter.Eq(nameof(PromotionSession.FlagID), flagId);
            var projection = Projection.Include(x => x.TotalCount);
            var list = await base.GetListAsync(filter: filter, projection: projection);
            if (list != null && list.Count > 0)
            {
                return list.Sum(x => x.TotalCount);
            }
            else
            {
                return 0;
            }
        }

        /// <summary>
        /// 获取有效的场次活动变更名额数量
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <returns></returns>
        private async Task<int> GetEffectiveList(long mallID, long promotionID)
        {
            var filter = Filter.Eq(nameof(PromotionSession.MallID), mallID) & Filter.Eq(nameof(PromotionSession.PromotionID), promotionID)
                         & Filter.Eq(nameof(PromotionSession.IsDel), false);
            var list = await base.GetListAsync(filter: filter);
            if (list != null && list.Count > 0)
            {
                int operateCount = 0;
                foreach (var item in list)
                {
                    if (item.IsPreDel)
                    {
                        operateCount = operateCount - (item.RemainCount - item.ChangeCount);
                    }
                    else
                    {
                        if (item.IsPreEdit)
                        {
                            operateCount = operateCount + item.ChangeCount;
                        }
                    }
                }
                return operateCount;
            }
            else
            {
                return 0;
            }
        }

        /// <summary>
        /// 获取名额变更数量
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="flagId">当前操作标识ID</param>
        /// <returns></returns>
        public async Task<int> GetSessionChangeCount(long mallID, long promotionID, string flagId)
        {
            var addCount = await GetNewAddList(mallID: mallID, flagId: flagId);
            if (promotionID > 0)
            {
                var changeCount = await GetEffectiveList(mallID: mallID, promotionID: promotionID);
                addCount += changeCount;
            }
            return addCount;
        }

        #endregion

        public FilterDefinition<PromotionSession> GetFilter(long mallId, long pid, string flagID, PromotionSessionType? sessionType = null)
        {
            List<FilterDefinition<PromotionSession>> filterList = new List<FilterDefinition<PromotionSession>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallId));
            filterList.Add(Filter.Eq(x => x.IsDel, false));
            filterList.Add(Filter.Eq(x => x.IsPreDel, false));//预删除

            if (sessionType.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.SessionType, sessionType.Value));
            }

            if (pid > 0)
            {
                filterList.Add(Filter.Or(Filter.Eq(x => x.PromotionID, pid), Filter.Eq(x => x.FlagID, flagID)));
            }
            else
            {
                if (!string.IsNullOrEmpty(flagID))
                {
                    filterList.Add(Filter.Eq(x => x.FlagID, flagID));
                }
            }

            return Filter.And(filterList);
        }

        #region 根据商场ID以及活动ID查询场次信息
        /// <summary>
        /// 根据商场ID以及活动ID查询场次信息
        ///【需要及时知道场次到底修改了多少,这个是在保存的时候才能真正计算的】
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="promotionId">活动ID</param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetListByMallIDPromotionID(long mallId, long promotionId)
        {
            var filter = Filter.Eq(nameof(PromotionSession.MallID), mallId) & Filter.Eq(nameof(PromotionSession.PromotionID), promotionId)
                         & Filter.Eq(nameof(PromotionSession.IsDel), false);
            var projection = Projection.Include(nameof(PromotionSession.ID)).Include(nameof(PromotionSession.MallID)).Include(nameof(PromotionSession.PromotionID))
                                       .Include(nameof(PromotionSession.RemainCount));
            return await base.GetListAsync(filter: filter, readPreference: ReadPreference.Primary);
        }
        #endregion

        #region 变更场次名额 刷数据，减少库存

        public async Task<PromotionSession> ModifyRemainCount(long id, int mcount)
        {
            var filter = Filter.Eq(x => x.ID, id);
            if (mcount < 0)
            {
                filter = Filter.And(filter, Filter.Gte(x => x.RemainCount, -mcount));
            }
            var update = Update.Inc(x => x.RemainCount, mcount);
            return await base.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

        #region 查询是否有剩余库存小于0的数据
        public async Task<bool> IsHasRemainCountLessThanZero(long mallId, long activityID)
        {
            var filter = Filter.And(
                               Filter.Eq(x => x.PromotionID, activityID),
                               Filter.Eq(x => x.MallID, mallId),
                               Filter.Eq(x => x.IsDel, false),
                               Filter.Lt(x => x.RemainCount, 0)
               );
            return await base.ExistsAsync(filter);
        }
        #endregion

        #region 根据活动ID查询有效的循环周期场次信息
        /// <summary>
        /// 根据活动ID查询有效的循环周期场次信息
        /// </summary>
        /// <param name="actID">活动ID</param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetCycleListByActID(long actID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.PromotionID, actID),
                                Filter.Eq(x => x.IsDel, false),
                                //Filter.Eq(x => x.IsExpire, false),
                                Filter.Eq(x => x.CycleStatus, 0)
                );
            return await base.GetListAsync(filter: filter);
        }
        #endregion

        #region 循环周期场次删除了 也需清理掉根据循环周期生成的场次数据

        public async Task DelCycleSession(long sessionId, long userID, string userName)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.CycleSessionID, sessionId),
                                Filter.Eq(x => x.IsDel, false),
                                Filter.Eq(x => x.CycleStatus, 0)
                );
            var update = Update.Set(x => x.CycleStatus, 1)
                               .Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.Updator, $"{userName}-删除")
                               .Set(x => x.UpdatorID, userID);
            await base.UpdateManyAsync(filter, update);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetDelCycleSession(long sessionId, long userID, string userName)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.CycleSessionID, sessionId),
                                Filter.Eq(x => x.IsDel, false),
                                Filter.Eq(x => x.CycleStatus, 0)
                );
            return await base.GetListAsync(filter);
        }
        #endregion

        #region 循环周期减少单场次名额
        /// <summary>
        /// 循环周期增加或减少单场次名额
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mcount"></param>
        /// <returns></returns>
        public async Task<PromotionSession> ModifyCycleCount(long id, int mcount)
        {
            var filter = Filter.Eq(x => x.ID, id);
            if (mcount < 0)
            {
                filter = Filter.And(filter, Filter.Gte(x => x.RemainCount, Math.Abs(mcount)));
            }
            var update = Update.Inc(x => x.RemainCount, mcount).Inc(x => x.TotalCount, mcount);
            return await base.FindOneAndUpdateAsync(filter, update);
        }
        public async Task<PromotionSession> ModifyCycleNameCount(long id, int mcount,string sessionName)
        {
            var filter = Filter.Eq(x => x.ID, id);
            if (mcount < 0)
            {
                filter = Filter.And(filter, Filter.Gte(x => x.RemainCount, Math.Abs(mcount)));
            }
            var update = Update.Inc(x => x.RemainCount, mcount).Inc(x => x.TotalCount, mcount).Set(x => x.Name,sessionName);
            return await base.FindOneAndUpdateAsync(filter, update);
        }
        public async Task ModifySessionName(long id,string sessionName)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.Name, sessionName);
            await base.UpdateOneAsync(filter, update);
        }
        #endregion

        #region 获取周期场次剩余
        /// <summary>
        /// 获取周期场次剩余
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="promotionID"></param>
        /// <param name="cycleIDList"></param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetSessionByCycleID(long mallID, long promotionID, List<long> cycleIDList)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.PromotionID, promotionID),
                                Filter.In(x => x.CycleSessionID, cycleIDList),
                                Filter.Eq(x => x.IsDel, false),
                                Filter.Eq(x => x.CycleStatus, 0)
                );
            return await base.GetListAsync(filter);
        }
        #endregion

        #region 根据活动ID与循环周期ID集合查询场次
        /// <summary>
        /// 根据活动ID与循环周期ID集合查询场次
        /// </summary>
        /// <param name="actID"></param>
        /// <param name="cycleIDList"></param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetSessionListByCyclIDList(long actID, List<long> cycleIDList, long mallID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.PromotionID, actID),
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.In(x => x.CycleSessionID, cycleIDList),
                                Filter.Eq(x => x.CycleStatus, 0),
                                Filter.Eq(x => x.IsDel, false),
                                Filter.Eq(x => x.IsExpire, false)
                                );
            return await base.GetListAsync(filter);
        }
        #endregion

        #region 回收库存到循环场次并设置为不可用
        /// <summary>
        /// 回收库存到循环场次并设置为不可用
        /// </summary>
        /// <param name="id">场次ID</param>
        /// <param name="actID">活动ID</param>
        /// <param name="remaindCount">剩余库存</param>
        /// <returns></returns>
        public async Task<PromotionSession> SetDisabledResetRemaindCount(long id, long actID, int remaindCount, long userID, string userName)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.PromotionID, actID),
                                Filter.Eq(x => x.IsCycleSession, true),
                                Filter.Eq(x => x.IsDel, false),
                                Filter.Gte(x => x.RemainCount, remaindCount)
                );
            var update = Update.Set(x => x.IsExpire, true)
                               .Inc(x => x.RemainCount, -remaindCount)
                               .Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.UpdatorID, userID)
                               .Set(x => x.Updator, $"{userName}-启用");
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 根据ID集合查询
        /// <summary>
        /// 根据ID集合查询
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetListByIds(List<long> ids)
        {
            var filter = Filter.In(x => x.ID, ids);
            return await base.GetListAsync(filter);
        }
        #endregion

        #region 
        public async Task OldDataAddNewValues(List<long> ids, int timeStamp)
        {
            var filter = Filter.In(x => x.ID, ids);
            var update = Update.Set(x => x.DayTimeStamp, timeStamp);
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        #endregion

        #region 查询历史数据
        public async Task<List<PromotionSession>> GetOldSessionList(long actID, long mallID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.PromotionID, actID),
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.IsDel, false)
                );
            var projection = Projection.Include(x => x.DayTimeStamp)
                                       .Include(x => x.MallID)
                                       .Include(x => x.SessionStartDate)
                                       ;
            return await base.GetListAsync(filter: filter, projection: projection);
        }

        public async Task ModifyDayTimeStampByID(long id, long dayTimeStamp)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.DayTimeStamp, dayTimeStamp);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        #region 根据ID集合查询
        /// <summary>
        /// 根据ID集合查询
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetListByIdsAMallID(List<long> ids, long mallID)
        {
            var filter = Filter.And(
                                Filter.In(x => x.ID, ids),
                                Filter.Eq(x => x.MallID, mallID)
                );
            return await base.GetListAsync(filter);
        }
        #endregion

        #region 获取活动下场次数据
        public async Task<List<PromotionSession>> GetNormalSessionList(long actId,long mallId)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.PromotionID,actId),
                                Filter.Eq(x => x.MallID,mallId),
                                Filter.Eq(x => x.IsExpire,false),
                                Filter.Eq(x => x.IsDel, false),
                                Filter.Gt(x => x.RemainCount,0),
                                Filter.Gt(x => x.SessionEndTime,DateTime.Now)
                );
            return await base.GetListAsync(filter);
        }
        public async Task<List<PromotionSession>> GetActNormalSessionList(long actId, long mallId)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.PromotionID, actId),
                                Filter.Eq(x => x.MallID, mallId),
                                Filter.Eq(x => x.IsExpire, false),
                                Filter.Eq(x => x.IsDel, false)
                );
            return await base.GetListAsync(filter);
        }
        #endregion
    }
}
