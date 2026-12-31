using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(ITuanActivityRuleRepository))]
    public class TuanActivityRuleRepository : BaseRepository_Mongo<TuanActivityRule, long>, ITuanActivityRuleRepository
    {
        /// <summary>
        /// 获取团购属营销规则
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public async Task<TuanActivityRule> GetActivityRuleByMallId(long mallId, long tuanId = 0)
        {
            var f = Filter.Where(x => x.MallId == mallId
            && x.Status == Enum.TuanActivityRuleStatus.Normal);
            if (tuanId > 0)
            {
                f = Filter.And(f, Filter.Where(x => x.TuanId == tuanId));
            }
            var reult = await base.GetAsync(filter: f);
            return reult;
        }
        /// <summary>
        /// 根据团购Ids获取营销规则列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanIdList"></param>
        /// <returns></returns>
        public async Task<List<TuanActivityRule>> GetActivityRuleByTuanIds(long mallId, IEnumerable<long> tuanIdList)
        {
            var f = Filter.Where(x => x.MallId == mallId
            && x.Status == Enum.TuanActivityRuleStatus.Normal);
            f = Filter.And(f, Filter.Where(x => tuanIdList.Contains(x.TuanId)));
            var reult = await base.GetListAsync(filter: f);
            return reult;
        }

        /// <summary>
        /// 根据活动Ids获取营销规则列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="activityIds"></param>
        /// <returns></returns>
        public async Task<List<TuanActivityRule>> GetActivityRuleByActivityIds(long mallId, IEnumerable<long> activityIds)
        {
            var f = Filter.Where(x => x.MallId == mallId
            && x.Status == Enum.TuanActivityRuleStatus.Normal);
            f = Filter.And(f, Filter.Where(x => activityIds.Contains(x.ActivityId)));
            var reult = await base.GetListAsync(filter: f);
            return reult;
        }

        /// <summary>
        /// 获取团购属营销规则
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public async Task<List<TuanActivityRule>> GetAllActivityRule(List<long> tuanIds)
        {
            var filter = Filter.Where(x => x.Status == Enum.TuanActivityRuleStatus.Normal && tuanIds.Contains(x.TuanId));
            var result = await base.GetListAsync(filter);
            return result;
        }
    }
}
