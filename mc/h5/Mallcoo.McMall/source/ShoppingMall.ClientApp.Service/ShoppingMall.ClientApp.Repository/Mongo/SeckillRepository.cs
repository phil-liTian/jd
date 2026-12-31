using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 秒杀活动
    /// </summary>
    public class SeckillRepository : ShoppingMallBaseRepository_Mongo<Seckill, long>
    {
        /// <summary>
        /// 获取秒杀时段
        /// </summary>
        /// <param name="activityDate">活动日期</param>
        public List<SeckillPeriod> GetPeriodList(long mid, DateTime activityDate)
        {
            var list = GetList(t => t.MallID == mid && t.ActivityType == SeckillType.TimePeriod && t.ActivityDate == activityDate && t.Status == Mallcoo.Lib.Enum.Status.Normal && t.IsOnline);
            var periods = list.Select(t => t.Period).Distinct().OrderBy(t => t).ToList();
            return periods;
        }
        /// <summary>
        /// 老秒杀活动类型专属 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="beginDate"></param>
        /// <param name="endDate"></param>
        /// <param name="period"></param>
        /// <returns></returns>
        private FilterDefinition<Seckill> GetListFilter(long mid, DateTime beginDate, DateTime endDate, SeckillPeriod? period)
        {
            var filterList = new List<FilterDefinition<Seckill>>();

            // 指定商场、正常状态、已上线的秒杀活动
            filterList.Add(Filter.Where(t => t.MallID == mid && t.Status == Status.Normal && t.IsOnline == true));
            filterList.Add(Filter.Where(t => t.ActivityDate >= beginDate && t.ActivityDate <= endDate));
            filterList.Add(Filter.Where(t => t.ActivityType == SeckillType.TimePeriod));
            if (period.HasValue)
            {
                filterList.Add(Filter.Where(t => t.Period == period));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 获取所有活动的秒杀商品列表(商城首页秒杀)
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="beginDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <param name="period">秒杀时段</param>
        /// <returns></returns>
        public List<Seckill> GetList(long mid, DateTime beginDate, DateTime endDate, SeckillPeriod? period, int pi = 1, int ps = 10)
        {
            var filter = GetListFilter(mid, beginDate, endDate, period);
            return this.GetPageList(filter, pi, ps, Sort.Descending(t => t.Rank));
        }

        public long GetCount(long mid, DateTime beginDate, DateTime endDate, SeckillPeriod? period)
        {
            var filter = GetListFilter(mid, beginDate, endDate, period);
            return this.Count(filter);
        }

        public Seckill Get(long mid, long ID)
        {
            return this.Get(t => t.MallID == mid && t.ID == ID && t.Status == Status.Normal && t.IsOnline == true);
        }

        /// <summary>
        /// 获取当前有效的秒杀
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="activityDate"></param>
        /// <returns></returns>
        public List<Seckill> GetCurListByIDs(long mid, List<long> seckillIDs)
        {
            var activityTime = DateTime.Now;
            var filterList = new List<FilterDefinition<Seckill>>();
            filterList.Add(Filter.Where(t => t.MallID == mid && t.Status == Status.Normal && t.IsOnline == true));
            filterList.Add(Filter.Where(t => seckillIDs.Contains(t.ID) && activityTime >= t.BeginTime && activityTime < t.EndTime));
            var filter = Filter.And(filterList);

            return this.GetList(filter);
        }

        /// <summary>
        /// 获取SKU的当前秒杀
        /// </summary>
        public Seckill GetCurBySkuValue(long mid, string propertyValueIds, long? seckillID)
        {
            var now = DateTime.Now;
            var filterList = new List<FilterDefinition<Seckill>>();
            filterList.Add(Filter.Where(t => t.MallID == mid && t.Status == Status.Normal && t.IsOnline == true));
            filterList.Add(Filter.Where(t => now >= t.BeginTime && now < t.EndTime));
            filterList.Add(Filter.ElemMatch(t => t.Items, s => s.PropertyValueIds == propertyValueIds));
            if (seckillID > 0)
            {
                filterList.Add(Filter.Where(t => t.ID == seckillID));
            }
            var filter = Filter.And(filterList);

            return this.Get(filter, sort: Sort.Descending(o => o.Rank));
        }

        /// <summary>
        /// 获取SKU的秒杀预告
        /// </summary>
        public Seckill GetFutureBySkuValue(long mid, string propertyValueIds, long? seckillID)
        {
            var now = DateTime.Now;
            var filterList = new List<FilterDefinition<Seckill>>();
            filterList.Add(Filter.Where(t => t.MallID == mid && t.Status == Status.Normal && t.IsOnline == true));
            filterList.Add(Filter.Where(t => now < t.BeginTime));
            filterList.Add(Filter.ElemMatch(t => t.Items, s => s.PropertyValueIds == propertyValueIds));
            if (seckillID > 0)
            {
                filterList.Add(Filter.Where(t => t.ID == seckillID));
            }
            var filter = Filter.And(filterList);

            return this.Get(filter, sort: Sort.Descending(o => o.Rank));
        }


        /// <summary>
        /// 筛选有当前秒杀的propertyValueIds
        /// </summary>
        public List<Seckill> GetCurListBySkuValues(long mid, List<string> propertyValueIdsList)
        {
            var activityTime = DateTime.Now;
            var filterList = new List<FilterDefinition<Seckill>>();
            filterList.Add(Filter.Where(t => t.MallID == mid && t.Status == Status.Normal && t.IsOnline == true));
            filterList.Add(Filter.Where(t => activityTime >= t.BeginTime && activityTime < t.EndTime));
            filterList.Add(Filter.ElemMatch(t => t.Items, s => propertyValueIdsList.Contains(s.PropertyValueIds)));
            var filter = Filter.And(filterList);

            return this.GetList(filter, sort: Sort.Descending(o => o.Rank));
        }

        /// <summary>
        /// 筛选有当前秒杀的propertyValueIds
        /// </summary>
        public List<Seckill> GetCurListBySkuValues(long mid, List<string> propertyValueIdsList, List<long> secillIds)
        {
            var activityTime = DateTime.Now;
            var filterList = new List<FilterDefinition<Seckill>>();
            filterList.Add(Filter.Where(t => t.MallID == mid && t.Status == Status.Normal && t.IsOnline == true));
            filterList.Add(Filter.Where(t => activityTime >= t.BeginTime && activityTime < t.EndTime));
            filterList.Add(Filter.Where(t => secillIds.Contains(t.ID)));
            filterList.Add(Filter.ElemMatch(t => t.Items, s => propertyValueIdsList.Contains(s.PropertyValueIds)));
            var filter = Filter.And(filterList);

            return this.GetList(filter, sort: Sort.Descending(o => o.Rank));
        }


        /// <summary>
        /// 获取当前与即将只开始的秒杀
        /// </summary>
        /// <returns></returns>
        public List<Seckill> GetSeckillByMallId(long mid, List<string> propertyValueIdsList)
        {
            var now = DateTime.Now;
            var filterList = new List<FilterDefinition<Seckill>>();
            filterList.Add(Filter.Where(t => t.MallID == mid && t.Status == Status.Normal && t.IsOnline == true));
            filterList.Add(Filter.Where(t => now < t.EndTime));
            filterList.Add(Filter.ElemMatch(t => t.Items, s => propertyValueIdsList.Contains(s.PropertyValueIds)));
            var filter = Filter.And(filterList);

            return this.GetList(filter, sort: Sort.Descending(o => o.Rank));
        }


        /// <summary>
        /// 根据商场Id 获取当前的秒杀活动
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public List<Seckill> GetCurSeckillByMallID(long mid, List<string> propertyValueIdsList)
        {
            var now = DateTime.Now;
            var filterList = new List<FilterDefinition<Seckill>>();
            filterList.Add(Filter.Where(t => t.MallID == mid && t.Status == Status.Normal && t.IsOnline == true));
            filterList.Add(Filter.Where(t => now >= t.BeginTime && now < t.EndTime));
            filterList.Add(Filter.ElemMatch(t => t.Items, s => propertyValueIdsList.Contains(s.PropertyValueIds)));
            var filter = Filter.And(filterList);

            return this.GetList(filter, sort: Sort.Descending(o => o.Rank));
        }


        /// <summary>
        /// 根据商场Id 获取秒杀预告
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public List<Seckill> GetFutureSeckillByMallID(long mid, List<string> propertyValueIdsList)
        {
            var now = DateTime.Now;
            var filterList = new List<FilterDefinition<Seckill>>();
            filterList.Add(Filter.Where(t => t.MallID == mid && t.Status == Status.Normal && t.IsOnline == true));
            filterList.Add(Filter.Where(t => now < t.BeginTime));
            filterList.Add(Filter.ElemMatch(t => t.Items, s => propertyValueIdsList.Contains(s.PropertyValueIds)));

            var filter = Filter.And(filterList);
            return this.GetList(filter, sort: Sort.Descending(o => o.Rank));
        }

        #region 秒杀二期
        /// <summary>
        /// 长有效期类型获取活动列表  获取所有上线的并且时间有效的活动 按照活动权重排序 
        /// 获取前6个
        /// </summary>
        /// <param name="mallId"></param>
        public List<Seckill> GetActivities(long mallId, int pi = 1, int ps = 6)
        {
            var now = DateTime.Now;
            var filterList = new List<FilterDefinition<Seckill>>();
            filterList.Add(Filter.Where(t => t.MallID == mallId && t.Status == Status.Normal && t.IsOnline));
            filterList.Add(Filter.Where(t => now < t.EndTime));
            filterList.Add(Filter.Where(t => t.ActivityType == SeckillType.ValidityPeriod));
            var filter = Filter.And(filterList);
            //SortDefinition<Seckill> sort = Sort.Descending(x => x.Rank).Ascending(x => x.BeginTime);
            var sort = Sort.Combine(new List<SortDefinition<Seckill>> {
                Sort.Descending(x => x.Rank),
                Sort.Descending(x => x.BeginTime)
            });
            var project = Projection
                .Exclude(x => x.CreateTime)
                .Exclude(x => x.Creator)
                .Exclude(x => x.CreatorID)
                .Exclude(x => x.Status)
                .Exclude(x => x.UpdateTime)
                .Exclude(x => x.Updator)
                .Exclude(x => x.UpdatorID);
            return this.GetList(filter, project, sort, limit: ps, skip: (pi - 1) * ps);
        }

        #endregion

        /// <summary>
        /// 获取商场的秒杀活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<Seckill> GetList(long mallId, int maxCount)
        {
            var now = DateTime.Now;
            var filter = Filter.Where(t => t.MallID == mallId && t.Status == Status.Normal && t.IsOnline == true);
            filter = Filter.And(filter, Filter.Where(t => now >= t.BeginTime && now < t.EndTime));
            filter = Filter.And(filter, Filter.Where(t => t.Items != null));
            var project = Projection.Include(x => x.Items).Include(x => x.ID).Include(x => x.MallID);
            return GetList(filter: filter, projection: project, limit: maxCount);
        }


        /// <summary>
        /// 获取秒杀活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="classify"></param>
        /// <returns></returns>
        public List<Seckill> GetActivities(long mallId, long shopId, SeckillClassify classify)
        {
            var now = DateTime.Now;
            var filterList = new List<FilterDefinition<Seckill>>();
            filterList.Add(Filter.Where(t => t.MallID == mallId && t.Status == Status.Normal && t.IsOnline && t.Classify == classify));
            filterList.Add(Filter.Where(t => t.ActivityType == SeckillType.ValidityPeriod));
            filterList.Add(Filter.Where(t => now < t.EndTime));
            if (classify == SeckillClassify.Shop)
            {
                filterList.Add(Filter.Where(t => t.ShopID == shopId));
            }
            var filter = Filter.And(filterList);
            var sort = Sort.Combine(new List<SortDefinition<Seckill>> {
                Sort.Descending(x => x.Rank),
                Sort.Ascending(x => x.BeginTime)
            });
            var project = Projection
                .Exclude(x => x.CreateTime)
                .Exclude(x => x.Creator)
                .Exclude(x => x.CreatorID)
                .Exclude(x => x.Status)
                .Exclude(x => x.UpdateTime)
                .Exclude(x => x.Updator)
                .Exclude(x => x.UpdatorID);
            return this.GetList(filter, project, sort);
        }

        /// <summary>
        ///  获取 秒杀活动
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="type"> 1 商场所有包括商户  2 仅商户</param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public List<Seckill> GetActivityList(long mallID, long shopID, int type)
        {
            var now = DateTime.Now;
            var filter = Filter.Where(t => t.MallID == mallID && t.Status == Status.Normal && now < t.EndTime && t.ActivityType == SeckillType.ValidityPeriod && t.IsOnline && t.ActivityType == SeckillType.ValidityPeriod);
            if (shopID > 0)
            {
                filter &= Filter.Where(t => t.ShopID == shopID);
            }
            else if (type == 2)
            {
                filter &= Filter.Where(t => t.Classify == SeckillClassify.Shop);
            }

            var project = Projection
              .Exclude(x => x.CreateTime)
              .Exclude(x => x.Creator)
              .Exclude(x => x.CreatorID)
              .Exclude(x => x.Status)
              .Exclude(x => x.UpdateTime)
              .Exclude(x => x.Updator)
              .Exclude(x => x.UpdatorID);
            return this.GetList(filter, project);
        }
    }
}
