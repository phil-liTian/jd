using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Mc.Tuan.Util;
using MongoDB.Driver;

namespace Mc.Tuan.MP.Repository
{
    [DependencyIoc(typeof(TuanActivityRepository))]
    public class TuanActivityRepository : BaseRepository_Mongo<TuanActivity, long>
    {
        /// <summary>
        /// 查询条件
        /// </summary>
        private FilterDefinition<TuanActivity> filter;

        /// <summary>
        /// 获取营销活动列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<TuanActivity>, long>> GetList(long mallID, string name, string type, int pageIndex, int pageSize)
        {
            long count = await GetFilter(mallID, name, type);
            var list = await base.GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return new Tuple<List<TuanActivity>, long>(list, count);
        }
        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<long> GetFilter(long mallID, string name = "", string type = "")
        {
            List<FilterDefinition<TuanActivity>> filterList = new List<FilterDefinition<TuanActivity>>();
            filterList.Add(Filter.Where(x => x.MallId == mallID && x.Status != TuanActivityStatus.Deleted));

            if (!string.IsNullOrEmpty(name))
            {
                filterList.Add(Filter.Where(x => x.Name.Contains(name)));
            }
            if (!string.IsNullOrEmpty(type))
            {
                filterList.Add(Filter.Where(x => x.Type == (TuanActivityType)int.Parse(type)));
            }
            filter = Filter.And(filterList);
            return await base.CountAsync(filter: filter);
        }
        /// <summary>
        /// 改变营销活动状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<bool> ChangeStatus(long id, string updator, long userId)
        {
            var filter = Filter.Eq(nameof(TuanActivity.ID), id);
            var update = Update.Set(nameof(TuanActivity.Status), TuanActivityStatus.Deleted)
                               .Set(nameof(TuanActivity.UpdateUserID), userId)
                               .Set(nameof(TuanActivity.Updator), updator)
                               .Set(nameof(TuanActivity.UpdateTime), DateTime.Now);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 更改营销活动版本号
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> UpdateActivityVersion(long id)
        {
            var filter = Filter.Eq(nameof(TuanActivity.ID), id);
            var update = Update.Inc(nameof(TuanActivity.Version), 1);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 是否存在相同标签名称
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tagName"></param>
        /// <returns></returns>
        public async Task<bool> IsExistSameActivityTagName(long mallID, string tagName, long activityId = 0)
        {
            var f = Filter.Where(x => x.MallId == mallID
              && x.Status == Enum.TuanActivityStatus.Normal
              && x.TagName == tagName);

            if (activityId > 0)
            {
                f = Filter.And(f, Filter.Where(x => x.ID != activityId));
            }
            var activity = await GetAsync(f);
            return activity != null;
        }

        /// <summary>
        /// 查询团购营销活动列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<TuanActivity>> QueryTuanActivityList(long mallID, string name, int type, int limitType, int pageIndex, int pageSize)
        {
            var filter =  GetQueryCondition(mallID, type, limitType, name);
            return await base.GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
        }
        /// <summary>
        /// 查询数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <param name="limitType"></param>
        /// <returns></returns>
        public async Task<long> CountTuanActivityList(long mallID, int type, int limitType, string name)
        {
            var filter = GetQueryCondition(mallID, type, limitType, name);
            return await this.CountAsync(filter);
        }
        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <param name="limitType"></param>
        /// <returns></returns>
        private FilterDefinition<TuanActivity> GetQueryCondition(long mallID, int type, int limitType, string name = "")
        {
            List<FilterDefinition<TuanActivity>> filterList = new List<FilterDefinition<TuanActivity>>();
            filterList.Add(Filter.Where(x => x.MallId == mallID && x.Status != TuanActivityStatus.Deleted));

            if (!string.IsNullOrEmpty(name))
            {
                filterList.Add(Filter.Where(x => x.Name.Contains(name)));
            }
            if (type>0)
            {
                filterList.Add(Filter.Where(x => x.Type == (TuanActivityType)type));
            }
            if (limitType>0)
            {
                filterList.Add(Filter.Where(x => x.GoodsLimitType == (GoodsLimitType)limitType));
            }
            filter = Filter.And(filterList);
            return filter;
        }
    }
}
