using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using MongoDB.Driver;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(IGroupItemRepository))]
    public  class GroupItemRepository : BaseRepository_Mongo<GroupItem, long>, IGroupItemRepository
    {


        class GroupItemRepositorySync : BaseSyncRepository<GroupItem, long>
        {

            public GroupItem GetGroupItemSync(long mallId, long tuanId, long groupId,string orderId)
            {
                if (string.IsNullOrEmpty(orderId)||mallId <= 0 || tuanId <= 0 || groupId<=0)
                    return null;
                var filter =Filter.Eq(t => t.MallId, mallId)
                    & Filter.Eq(t => t.TuanId, tuanId)
                    & Filter.Eq(t => t.OrderId, orderId)
                    & Filter.Eq(t => t.GroupId, groupId)
                    & Filter.Eq(t => t.OfferedStatus, OfferedGroupStatus.Offering);
                return base.Get(filter);
            }

            /// <summary>
            /// 参团失败处理结果
            /// </summary>
            /// <param name="groupItem"></param>
            public void  UpdateOfferedGroupFailedResult(GroupItem groupItem)
            {
                if (groupItem.MallId <= 0 || groupItem.TuanId <= 0 || groupItem.GroupId<=0)
                    return;
                var filter = Filter.Eq(nameof(GroupItem.ID), groupItem.ID)
                 & Filter.Eq(nameof(GroupItem.MallId), groupItem.MallId)
                 & Filter.Eq(nameof(GroupItem.TuanId), groupItem.TuanId)
                 & Filter.Eq(nameof(GroupItem.GroupId), groupItem.GroupId); 
                var update = Update.Set(nameof(GroupItem.OfferedStatus), groupItem.OfferedStatus);
                 base.UpdateOne(filter, update);
            }




            /// <summary>
            /// 同步获取参团成功的拼团记录
            /// </summary>
            /// <param name="mallId"></param>
            /// <param name="tuanId"></param>
            /// <param name="groupId"></param>
            /// <param name="offeredStatus"></param>
            /// <returns></returns>
            public List<GroupItem> GetGroupItemListSync(long mallId, long tuanId, long groupId, OfferedGroupStatus offeredStatus)
            {
                if (mallId <= 0 || tuanId <= 0)
                    return null;
                var filter = Filter.Eq(t => t.MallId, mallId)
                    & Filter.Eq(t => t.TuanId, tuanId)
                    & Filter.Eq(t => t.GroupId, groupId)
                    & Filter.Eq(t => t.OfferedStatus, offeredStatus);
                return base.GetList(filter);
            }
            /// <summary>
            /// 同步获取该团正在参团和参团成功的记录
            /// </summary>
            /// <param name="mallId"></param>
            /// <param name="tuanId"></param>
            /// <param name="groupId"></param>
            /// <param name="offeredStatusList"></param>
            /// <returns></returns>
            public List<GroupItem> GetGroupItemListSync(long mallId, long tuanId, long groupId,List<OfferedGroupStatus> offeredStatusList)
            {
                if (mallId <= 0 || tuanId <= 0 || groupId<=0)
                    return null;
                var filter = Filter.Eq(t => t.MallId, mallId)
                    & Filter.Eq(t => t.TuanId, tuanId)
                    & Filter.Eq(t => t.GroupId, groupId);
                if (offeredStatusList.Count > 0)
                {
                    filter = filter & Filter.In(t => t.OfferedStatus, offeredStatusList);
                }
                return base.GetList(filter);
            }
        }
        GroupItemRepositorySync _syncRepository = null;
        GroupItemRepositorySync SyncRepository
        {
            get
            {
                if (_syncRepository == null)
                {
                    lock (this)
                    {
                        if (_syncRepository == null)
                            _syncRepository = new GroupItemRepositorySync();
                    }
                }
                return _syncRepository;
            }
        }



        public GroupItem GetGroupItemSync(long mallId, long tuanId, long groupId, string orderId)
        {
            return SyncRepository.GetGroupItemSync(mallId, tuanId, groupId, orderId);
        }



        /// <summary>
        /// 同步获取拼团参团成功记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupId"></param>
        /// <param name="offeredStatus"></param>
        /// <returns></returns>
        public List<GroupItem> GetGroupItemListSync(long mallId, long tuanId, long groupId, OfferedGroupStatus offeredStatus)
        {
            return SyncRepository.GetGroupItemListSync(mallId, tuanId, groupId, offeredStatus);
        }

        /// <summary>
        /// 同步获取该团正在参团和参团成功的记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupId"></param>
        /// <param name="offeredStatusList"></param>
        /// <returns></returns>
        public List<GroupItem> GetGroupItemListSync(long mallId, long tuanId, long groupId, List<OfferedGroupStatus> offeredStatusList)
        {
            return SyncRepository.GetGroupItemListSync(mallId, tuanId, groupId, offeredStatusList);
        }

        /// <summary>
        /// 参团失败处理结果
        /// </summary>
        /// <param name="groupItem"></param>
        public void UpdateOfferedGroupFailedResult(GroupItem groupItem)
        {
            SyncRepository.UpdateOfferedGroupFailedResult(groupItem);
        }





        #region 异步方法

        /// <summary>
        /// 获取用户已参团的拼单记录(参团中和参团成功)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="Count"></param>
        /// <returns></returns>
        public async Task<List<GroupItem>> GetGroupItemList(long mallID, long tuanId, long userId)
        {
            List<OfferedGroupStatus> offeredStatusList = new List<OfferedGroupStatus>();
            offeredStatusList.Add(OfferedGroupStatus.Offering);
            offeredStatusList.Add(OfferedGroupStatus.OfferedSuccess);

            var filter = Filter.Eq(nameof(GroupItem.MallId), mallID)
            & Filter.Eq(nameof(GroupItem.TuanId), tuanId)
            & Filter.Eq(nameof(GroupItem.UserId), userId)
            & Filter.In(nameof(GroupItem.OfferedStatus), offeredStatusList);
            var sort = Sort.Descending(x => x.CreateTime);
            var list = await base.GetListAsync(filter: filter, sort: sort);
            return list;
        }

        /// <summary>
        /// 异步获取多个拼团参团成员拼单记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupIds"></param>
        /// <returns></returns>
        public async Task<List<GroupItem>> GetItemListByGroupIds(long mallID, long tuanId, List<long> groupIds)
        {

            var filter = Filter.Eq(nameof(GroupItem.MallId), mallID)
            & Filter.Eq(nameof(GroupItem.TuanId), tuanId)
            & Filter.Eq(nameof(GroupItem.OfferedStatus), OfferedGroupStatus.OfferedSuccess)
            & Filter.Eq(nameof(GroupItem.IdentityType), GroupIdentityType.Member)
            & Filter.In(nameof(GroupItem.GroupId), groupIds);
            var list = await base.GetListAsync(filter: filter);
            return list;
        }

        /// <summary>
        /// 异步获取拼团参团成员拼单记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupId"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<List<GroupItem>> GetItemListByGroupId(long mallID, long tuanId, long groupId)
        {
            List<OfferedGroupStatus> offeredStatusList = new List<OfferedGroupStatus>();

            offeredStatusList.Add(OfferedGroupStatus.Offering);
            offeredStatusList.Add(OfferedGroupStatus.OfferedSuccess);

            var filter = Filter.Eq(nameof(GroupItem.MallId), mallID)
            & Filter.Eq(nameof(GroupItem.TuanId), tuanId)
            & Filter.In(nameof(GroupItem.OfferedStatus), offeredStatusList)
            & Filter.Eq(nameof(GroupItem.GroupId), groupId);
            //var sort = Sort.Descending(x => x.OffertdSuccessTime);
            var list = await base.GetListAsync(filter: filter);
            return list;
        }
        /// <summary>
        /// 新增参团记录
        /// </summary>
        /// <param name="groupItem"></param>
        /// <returns></returns>
        public async Task InsertGroupItem(GroupItem groupItem)
        {
            await base.InsertAsync(groupItem);
        }
        /// <summary>
        /// 更改参团信息
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        public async Task UpdateOfferedGroupInfo(GroupItem groupItem)
        {
            var filter = Filter.Eq(nameof(GroupItem.ID), groupItem.ID)
             & Filter.Eq(nameof(GroupItem.MallId), groupItem.MallId)
             & Filter.Eq(nameof(GroupItem.TuanId), groupItem.TuanId)
             & Filter.Eq(nameof(GroupItem.GroupId), groupItem.GroupId); ;
            var update = Update.Set(nameof(GroupItem.OffertdSuccessTime), groupItem.OffertdSuccessTime)
                               .Set(nameof(GroupItem.OfferedStatus), groupItem.OfferedStatus);
            await UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 获取用户参团信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
      public async  Task<GroupItem> GetUserGroupItemByGroupId(long mallID, long tuanId, long groupId, long userId)
        {
            List<OfferedGroupStatus> offeredStatusList = new List<OfferedGroupStatus>();
            offeredStatusList.Add(OfferedGroupStatus.Offering);
            offeredStatusList.Add(OfferedGroupStatus.OfferedSuccess);

            var filter = Filter.Eq(nameof(GroupItem.MallId), mallID)
            & Filter.Eq(nameof(GroupItem.TuanId), tuanId)
            & Filter.Eq(nameof(GroupItem.GroupId), groupId)
            & Filter.Eq(nameof(GroupItem.UserId), userId)
            & Filter.In(nameof(GroupItem.OfferedStatus), offeredStatusList);
            return await base.GetAsync(filter: filter);
        }
        #endregion
    }
}
