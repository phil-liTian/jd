using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class SeckillRepository : ShoppingMallBaseRepository_Mongo<Seckill, long>
    {
        public List<Seckill> GetCurByMallID(long mid, List<string> propertyValueIdsList, List<long> seckillIds, DateTime time)
        {
            var now = DateTime.Now;
            var filterList = new List<FilterDefinition<Seckill>>();
            filterList.Add(Filter.Where(t => t.MallID == mid && t.Status == Status.Normal && t.IsOnline == true));
            filterList.Add(Filter.Where(t => time >= t.BeginTime && time < t.EndTime && now <= t.EndTime));
            filterList.Add(Filter.In(t => t.ID, seckillIds));
            filterList.Add(Filter.ElemMatch(t => t.Items, s => propertyValueIdsList.Contains(s.PropertyValueIds)));
            var filter = Filter.And(filterList);

            return this.GetList(filter, sort: Sort.Descending(o => o.Rank));
        }


        public List<Seckill> GetList(long malllId, int pageIndex = 1, int pageSize = 10)
        {
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID).Include(x => x.Items);
            var sort = Sort.Ascending(x => x.ID);
            var filter = Filter.Where(x => x.MallID == malllId && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            return this.GetList(filter: filter, projection: projection, sort: sort, skip: (pageIndex - 1) * pageSize, limit: pageSize);
        }

        /// <summary>
        /// 获取参与商品的活动
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="propertyValueIds"></param>
        /// <returns></returns>
        public List<Seckill> GetListBySkuId(long mid, List<string> propertyValueIds)
        {
            var filterList = new List<FilterDefinition<Seckill>>();
            filterList.Add(Filter.Where(t => t.MallID == mid && t.Status == Status.Normal));
            filterList.Add(Filter.ElemMatch(t => t.Items, s => propertyValueIds.Contains(s.PropertyValueIds)));
            var sort = Sort.Descending(x => x.EndTime);
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID).Include(x => x.Items);
            var filter = Filter.And(filterList);
            return this.GetList(filter: filter, projection: projection, sort: sort);
        }

        /// <summary>
        /// 获取过期待处理的活动
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public List<Seckill> GetExpireAct(int limit)
        {
            var now = DateTime.Now;
            var filter = Filter.Where(x => x.EndTime < now && x.StockReleaseType == 1 && !x.IsRelease && x.IsOnline && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID).Include(x => x.Items);
            var sort = Sort.Ascending(x => x.EndTime);
            return this.GetList(filter: filter, projection: projection, sort: sort,limit: limit);
        }

    }
}
