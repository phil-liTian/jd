using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.Task.Repository
{
    public class GroupActivityRepository : ShoppingMallBaseRepository_Mongo<GroupActivity, long>
    {
        public List<GroupActivity> GetList(long malllId,int pageIndex=1,int pageSize=10) {
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID);
            var sort = Sort.Ascending(x => x.ID);
            var filter = Filter.Where(x => x.MallID == malllId && x.Status == Status.Normal);
            return this.GetList(filter: filter, projection: projection, sort: sort, skip: (pageIndex - 1) * pageSize, limit: pageSize);
        }

        /// <summary>
        /// 获取拼团活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<long> GetActIds(long mallId) {
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID);
            var sort = Sort.Ascending(x => x.ID);
            var filter = Filter.Where(x => x.MallID == mallId && x.Status == Status.Normal);
            return this.GetList(filter: filter, projection: projection, sort: sort).Select(x=>x.ID).ToList();
        }

        /// <summary>
        /// 获取拼团过期活动
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public List<GroupActivity> GetExpireAct(int limit)
        {
            var now = DateTime.Now;
            var filter = Filter.Where(x => x.ETime < now && x.StockReleaseType == 1 && !x.IsRelease && x.IsOnLine && x.Status == Status.Normal);
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID);
            var sort = Sort.Ascending(x => x.ETime);
            return this.GetList(filter: filter, projection: projection, sort: sort, limit: limit);
        }
    }
}
