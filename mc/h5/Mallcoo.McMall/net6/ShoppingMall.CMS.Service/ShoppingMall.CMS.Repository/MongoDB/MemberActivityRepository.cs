using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 勋章 活动
    /// </summary>
    public class MemberActivityRepository : ShoppingMallBaseRepository_Mongo<MemberActivity, long>
    {
        /// <summary>
        /// 获取活动列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ActivityType"></param>
        /// <param name="name"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="IsOnline"></param>
        /// <returns></returns>
        public List<MemberActivity> GetList(long mallId, MemberActivityType activityType, string name, DateTime? beginTime = null, DateTime? endTime = null, bool? isOnline = null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetQuery(mallId, activityType, name, beginTime, endTime, isOnline);
            var project = Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID)
                .Exclude(x => x.Status).Exclude(x => x.JoinItems).Exclude(x => x.JoinType);
            var sort = Sort.Descending(x => x.ID);

            return base.GetList(filter: filter, projection: project, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }

        /// <summary>
        /// 查询条件
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="activityType"></param>
        /// <param name="name"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="isOnline"></param>
        /// <returns></returns>
        private FilterDefinition<MemberActivity> GetQuery(long mallId, MemberActivityType activityType, string name, DateTime? beginTime = null, DateTime? endTime = null, bool? isOnline = null)
        {
            var filter = Filter.Where(x => x.MallID == mallId && x.ActivityType == activityType && x.Status == Mc.Mall.Enum.Status.Normal);
            if (!string.IsNullOrWhiteSpace(name))
            {
                filter = Filter.And(filter, Filter.Where(x => x.Name.Contains(name)));
            }
            if (beginTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.BeginTime >= beginTime.Value));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.EndTime <= endTime.Value));
            }
            if (isOnline.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.IsOnline == isOnline.Value));
            }
            return filter;
        }

        /// <summary>
        /// 获取总数量
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="activityType"></param>
        /// <param name="name"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="isOnline"></param>
        /// <returns></returns>
        public long GetCount(long mallId, MemberActivityType activityType, string name, DateTime? beginTime = null, DateTime? endTime = null, bool? isOnline = null)
        {
            var filter = GetQuery(mallId, activityType, name, beginTime, endTime, isOnline);
            return base.Count(filter: filter);
        }


        /// <summary>
        /// 获取单个活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public MemberActivity GetInfo(long mallId, long id)
        {
            var filter = Filter.Where(x => x.MallID == mallId && x.ID == id && x.Status == Mc.Mall.Enum.Status.Normal);
            var project = Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID)
                .Exclude(x => x.Status);

            return base.Get(filter: filter, projection: project);
        }

        /// <summary>
        /// 获取活动基础信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public MemberActivity GetBase(long mallId, long id)
        {
            var filter = Filter.Where(x => x.MallID == mallId && x.ID == id && x.Status == Mc.Mall.Enum.Status.Normal);
            var project = Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID).Exclude(x => x.JoinItems)
                .Exclude(x => x.Status);
            return base.Get(filter: filter, projection: project);
        }

        /// <summary>
        /// 获取活动基础信息集合
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<MemberActivity> GetListBase(System.Linq.Expressions.Expression<Func<MemberActivity, bool>> func)
        {
            var filter = Filter.Where(func);
            var project = Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID).Exclude(x => x.JoinItems)
                .Exclude(x => x.Status);
            return base.GetList(filter: filter, projection: project);
        }

        /// <summary>
        /// 是否已存在同时段sku
        /// </summary>
        /// <param name="ID">排除指定秒杀id</param>
        /// <returns>返回已存在的specIDs</returns>
        public List<string> GetDuplicateSkuIDs(long ID, long mallID, DateTime beginTime, DateTime endTime, List<string> skuIds, List<long> shopIds, MemberActivityType activityType)
        {
            var filterList = new List<FilterDefinition<MemberActivity>>();
            filterList.Add(Filter.Where(x => x.MallID == mallID && x.Status == Status.Normal && x.ActivityType == activityType));
            if (ID > 0)
            {
                filterList.Add(Filter.Where(t => t.ID != ID));
            }
            filterList.Add(Filter.Where(x =>
            (beginTime <= x.BeginTime && x.BeginTime <= endTime) ||
            (x.EndTime >= beginTime && x.EndTime <= endTime) ||
             (beginTime >= x.BeginTime && beginTime <= x.EndTime) || (endTime >= x.BeginTime && endTime <= x.EndTime)
            ));
            filterList.Add(Filter.ElemMatch(t => t.JoinItems, s => skuIds.Contains(s.SkuId) || shopIds.Contains(s.ShopId)));
            var filter = Filter.And(filterList);

            var list = GetList(filter);
            var existSpecIds = list.SelectMany(t => t.JoinItems.Select(s => s.SkuId)).Where(t => skuIds.Contains(t)).Distinct().ToList();
            return existSpecIds;
        }

        /// <summary>
        /// 是否已存在同时段shop
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="mallID"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="shopIds"></param>
        /// <returns></returns>
        public List<long> GetDuplicateShopIDs(long ID, long mallID, DateTime beginTime, DateTime endTime, List<long> shopIds, MemberActivityType activityType)
        {
            var filterList = new List<FilterDefinition<MemberActivity>>();
            filterList.Add(Filter.Where(x => x.MallID == mallID && x.Status == Status.Normal&& x.ActivityType==activityType));
            if (ID > 0)
            {
                filterList.Add(Filter.Where(t => t.ID != ID));
            }
            filterList.Add(Filter.Where(x =>
            (beginTime <= x.BeginTime && x.BeginTime <= endTime) ||
            (x.EndTime >= beginTime && x.EndTime <= endTime) ||
             (beginTime >= x.BeginTime && beginTime <= x.EndTime) || (endTime >= x.BeginTime && endTime <= x.EndTime)
            ));
            filterList.Add(Filter.ElemMatch(t => t.JoinItems, s => shopIds.Contains(s.ShopId)));
            var filter = Filter.And(filterList);

            var list = GetList(filter);
            var existSpecIds = list.SelectMany(t => t.JoinItems.Select(s => s.ShopId)).Where(t => shopIds.Contains(t)).Distinct().ToList();
            return existSpecIds;
        }

        /// <summary>
        /// 获取同一时段的活动
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="mallID"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public List<MemberActivity> GetDuplicateActs(long ID, long mallID, DateTime beginTime, DateTime endTime, MemberActivityType activityType)
        {
            var filterList = new List<FilterDefinition<MemberActivity>>();
            filterList.Add(Filter.Where(x => x.MallID == mallID && x.Status == Status.Normal && x.ActivityType == activityType));
            if (ID > 0)
            {
                filterList.Add(Filter.Where(t => t.ID != ID));
            }
            filterList.Add(Filter.Where(x =>
            (beginTime <= x.BeginTime && x.BeginTime <= endTime) ||
            (x.EndTime >= beginTime && x.EndTime <= endTime) ||
             (beginTime >= x.BeginTime && beginTime <= x.EndTime) || (endTime >= x.BeginTime && endTime <= x.EndTime)
            ));
            var filter = Filter.And(filterList);

            return GetList(filter);
        }

    }
}
