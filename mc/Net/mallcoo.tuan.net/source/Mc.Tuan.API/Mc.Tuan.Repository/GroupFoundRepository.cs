using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using MongoDB.Driver;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(IGroupFoundRepository))]
    public class GroupFoundRepository : BaseRepository_Mongo<GroupFound, long>, IGroupFoundRepository
    {

        class GroupFoundRepositorySync : BaseSyncRepository<GroupFound, long>
        {
            /// <summary>
            /// 同步获取单个拼团记录
            /// </summary>
            /// <param name="mallId"></param>
            /// <param name="tuanId"></param>
            /// <param name="groupId"></param>
            /// <returns></returns>
            public GroupFound GetGroupFoundSync(long mallId, long tuanId,long groupId)
            {
                if (mallId < 0 || tuanId <= 0)
                    return null;
                var filter = Filter.Eq(t => t.ID, groupId)
                    & Filter.Eq(t => t.MallId, mallId)
                     &Filter.Eq(t => t.TuanId, tuanId);
                return base.Get(filter);
            }

            /// <summary>
            /// 回滚参团人数
            /// </summary>
            /// <param name="groupId"></param>
            public void DeductOfferedNumberSync(long groupId)
            {
                if (groupId < 0)
                    return;
                var filter = Filter.Eq(t => t.ID, groupId);
                var update = Update.Inc(t => t.OfferedNumber, -1);
                base.UpdateOne(filter, update);
            }

            /// <summary>
            /// 同步更改拼团结果
            /// </summary>
            /// <param name="group"></param>
            public void UpdateGroupResultSync(GroupFound group)
            {
                var filter = Filter.Eq(nameof(GroupFound.ID), group.ID)
                 & Filter.Eq(nameof(GroupFound.MallId), group.MallId)
                 & Filter.Eq(nameof(GroupFound.TuanId), group.TuanId);


                if (group.GroupStatus == GroupStatus.SpellSuccess)
                {
                    var update = Update.Set(nameof(GroupFound.GroupStatus), group.GroupStatus)
                                       .Set(nameof(GroupFound.FormSuccessTime), group.FormSuccessTime)
                                       .Set(nameof(GroupFound.FoundGroupWay), group.FoundGroupWay);
                    base.UpdateOne(filter, update);
                }
                else
                {
                    var update = Update.Set(nameof(GroupFound.GroupStatus), group.GroupStatus)
                                   .Set(nameof(GroupFound.FormFailedTime), group.FormFailedTime);
                    base.UpdateOne(filter, update);
                }
            }


        }

        GroupFoundRepositorySync  _syncRepository = null;
        GroupFoundRepositorySync  SyncRepository
        {
            get
            {
                if (_syncRepository == null)
                {
                    lock (this)
                    {
                        if (_syncRepository == null)
                            _syncRepository = new GroupFoundRepositorySync();
                    }
                }
                return _syncRepository;
            }
        }
        /// <summary>
        /// 回滚参团人数
        /// </summary>
        /// <param name="groupId"></param>
        public void DeductOfferedNumberSync(long groupId)
        {
            SyncRepository.DeductOfferedNumberSync(groupId);
        }

        /// <summary>
        /// 更改拼团结果
        /// </summary>
        /// <param name="group"></param>
        public void UpdateGroupResultSync(GroupFound group)
        {
            SyncRepository.UpdateGroupResultSync(group);
        }

        /// <summary>
        /// 同步获取单个拼团记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public GroupFound GetGroupFoundSync(long mallId, long tuanId, long groupId)
        {
            return SyncRepository.GetGroupFoundSync(mallId, tuanId, groupId);
        }
        #region 异步方法

        /// <summary>
        /// 获取正在拼单的拼主信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanid"></param>
        /// <param name="Count"></param>
        /// <returns></returns>
        public async Task<List<GroupFound>> GetGroupFoundList(long mallID, long tuanId, int pageIndex, int Count)
        {

            var f = Filter.Where(x => x.MallId == mallID && x.TuanId == tuanId
            && x.GroupStatus == GroupStatus.Spelling);
            var sort = Sort.Combine(Sort.Descending(x => x.OpenGroupTime));
            var list = await base.GetListAsync(filter: f, sort: sort, limit: Count, skip: pageIndex);
            return list;
        }

        /// <summary>
        /// 获取已经参加的正在拼单列表(拼单中,拼团人数未满)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupOrderId"></param>
        /// <param name="Count"></param>
        /// <returns></returns>
        public async Task<List<GroupFound>> GetOfferedGroupList(long mallID, long tuanId, List<long> groupOrderId, int Count,int groupPeopleNum)
        {
            var filter = Filter.Where(it => it.MallId == mallID && it.TuanId == tuanId
            && it.GroupStatus == GroupStatus.Spelling
            && it.OfferedNumber<groupPeopleNum && groupOrderId.Contains(it.ID));
            var sort = Sort.Ascending(x => x.OpenGroupTime);
            var list = await base.GetListAsync(filter: filter, sort: sort, limit: Count);
            return list;
        }

        /// <summary>
        /// 获取该团购多个拼主信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanIds"></param>
        /// <returns></returns>
        public async Task<List<GroupFound>> GetGroupMasterInfos(long mallID, List<long> tuanIds)
        {
            var filter = Filter.Eq(nameof(GroupFound.MallId), mallID)
                & Filter.Eq(nameof(GroupFound.GroupStatus), GroupStatus.Spelling)
              & Filter.In(nameof(GroupFound.TuanId), tuanIds);
            var list = await base.GetListAsync(filter: filter);
            return list;
        }
        /// <summary>
        /// 获取正在拼单列表(拼单中,拼团人数未满)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanId"></param>
        /// <param name="Count"></param>
        /// <param name="groupIds"></param>
        /// <returns></returns>
        public async Task<List<GroupFound>> GetGroupList(long mallID, long tuanId, int Count, List<long> groupIds, int groupPeopleNum)
        {
            var filter = Filter.And(Filter.Eq(nameof(GroupFound.MallId), mallID),
                Filter.Eq(nameof(GroupFound.GroupStatus), GroupStatus.Spelling),
                Filter.Eq(nameof(GroupFound.TuanId), tuanId), Filter.Lt(nameof(GroupFound.OfferedNumber), groupPeopleNum));
            if (groupIds!=null&&groupIds.Count > 0)
            {             
                filter = Filter.And(filter, Filter.Nin(nameof(GroupFound.ID), groupIds));
            }
            var sort = Sort.Ascending(nameof(GroupFound.OpenGroupTime));
            var list = await base.GetListAsync(filter: filter, sort: sort, limit: Count);
            return list;
        }

        /// <summary>
        /// 异步获取拼单记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public async Task<GroupFound> GetGroupDetail(long mallID, long tuanId, long groupId)
        {
            if (mallID < 0 || tuanId <= 0|| groupId<=0)
                return null;
            var filter = Filter.Eq(nameof(GroupFound.MallId), mallID)
            & Filter.Eq(nameof(GroupFound.TuanId), tuanId)
            & Filter.Eq(nameof(GroupFound.ID), groupId);
            return await base.GetAsync(filter: filter);
        }

        /// <summary>
        /// 添加拼团信息
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        public  async Task InsertGroupFound(GroupFound group)
        {
           await base.InsertAsync(group);
        }

        /// <summary>
        /// 参加拼团，增加参团人数
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public async Task UpdateGroupOfferedNumber(long groupId, long mallId, long tuanId)
        {
            if (groupId < 0)
                return;
            var filter = Filter.Eq(t => t.ID, groupId)
                & Filter.Eq(t => t.MallId, mallId)
                & Filter.Eq(t => t.TuanId, tuanId);
            var update = Update.Inc(t => t.OfferedNumber, 1);
            await base.UpdateOneAsync(filter, update);
        }

        public async Task<bool> UpdateGroupOfferedNumberInc(long groupId, long mallId, long tuanId,int groupPeopleNumber)
        {
            if (groupId < 0)
                return false;
            var filter = Filter.Eq(t => t.ID, groupId)
                & Filter.Eq(t => t.MallId, mallId)
                & Filter.Eq(t => t.TuanId, tuanId)
                & Filter.Lt(t => t.OfferedNumber,groupPeopleNumber);
            
            var update = Update.Inc(t => t.OfferedNumber, 1);
            var upEn = await base.FindOneAndUpdateAsync(filter, update);
            return upEn != null;
        }

        /// <summary>
        /// 更改拼团开团信息
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        public async Task UpdateOpenGroupInfo(GroupFound group)
        {
            var filter = Filter.Eq(nameof(GroupFound.ID), group.ID)
             & Filter.Eq(nameof(GroupFound.MallId), group.MallId)
             & Filter.Eq(nameof(GroupFound.TuanId), group.TuanId);
            var update = Update.Set(nameof(GroupFound.GroupStatus), group.GroupStatus)
                               .Set(nameof(GroupFound.OpenGroupTime), group.OpenGroupTime)
                               .Set(nameof(GroupFound.ExpireTime), group.ExpireTime);
            await UpdateOneAsync(filter, update);
        }


        /// <summary>
        /// 获取正在拼单人数
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public async Task<List<GroupFound>> GetSpellingOrderList(long mallId, long tuanId)
        {
            var filter = Filter.And(Filter.Eq(nameof(GroupFound.MallId), mallId),
                 Filter.Eq(nameof(GroupFound.GroupStatus), GroupStatus.Spelling),
                 Filter.Eq(nameof(GroupFound.TuanId), tuanId));

            var projection = Projection.Include(nameof(GroupFound.ID)).Include(nameof(GroupFound.OfferedNumber));
            return await this.GetListAsync(filter, projection);
        }

        /// <summary>
        /// 查询拼单导出数据
        /// </summary>
        /// <param name="model"></param>
        /// <param name="pageIndex"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<GroupFound>> GetGroupOrdersByQueryModel(GroupOrderQueryModel model, int pageIndex, int limit)
        {
            List<FilterDefinition<GroupFound>> filterList = new List<FilterDefinition<GroupFound>>();
            filterList.Add(Filter.Where(x => x.MallId ==model.MallID));
            if (!string.IsNullOrEmpty(model.BeginTime))
            {
                filterList.Add(Filter.Where(x => x.FormSuccessTime >= DateTime.Parse(model.BeginTime + " 00:00:00")));
            }
            if (!string.IsNullOrEmpty(model.EndTime))
            {
                filterList.Add(Filter.Where(x => x.FormSuccessTime <= DateTime.Parse(model.EndTime + " 23:59:59")));
            }
            if (!string.IsNullOrEmpty(model.OpenBeginTime))
            {
                filterList.Add(Filter.Where(x => x.OpenGroupTime >= DateTime.Parse(model.OpenBeginTime + " 00:00:00")));
            }
            if (!string.IsNullOrEmpty(model.OpenEndTime))
            {
                filterList.Add(Filter.Where(x => x.OpenGroupTime <= DateTime.Parse(model.OpenEndTime + " 23:59:59")));
            }
            if (!string.IsNullOrEmpty(model.GoodsName))
            {
                filterList.Add(Filter.Where(x => x.TuanName.Contains(model.GoodsName)));
            }
            if (!string.IsNullOrEmpty(model.Id))
            {
                filterList.Add(Filter.Where(x => x.ID == long.Parse(model.Id)));
            }
            if (!string.IsNullOrEmpty(model.Mobile))
            {
                filterList.Add(Filter.Where(x => x.Mobile == model.Mobile));
            }
            if (!string.IsNullOrEmpty(model.FoundGroupWay))
            {
                filterList.Add(Filter.Where(x => x.FoundGroupWay == (Enum.FoundGroupWayType)int.Parse(model.FoundGroupWay)));
            }
            if (!string.IsNullOrEmpty(model.MasterPriceType))
            {
                filterList.Add(Filter.Where(x => x.HasMasterPriceType == (Enum.GroupMasterPriceType)int.Parse(model.MasterPriceType)));
            }
            if (!string.IsNullOrEmpty(model.GroupStatus))
            {
                GroupStatus gs = (GroupStatus)int.Parse(model.GroupStatus);
                switch (gs)
                {
                    case GroupStatus.SpellSuccess:

                        filterList.Add(Filter.Where(x => x.GroupStatus == GroupStatus.SpellSuccess));
                        break;
                    case GroupStatus.SpellFailed:
                        filterList.Add(Filter.Where(x => x.GroupStatus == GroupStatus.SpellFailed));
                        break;
                    case GroupStatus.Spelling:
                        filterList.Add(Filter.Where(x => x.GroupStatus == GroupStatus.Spelling || x.GroupStatus == GroupStatus.WaitOpen));
                        break;
                    default:
                        break;
                }
            }
          var  filter = Filter.And(filterList);

            var list = await base.GetListAsync(filter, null, Sort.Descending(x => x.ID), limit, pageIndex * limit);
            return list;
        }


        #endregion
    }
}
