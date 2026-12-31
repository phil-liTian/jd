using Mc.Mall.Enum;
using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Mc.Tuan.Util;
using MongoDB.Driver;

namespace Mc.Tuan.MP.Repository
{
    /// <summary>
    /// 
    /// </summary>
    [DependencyIoc(typeof(EnterpriseConfigRepository))]
    public class EnterpriseConfigRepository : BaseRepository_Mongo<EnterpriseConfig, long>
    {
        /// <summary>
        /// 查询条件
        /// </summary>
        private FilterDefinition<EnterpriseConfig> filter;

        /// <summary>
        /// 获取营销活动列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<EnterpriseConfig>, long>> GetList(long mallID, string name, string status, int pageIndex, int pageSize)
        {
            long count = await GetFilter(mallID, name, status);
            var list = await base.GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return new Tuple<List<EnterpriseConfig>, long>(list, count);
        }
        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<long> GetFilter(long mallID, string name = "", string status = "")
        {
            List<FilterDefinition<EnterpriseConfig>> filterList = new List<FilterDefinition<EnterpriseConfig>>();
            filterList.Add(Filter.Where(x => x.MallId == mallID && x.Status != Status.Deleted));

            if (!string.IsNullOrEmpty(name))
            {
                filterList.Add(Filter.Where(x => x.Name.Contains(name)));
            }

            if (!string.IsNullOrEmpty(status))
            {
                filterList.Add(Filter.Where(x => x.Status == (Status)int.Parse(status)));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.Status != Status.Deleted));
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
        public async Task<bool> ChangeStatus(long id, string updator, long userId, Status status)
        {
            var filter = Filter.Eq(nameof(EnterpriseConfig.ID), id);
            var update = Update.Set(nameof(EnterpriseConfig.Status), status)
                               .Set(nameof(EnterpriseConfig.UpdateID), userId)
                               .Set(nameof(EnterpriseConfig.Updator), updator)
                               .Set(nameof(EnterpriseConfig.UpdateTime), DateTime.Now);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 更改企微配置版本号
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> UpdateConfigVersion(long id)
        {
            var filter = Filter.Eq(nameof(EnterpriseConfig.ID), id);
            var update = Update.Inc(nameof(EnterpriseConfig.Version), 1);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 判断是否存在全部团购长期有效得企微配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task<bool> IsExistAllTuanLongTerm(EnterpriseConfig config)
        {
            var f = Filter.Where(x => x.MallId == config.MallId && x.Status != Status.Deleted

            && x.Type == Enum.GoodsJoinType.AllJoined && x.PeriodType == PeriodType.LongTerm);
            if (config.ID > 0)
            {
                f = Filter.And(f, Filter.Where(x => x.ID != config.ID));
            }
            return await ExistsAsync(f);
        }


        /// <summary>
        /// 判断全部团购是否存在重合(日期段重合，或者长期有效)
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task<bool> IsExistAllTuanSame(EnterpriseConfig config, bool isCheckTime = false)
        {
            var f = Filter.Where(x => x.MallId == config.MallId && x.Status != Status.Deleted

            && x.Type == Enum.GoodsJoinType.AllJoined);

            //指定日期重合
            if (config.PeriodType == PeriodType.LimitedValidity)
            {
                f = Filter.And(f, Filter.Where(x => config.ShowEndTime > x.ShowBeginTime && config.ShowEndTime < x.ShowEndTime
                  || config.ShowBeginTime <= x.ShowBeginTime && x.ShowEndTime < config.ShowEndTime
                  || config.ShowBeginTime >= x.ShowBeginTime && config.ShowBeginTime < x.ShowEndTime));
                f = Filter.And(f, Filter.Where(x => x.PeriodType == PeriodType.LimitedValidity));
            }
            //else
            //{
            //    //长期有效,//一：判断是否存在全部团购长期有效得企微配置
            //    f = Filter.And(f, Filter.Where(x => x.PeriodType == PeriodType.LongTerm));
            //}

            if (config.ID > 0)
            {
                f = Filter.And(f, Filter.Where(x => x.ID != config.ID));
            }
            return await ExistsAsync(f);
        }
    }
}
